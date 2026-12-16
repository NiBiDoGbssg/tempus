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
    [DataRow("Ferien", 480, 0, -2400, DisplayName = "ABR-02 (TD-06): Monatsabrechnung mit bewilligten Ferien")]
    [DataRow("Gleitzeitabbau", 0, -480, -2880, DisplayName = "ABR-02 (TD-07): Monatsabrechnung mit bewilligtem Gleitzeitabbau")]
    public void Monatsauswertung_BeruecksichtigtNurBewilligteAbwesenheiten(
        string absenzart, int gutschrift, int tagesdifferenz, int endsaldo)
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
        Assert.AreEqual(new Tageszeile(ErsterArbeitstag, absenzart, Plan: 480, Soll: 480, Arbeit: 0, Gutschrift: gutschrift, Delta: tagesdifferenz),
            bewilligt.Days.Single(tag => tag.Day == ErsterArbeitstag));
        Assert.AreEqual(new Summe(Carry: 0, Actual: 0, Target: 2880, Credit: gutschrift, Planned: 2880, Delta: endsaldo, Balance: endsaldo),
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

    private static Person VollzeitkontoAnlegen(SqliteConnection db)
    {
        const string login = "test.vollzeit";
        var administration = new Journal(db, PersonLaden(db, "admin"));
        administration.CreatePerson(new Konto("Test Vollzeit", login, Guid.NewGuid().ToString("N"), "Mitarbeit",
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

    private static long Projektminuten(Journal projektleitung, int projektId) =>
        JsonSerializer.SerializeToElement(projektleitung.Projektbericht(November), WebJson)
            .GetProperty("projekte").EnumerateArray().Single(projekt => projekt.GetProperty("id").GetInt32() == projektId)
            .GetProperty("minuten").GetInt64();
}
