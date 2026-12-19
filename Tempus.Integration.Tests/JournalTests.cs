using System.Text.Json;
using Dapper;
using Microsoft.Data.Sqlite;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tempus.Core;
using Tempus.Web;

namespace Tempus.Integration.Tests;

[TestClass]
public class JournalTests
{
    private const string November = "2026-11";
    private const string ErsterArbeitstag = "2026-11-23";
    private static readonly JsonSerializerOptions WebJson = new(JsonSerializerDefaults.Web);
    private static readonly LohnEingabe Stundenlohnentwurf = new(
        Arbeitgeber: "Testbetrieb",
        Modell: "Stundenlohn",
        Ansatz: 30m,
        Korrektur: 0m,
        Zulagen: 20m,
        Sozialbeitraege: 0m,
        Pensionskasse: 0m,
        Versicherung: 0m,
        Steuer: 0m,
        Weitere: 35m,
        Bemerkung: "",
        Definitiv: false);

    [TestMethod]
    [TestCategory("ABR-02")]
    [DataRow("Ferien", 480, 480, 0, -2400, DisplayName = "ABR-02 (TD-06): Monatsabrechnung mit bewilligten Ferien")]
    [DataRow("Gleitzeitabbau", 480, 0, -480, -2880, DisplayName = "ABR-02 (TD-07): Monatsabrechnung mit bewilligtem Gleitzeitabbau")]
    [DataRow("Krankheit", 480, 480, 0, -2400)]
    [DataRow("Unbezahlter Urlaub", 0, 0, 0, -2400)]
    [DataRow("Sabbatical", 0, 0, 0, -2400)]
    public void Monatsauswertung_BeruecksichtigtNurBewilligteAbwesenheiten(
        string absenzart, int tagessoll, int gutschrift, int tagesdifferenz, int endsaldo)
    {
        using var db = KopiereDemodaten();
        var mitarbeit = VollzeitkontoAnlegen(db);
        var journal = new Journal(db, mitarbeit);
        var hr = new Journal(db, PersonLaden(db, "hr"));
        var vorher = Monatsauswertung(journal, mitarbeit.Id);
        var vorherTag = vorher.Days.Single(tag => tag.Day == ErsterArbeitstag);

        Assert.AreEqual(new Summe(Carry: 0, Actual: 0, Target: 2880, Credit: 0, Planned: 2880, Delta: -2880, Balance: -2880), vorher.Summary);
        Assert.AreEqual(new Tageszeile(ErsterArbeitstag, Kind: null, Plan: 480, Soll: 480, Arbeit: 0, Gutschrift: 0, Delta: -480), vorherTag);
        Assert.IsEmpty(vorher.Entries);
        Assert.IsEmpty(vorher.Absences);

        journal.Request(new Antrag(ErsterArbeitstag, ErsterArbeitstag, absenzart, ""));

        var offen = Monatsauswertung(journal, mitarbeit.Id);
        var antrag = offen.Absences.Single();
        Assert.AreEqual("Beantragt", antrag.Status);
        Assert.AreEqual(vorher.Summary, offen.Summary);
        Assert.AreEqual(vorherTag, offen.Days.Single(tag => tag.Day == ErsterArbeitstag));

        hr.Decide(antrag.Id, "Bewilligt");

        var bewilligt = Monatsauswertung(journal, mitarbeit.Id);
        Assert.AreEqual("Bewilligt", bewilligt.Absences.Single().Status);
        Assert.AreEqual(new Tageszeile(ErsterArbeitstag, absenzart, Plan: 480, Soll: tagessoll, Arbeit: 0, Gutschrift: gutschrift, Delta: tagesdifferenz),
            bewilligt.Days.Single(tag => tag.Day == ErsterArbeitstag));
        // F11: Neben dem Absenzdatum verbleiben fünf Arbeitstage à 480 Minuten.
        int monatssoll = 5 * 480 + tagessoll;
        Assert.AreEqual(new Summe(Carry: 0, Actual: 0, Target: monatssoll, Credit: gutschrift,
                Planned: monatssoll, Delta: endsaldo, Balance: endsaldo),
            bewilligt.Summary);
    }

    [TestMethod(DisplayName = "ZEIT-01 (TD-01/TD-02): Buchung und Korrektur erscheinen im Journal und in beiden Summen")]
    [TestCategory("ZEIT-01")]
    public void BuchungSpeichernAendernUndLoeschen_AktualisiertMonatUndProjekt()
    {
        using var db = KopiereDemodaten();
        var mitarbeit = VollzeitkontoAnlegen(db);
        var journal = new Journal(db, mitarbeit);
        var projektleitung = new Journal(db, PersonLaden(db, "samira"));
        var kundenportal = db.QuerySingle<int>("select id from projects where name = 'Kundenportal'");
        var vorher = Monatsauswertung(journal, mitarbeit.Id);
        var projektVorher = Projektminuten(projektleitung, kundenportal);
        var buchung = new Buchung(ErsterArbeitstag, "08:00", "12:30", 30, kundenportal, "");
        Assert.IsEmpty(vorher.Entries);
        Assert.AreEqual(0, vorher.Summary.Actual);

        journal.Save(0, buchung);

        var gespeichert = Monatsauswertung(journal, mitarbeit.Id);
        var eintrag = gespeichert.Entries.Single();
        Assert.AreEqual(ErsterArbeitstag, eintrag.Day);
        Assert.AreEqual(kundenportal, eintrag.ProjectId);
        Assert.AreEqual(240, eintrag.ToMin - eintrag.FromMin - eintrag.Pause);
        Assert.AreEqual(240, gespeichert.Summary.Actual);
        Assert.AreEqual(projektVorher + 240, Projektminuten(projektleitung, kundenportal));

        journal.Save(eintrag.Id, buchung with { To = "13:30" });

        var korrigiert = Monatsauswertung(journal, mitarbeit.Id);
        var korrigierterEintrag = korrigiert.Entries.Single();
        Assert.AreEqual(eintrag.Id, korrigierterEintrag.Id);
        Assert.AreEqual(300, korrigierterEintrag.ToMin - korrigierterEintrag.FromMin - korrigierterEintrag.Pause);
        Assert.AreEqual(300, korrigiert.Summary.Actual);
        Assert.AreEqual(projektVorher + 300, Projektminuten(projektleitung, kundenportal));

        journal.Delete(eintrag.Id);

        var geloescht = Monatsauswertung(journal, mitarbeit.Id);
        Assert.IsEmpty(geloescht.Entries);
        Assert.AreEqual(vorher.Summary, geloescht.Summary);
        Assert.AreEqual(projektVorher, Projektminuten(projektleitung, kundenportal));
    }

    [TestMethod(DisplayName = "ABR-03 (TD-08): HR-Lohnblatt verwendet Arbeitszeit und bewilligte Gutschrift")]
    [TestCategory("ABR-03")]
    public void Stundenlohnentwurf_BerechnetBezahlteMinutenUndWeistZuHoheAbzuegeAb()
    {
        const string ferientag = "2026-11-24";
        using var db = KopiereDemodaten();
        var administration = new Journal(db, PersonLaden(db, "admin"));
        administration.CreatePerson(new Konto("Test Lohn", "test.lohn", Guid.NewGuid().ToString("N"), "Mitarbeit",
            ErsterArbeitstag, 0, [0, 30, 0, 0, 0, 0, 0]));
        var mitarbeit = PersonLaden(db, "test.lohn");
        var journal = new Journal(db, mitarbeit);
        var hr = new Journal(db, PersonLaden(db, "hr"));
        var kundenportal = db.QuerySingle<int>("select id from projects where name = 'Kundenportal'");

        journal.Save(0, new Buchung(ErsterArbeitstag, "08:00", "16:00", 30, kundenportal, "TD-08"));
        journal.Request(new Antrag(ferientag, ferientag, "Ferien", "TD-08"));
        var offen = Monatsauswertung(journal, mitarbeit.Id);
        var antrag = offen.Absences.Single();
        Assert.AreEqual("Beantragt", antrag.Status);
        Assert.AreEqual(450, offen.Summary.Actual);
        Assert.AreEqual(0, offen.Summary.Credit);
        hr.Decide(antrag.Id, "Bewilligt");

        var monatswerte = Monatsauswertung(hr, mitarbeit.Id).Summary;
        Assert.AreEqual(450, monatswerte.Actual);
        Assert.AreEqual(30, monatswerte.Credit);
        Assert.IsNull(hr.ReadSlip(mitarbeit.Id, November));

        hr.SaveSlip(mitarbeit.Id, November, Stundenlohnentwurf);

        var lohnblatt = hr.ReadSlip(mitarbeit.Id, November);
        Assert.IsNotNull(lohnblatt);
        Assert.AreEqual(mitarbeit.Login, lohnblatt.Login);
        Assert.AreEqual(November, lohnblatt.Monat);
        Assert.AreEqual(Stundenlohnentwurf, lohnblatt.Eingabe);
        Assert.AreEqual(new LohnBetrag(480, 240m, 260m, 35m, 225m), lohnblatt.Betrag);

        var zuHoheAbzuege = Stundenlohnentwurf with { Weitere = 260.01m };
        var fehler = Assert.ThrowsExactly<Fachfehler>(() => hr.SaveSlip(mitarbeit.Id, November, zuHoheAbzuege));
        Assert.AreEqual("Abzüge oder Korrekturen übersteigen den Bruttolohn.", fehler.Message);
        Assert.AreEqual(lohnblatt, hr.ReadSlip(mitarbeit.Id, November));
    }

    [TestMethod]
    [TestCategory("RECHT-02")]
    [DataRow("samira", DisplayName = "RECHT-02: Projektleitung hat keinen Zugriff auf fremde Personaldaten")]
    [DataRow("jonas", DisplayName = "RECHT-02: Entwicklungsleitung hat keinen Zugriff auf fremde Personaldaten")]
    public void Leitungsrollen_KoennenKeineFremdenPersonaldatenLesen(string login)
    {
        using var db = KopiereDemodaten();
        var mitarbeit = VollzeitkontoAnlegen(db);
        var journal = new Journal(db, mitarbeit);
        var hr = new Journal(db, PersonLaden(db, "hr"));

        journal.Request(new Antrag(ErsterArbeitstag, ErsterArbeitstag, "Ferien", "Testabsenz"));
        var antrag = Monatsauswertung(hr, mitarbeit.Id).Absences.Single();
        hr.Decide(antrag.Id, "Bewilligt");
        hr.SaveSlip(mitarbeit.Id, November, Stundenlohnentwurf);

        Assert.AreEqual("Ferien", Monatsauswertung(hr, mitarbeit.Id).Absences.Single().Kind);
        Assert.IsNotNull(hr.ReadSlip(mitarbeit.Id, November));

        var leitung = new Journal(db, PersonLaden(db, login));
        Assert.ThrowsExactly<Zugriff>(() => leitung.State(mitarbeit.Id, November));
        Assert.ThrowsExactly<Zugriff>(() => leitung.ReadSlip(mitarbeit.Id, November));
    }

    [TestMethod]
    [TestCategory("RECHT-01")]
    [TestCategory("RECHT-02")]
    [DataRow("luca")]
    [DataRow("samira")]
    [DataRow("jonas")]
    public void FremdeBuchung_BleibtBeimAbgewiesenenAendernUndLoeschenUnveraendert(string login)
    {
        using var db = KopiereDemodaten();
        var mitarbeit = VollzeitkontoAnlegen(db);
        var eigen = new Journal(db, mitarbeit);
        var fremdePerson = PersonLaden(db, login);
        var fremd = new Journal(db, fremdePerson);
        var projekt = db.QuerySingle<int>("select id from projects where name = 'Kundenportal'");
        var buchung = new Buchung(ErsterArbeitstag, "08:00", "12:30", 30, projekt, "Rollenprüfung");
        eigen.Save(0, buchung);
        var vorher = Monatsauswertung(eigen, mitarbeit.Id);
        var eintrag = vorher.Entries.Single();

        _ = Monatsauswertung(fremd, fremdePerson.Id);
        Assert.ThrowsExactly<Zugriff>(() => fremd.State(mitarbeit.Id, November));
        var aenderung = Assert.ThrowsExactly<Fachfehler>(() => fremd.Save(eintrag.Id, buchung with { To = "13:30" }));
        var loeschen = Assert.ThrowsExactly<Fachfehler>(() => fremd.Delete(eintrag.Id));
        Assert.AreEqual("Buchung nicht gefunden.", aenderung.Message);
        Assert.AreEqual("Buchung nicht gefunden.", loeschen.Message);

        var nachher = Monatsauswertung(eigen, mitarbeit.Id);
        Assert.AreEqual(Buchungswerte(eintrag), Buchungswerte(nachher.Entries.Single()));
        Assert.AreEqual(vorher.Summary, nachher.Summary);
    }

    [TestMethod(DisplayName = "RECHT-03: HR und Administration verwalten Anträge und Zeitmonate gemäss Rollen")]
    [TestCategory("RECHT-03")]
    public void Personalbuero_BearbeitetFremdeVorgaengeUndAdministrationUebernimmtEigeneHrVorgaenge()
    {
        using var db = KopiereDemodaten();
        var mitarbeit = VollzeitkontoAnlegen(db);
        var personHr = VollzeitkontoAnlegen(db, "test.hr", "HR");
        var journal = new Journal(db, mitarbeit);
        var hr = new Journal(db, personHr);
        var admin = new Journal(db, PersonLaden(db, "admin"));
        var antrag = new Antrag(ErsterArbeitstag, ErsterArbeitstag, "Ferien", "Rollenprüfung");
        var abschluss = new Abschluss(November, Closed: true);
        journal.Request(antrag);
        hr.Request(antrag);
        var fremderAntrag = Monatsauswertung(hr, mitarbeit.Id).Absences.Single();
        var eigenerAntrag = Monatsauswertung(hr, personHr.Id).Absences.Single();

        hr.Decide(fremderAntrag.Id, "Bewilligt");
        Assert.AreEqual("Bewilligt", Monatsauswertung(journal, mitarbeit.Id).Absences.Single().Status);
        hr.SaveSlip(mitarbeit.Id, November, Stundenlohnentwurf with { Weitere = 0m });
        var lohnblatt = hr.ReadSlip(mitarbeit.Id, November);
        Assert.IsNotNull(lohnblatt);
        Assert.AreEqual(lohnblatt, admin.ReadSlip(mitarbeit.Id, November));
        admin.SaveSlip(personHr.Id, November, Stundenlohnentwurf with { Weitere = 0m });
        var fremdesLohnblatt = admin.ReadSlip(personHr.Id, November);
        Assert.IsNotNull(fremdesLohnblatt);
        Assert.ThrowsExactly<Zugriff>(() => journal.ReadSlip(personHr.Id, November));
        Assert.ThrowsExactly<Zugriff>(() => journal.SaveSlip(personHr.Id, November, Stundenlohnentwurf));
        Assert.AreEqual(fremdesLohnblatt, admin.ReadSlip(personHr.Id, November));

        var projekt = new Projekt("Projekt für Rollenprüfung");
        Assert.ThrowsExactly<Zugriff>(() => hr.AddProject(projekt));
        Assert.AreEqual(0, db.ExecuteScalar<int>("select count(*) from projects where name = @Name", projekt));
        Assert.ThrowsExactly<Zugriff>(() => hr.Projektbericht(November));
        Assert.ThrowsExactly<Zugriff>(() => hr.Decide(eigenerAntrag.Id, "Bewilligt"));
        Assert.ThrowsExactly<Zugriff>(() => hr.Close(personHr.Id, abschluss));
        Assert.AreEqual("Beantragt", Monatsauswertung(hr, personHr.Id).Absences.Single().Status);
        Assert.IsFalse(IstMonatAbgeschlossen(hr, personHr.Id));

        admin.AddProject(projekt);
        Assert.AreEqual(1, db.ExecuteScalar<int>("select count(*) from projects where name = @Name", projekt));
        admin.Decide(eigenerAntrag.Id, "Bewilligt");
        admin.Close(personHr.Id, abschluss);
        Assert.AreEqual("Bewilligt", Monatsauswertung(hr, personHr.Id).Absences.Single().Status);
        Assert.IsTrue(IstMonatAbgeschlossen(hr, personHr.Id));
    }

    [TestMethod(DisplayName = "ABR-04: HR-Stundenliste berücksichtigt Monatsgrenze und unbezahlten Urlaub")]
    [TestCategory("ABR-04")]
    public void Stundenliste_ZeigtSollwerteUndNurBisMonatsendeEingetretenePersonen()
    {
        using var db = KopiereDemodaten();
        var mitarbeit = VollzeitkontoAnlegen(db);
        var journal = new Journal(db, mitarbeit);
        var hr = new Journal(db, PersonLaden(db, "hr"));
        var admin = new Journal(db, PersonLaden(db, "admin"));
        int projekt = db.QuerySingle<int>("select id from projects where name = 'Kundenportal'");
        admin.CreatePerson(new Konto("Eintritt im Folgemonat", "test.dezember",
            Guid.NewGuid().ToString("N"), "Mitarbeit", "2026-12-01", 0, [480, 480, 480, 480, 480, 0, 0]));
        int folgemonatId = PersonLaden(db, "test.dezember").Id;

        journal.Save(0, new Buchung(ErsterArbeitstag, "08:00", "12:30", 30, projekt, ""));
        journal.Request(new Antrag("2026-11-24", "2026-11-24", "Unbezahlter Urlaub", ""));
        hr.Decide(Monatsauswertung(journal, mitarbeit.Id).Absences.Single().Id, "Bewilligt");

        var stundenliste = JsonSerializer.SerializeToElement(hr.Stundenbericht(November), WebJson).EnumerateArray().ToArray();
        Assert.IsFalse(stundenliste.Any(zeile => zeile.GetProperty("id").GetInt32() == folgemonatId));
        var testzeile = stundenliste.Single(zeile => zeile.GetProperty("id").GetInt32() == mitarbeit.Id);
        Assert.AreEqual(mitarbeit.Name, testzeile.GetProperty("name").GetString());
        Assert.AreEqual(480, testzeile.GetProperty("unpaid").GetInt32());
        Assert.IsFalse(testzeile.GetProperty("closed").GetBoolean());
        // Fünf Solltage nach Abzug eines unbezahlten Tags, davon 240 Minuten gearbeitet.
        Assert.AreEqual(new Summe(Carry: 0, Actual: 240, Target: 2400, Credit: 0, Planned: 2400, Delta: -2160, Balance: -2160),
            testzeile.GetProperty("sum").Deserialize<Summe>(WebJson));
    }

    [TestMethod(DisplayName = "ABSCHLUSS-01: nach definitivem Lohnblatt Zeitmonat kontrolliert wieder öffnen")]
    [TestCategory("ABSCHLUSS-01")]
    public void Zeitmonat_WirdErstNachWiederoeffnungDesDefinitivenLohnblattsKorrigierbar()
    {
        using var db = KopiereDemodaten();
        var mitarbeit = VollzeitkontoAnlegen(db);
        var journal = new Journal(db, mitarbeit);
        var hr = new Journal(db, PersonLaden(db, "hr"));
        var projekt = db.QuerySingle<int>("select id from projects where name = 'Kundenportal'");
        var buchung = new Buchung(ErsterArbeitstag, "08:00", "12:30", 30, projekt, "Monatsabschluss");
        var schliessen = new Abschluss(November, Closed: true);
        var oeffnen = schliessen with { Closed = false };
        var definitivesLohnblatt = Stundenlohnentwurf with { Definitiv = true };
        journal.Save(0, buchung);
        var vorher = Monatsauswertung(journal, mitarbeit.Id);
        var gespeicherteBuchung = vorher.Entries.Single();

        var lohnSperre = Assert.ThrowsExactly<Fachfehler>(() => hr.SaveSlip(mitarbeit.Id, November, definitivesLohnblatt));
        StringAssert.Contains(lohnSperre.Message, "Zeitmonat abgeschlossen");
        Assert.IsNull(hr.ReadSlip(mitarbeit.Id, November));

        hr.Close(mitarbeit.Id, schliessen);
        Assert.IsTrue(IstMonatAbgeschlossen(hr, mitarbeit.Id));
        hr.SaveSlip(mitarbeit.Id, November, definitivesLohnblatt);
        Assert.IsTrue(hr.ReadSlip(mitarbeit.Id, November)!.Eingabe.Definitiv);

        var abschlussSperre = Assert.ThrowsExactly<Fachfehler>(() => hr.Close(mitarbeit.Id, oeffnen));
        StringAssert.Contains(abschlussSperre.Message, "definitive Lohnblatt");
        Assert.IsTrue(IstMonatAbgeschlossen(hr, mitarbeit.Id));
        Assert.ThrowsExactly<Fachfehler>(() => journal.Save(gespeicherteBuchung.Id, buchung with { To = "13:30" }));
        Assert.AreEqual(vorher.Summary, Monatsauswertung(journal, mitarbeit.Id).Summary);

        hr.ReopenSlip(mitarbeit.Id, November);
        Assert.IsFalse(hr.ReadSlip(mitarbeit.Id, November)!.Eingabe.Definitiv);
        hr.Close(mitarbeit.Id, oeffnen);
        Assert.IsFalse(IstMonatAbgeschlossen(hr, mitarbeit.Id));
        journal.Save(gespeicherteBuchung.Id, buchung with { To = "13:30" });
        Assert.AreEqual(300, Monatsauswertung(journal, mitarbeit.Id).Summary.Actual);
    }

    [TestMethod(DisplayName = "ABSCHLUSS-01: ein offener Antrag blockiert den Monatsabschluss")]
    [TestCategory("ABSCHLUSS-01")]
    public void Zeitmonat_MitOffenemAntragBleibtOffen()
    {
        using var db = KopiereDemodaten();
        var mitarbeit = VollzeitkontoAnlegen(db);
        var journal = new Journal(db, mitarbeit);
        var hr = new Journal(db, PersonLaden(db, "hr"));
        journal.Request(new Antrag(ErsterArbeitstag, ErsterArbeitstag, "Ferien", "Monatsabschluss"));
        var vorher = Monatsauswertung(hr, mitarbeit.Id);

        var fehler = Assert.ThrowsExactly<Fachfehler>(() => hr.Close(mitarbeit.Id, new Abschluss(November, Closed: true)));

        StringAssert.Contains(fehler.Message, "offene Anträge");
        Assert.IsFalse(IstMonatAbgeschlossen(hr, mitarbeit.Id));
        Assert.AreEqual(vorher.Absences.Single().Status, Monatsauswertung(hr, mitarbeit.Id).Absences.Single().Status);
    }

    [TestMethod]
    [TestCategory("ZEIT-03")]
    public void Stempeluhr_DoppelstartUndVerwerfenErzeugenKeineBuchung()
    {
        using var db = KopiereDemodaten();
        var person = VollzeitkontoAnlegen(db);
        var journal = new Journal(db, person);
        var start = new UhrStart(1, "Kundenportal");
        journal.Start(start);
        var fehler = Assert.ThrowsExactly<Fachfehler>(() => journal.Start(start));
        StringAssert.Contains(fehler.Message, "läuft bereits");
        journal.CancelTimer();
        Assert.AreEqual(0, db.ExecuteScalar<int>("select count(*) from timers where owner=@Id", person));
        Assert.AreEqual(0, db.ExecuteScalar<int>("select count(*) from entries where owner=@Id", person));
    }

    [TestMethod]
    [TestCategory("ZEIT-03")]
    public void Nachtarbeit_PauseAbweisenUndVortagBisMitternachtBuchen()
    {
        using var db = KopiereDemodaten();
        var person = VollzeitkontoAnlegen(db);
        var journal = new Journal(db, person);
        var gestern = DateOnly.FromDateTime(DateTime.Today).AddDays(-1).Iso();
        journal.Start(new UhrStart(1, "Nachtschicht"));
        // Nur in der Testkopie den Start auf gestern 23:30 setzen.
        db.Execute("update timers set day=@gestern, fromMin=1410 where owner=@Id", new { gestern, person.Id });
        var fehler = Assert.ThrowsExactly<Fachfehler>(() => journal.Stop(5));
        StringAssert.Contains(fehler.Message, "ohne Pause");
        Assert.AreEqual(0, db.ExecuteScalar<int>("select count(*) from entries where owner=@Id", person));

        journal.Stop(0);
        var vortag = db.QuerySingle<Zeit>("select * from entries where owner=@Id and day=@gestern", new { person.Id, gestern });
        Assert.AreEqual(1410, vortag.FromMin);
        Assert.AreEqual(1440, vortag.ToMin);
        Assert.AreEqual(0, vortag.Pause);
        Assert.AreEqual(0, db.ExecuteScalar<int>("select count(*) from timers where owner=@Id", person));
    }

    [TestMethod]
    [TestCategory("ZEIT-01")]
    public void Protokoll_ZeigtDieLetzten50AktionenUndSchuetztFremdeDaten()
    {
        using var db = KopiereDemodaten();
        var person = VollzeitkontoAnlegen(db);
        var journal = new Journal(db, person);
        var buchung = new Buchung(ErsterArbeitstag, "08:00", "12:30", 30, 1, "");
        journal.Save(0, buchung);
        var id = Monatsauswertung(journal, person.Id).Entries.Single().Id;
        for (int pause = 1; pause <= 50; pause++)
            journal.Save(id, buchung with { Pause = pause });

        var daten = JsonSerializer.SerializeToElement(journal.State(person.Id, November), WebJson);
        var protokoll = daten.GetProperty("audit");
        Assert.AreEqual(50, protokoll.GetArrayLength());
        for (int index = 0; index < 50; index++)
        {
            var zeile = protokoll[index];
            Assert.AreEqual(person.Name, zeile.GetProperty("actor").GetString());
            Assert.IsFalse(string.IsNullOrWhiteSpace(zeile.GetProperty("at").GetString()));
            StringAssert.EndsWith(zeile.GetProperty("action").GetString()!, $", {50 - index} min Pause");
        }
        var fremd = new Journal(db, PersonLaden(db, "nora"));
        Assert.ThrowsExactly<Zugriff>(() => fremd.State(person.Id, November));
    }

    private static SqliteConnection KopiereDemodaten()
    {
        var quelle = new SqliteConnectionStringBuilder
        {
            DataSource = Path.Combine(AppContext.BaseDirectory, "Demodaten", "tempus.sqlite3"),
            Mode = SqliteOpenMode.ReadOnly,
            Pooling = false
        };
        using var demo = new SqliteConnection(quelle.ToString());
        demo.Open();

        var kopie = new SqliteConnection("Data Source=:memory:;Foreign Keys=True;Pooling=False");
        try
        {
            kopie.Open();
            demo.BackupDatabase(kopie);
            return kopie;
        }
        catch
        {
            kopie.Dispose();
            throw;
        }
    }

    private static Person VollzeitkontoAnlegen(SqliteConnection db, string login = "test.vollzeit", string rolle = "Mitarbeit")
    {
        var administration = new Journal(db, PersonLaden(db, "admin"));
        administration.CreatePerson(new Konto("Test Vollzeit", login, Guid.NewGuid().ToString("N"), rolle,
            ErsterArbeitstag, 0, [480, 480, 480, 480, 480, 0, 0]));
        return PersonLaden(db, login);
    }

    private static Person PersonLaden(SqliteConnection db, string login) =>
        db.QuerySingle<Person>("select id, name, login, role, start, opening from people where login = @login", new { login });

    private static Monatsdaten Monatsauswertung(Journal journal, int personId)
    {
        var daten = JsonSerializer.SerializeToElement(journal.State(personId, November), WebJson).Deserialize<Monatsdaten>(WebJson);
        Assert.IsNotNull(daten);
        return daten;
    }

    private static bool IstMonatAbgeschlossen(Journal journal, int personId) =>
        JsonSerializer.SerializeToElement(journal.State(personId, November), WebJson).GetProperty("closed").GetBoolean();

    private static (int, string, int, int, int, int, string) Buchungswerte(Zeit eintrag) =>
        (eintrag.Id, eintrag.Day, eintrag.FromMin, eintrag.ToMin, eintrag.Pause, eintrag.ProjectId, eintrag.Note);

    private static long Projektminuten(Journal projektleitung, int projektId) =>
        JsonSerializer.SerializeToElement(projektleitung.Projektbericht(November), WebJson)
            .GetProperty("projekte").EnumerateArray().Single(projekt => projekt.GetProperty("id").GetInt32() == projektId)
            .GetProperty("minuten").GetInt64();
}
