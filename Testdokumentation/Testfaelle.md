# Testfälle – Tempus

Stand: 18.12.2026. Die manuellen und automatisierten Fälle decken die in Aufgabe 6 genannten Kernbereiche risikobasiert ab. Ausgangsdaten und Rechenwege: [Testdaten](Testdaten.md), Rollenrechte: [Rollen und Testkonten](Rollen-und-Testkonten.md), Methoden und Risiken: [Testkonzept](Testkonzept.md) und [Risiken und Prioritäten](Risiken-und-Prioritaeten.md).

## Allgemeine Voraussetzungen und Protokollierung

Für jeden unabhängigen Anwendungsfall mit Datenbank eine frische Arbeitskopie der Demodatenbank nach [Testumgebung und Softwarestand](Testumgebung-und-Softwarestand.md) verwenden. Die dort vorgesehenen zusätzlichen Testkonten nach Testdaten Abschnitt 2 über die Administration anlegen; Rollen und Projektzuordnungen überprüfen. Auf dem Testserver zuerst Freigabe, Konten und Isolation klären. Vor dem Test prüfen, dass die gewählten Zeiträume offen und frei von widersprechenden Buchungen, Abwesenheiten und laufenden Uhren sind. Falls die Voraussetzung nicht erfüllbar ist: **blockiert**, mit Grund; nicht als bestanden markieren.

Tests mit einer Uhrzeit dürfen nur ausgeführt werden, wenn die Zeit nicht in der Zukunft liegt. Den Stichtag dokumentieren; Monatswerte hängen vom heutigen Datum ab. Tests, die Änderungen vornehmen, beginnen jeweils mit frischem Ausgangszustand, ausser wenn ausdrücklich auf einen vorherigen Schritt im selben Fall verwiesen wird. Nach Abschluss Anwendung beenden und für den nächsten Fall eine neue Kopie verwenden. Ein Test ist bestanden, wenn **alle** Soll-Ergebnisse zutreffen; sonst fehlgeschlagen bzw. bei fehlender Voraussetzung blockiert.

Für jeden Lauf festhalten: Fall-ID, Datum/Uhrzeit und ausführende Person, Version/Commit bzw. Paketstand, Umgebung/URL, Browser und Version, Rolle, Ausgangsdaten, Soll, tatsächliches Ergebnis, Status sowie Beleg oder Fehler-ID. Keine Passwörter, Cookies oder echten Personendaten in Belegen aufnehmen. Die Fälle unten sind noch keine Ergebnisnachweise.

Die lokalen Integrationsprüfungen für ZEIT-01 und ABR-02 laufen über die Anwendungsschicht `Journal`. Jeder Test verwendet eine eigene SQLite-Kopie der Demodaten im Arbeitsspeicher. Vom Stammordner des Repositories mit dem .NET 10 SDK ausführen:

```powershell
dotnet build Tempus.Integration.Tests/Tempus.Integration.Tests.csproj --configuration Release --disable-build-servers -m:1 -p:UseSharedCompilation=false
if ($LASTEXITCODE -ne 0) { throw 'Build fehlgeschlagen.' }
dotnet run --no-build --configuration Release --project Tempus.Integration.Tests/Tempus.Integration.Tests.csproj -- --show-test-results all
```

Die [Regression vom 18.12.](Testlaeufe/Testlauf-2026-12-18-04.md) enthält Befehle und Resultate der lokalen Tests sowie zwei ergänzende Browserprüfungen.

## Zeiterfassung und Datenbestand

### ZEIT-01 – Buchung speichern, ändern und löschen

**Risiko/Anforderung:** R03–R05; F01, F02, F06, F15 · **Priorität:** P0/P1 · **Rolle/Daten:** `test.vollzeit`, TD-01/TD-02. Zusätzlich `samira` für Projektbericht.

**Ausgangszustand:** Testkonto ohne Buchungen; 23.11.2026 offen, Kundenportal vorhanden. Als `test.vollzeit` die monatliche persönliche Arbeitssumme und getrennt als `samira` die Kundenportal-Gesamtsumme vor der Buchung notieren. Danach als `test.vollzeit` anmelden.

1. Als `test.vollzeit` eine Buchung am 23.11. für Kundenportal, 08:00–12:30 mit 30 Minuten Pause anlegen.
2. Journal und Monatsauswertung erneut öffnen; anschliessend als `samira` den Projektbericht für November abrufen und Summen notieren.
3. Als `test.vollzeit` das Ende auf 13:30 ändern und erneut speichern. Monatsauswertung und als `samira` den Projektbericht erneut abrufen.
4. Als `test.vollzeit` die Buchung löschen und Journal sowie Summen erneut abrufen.

**Soll:** Nach dem ersten Speichern und erneutem Abruf weist das Journal 240 Minuten für die Buchung aus. Persönliches Monatstotal und Kundenportal-Gesamtsumme liegen je 240 Minuten über dem Ausgangswert. Nach der Korrektur weist die Buchung 300 Minuten aus und beide Summen steigen gegenüber Schritt 2 je um weitere 60 Minuten. Nach dem Löschen fehlt die Buchung und beide Summen entsprechen wieder dem Ausgangswert. Bei parallelen Änderungen durch andere Personen den Fall isoliert wiederholen.

Der [lokale Integrationstest](../Tempus.Integration.Tests/JournalTests.cs) prüft Speichern, Korrigieren und Löschen mit getrennter Mitarbeit- und Projektleitungsrolle.

### ZEIT-02 – Grenzen und Konflikt

**Risiko/Anforderung:** R06; F02–F03 · **Priorität:** P1 · **Rolle/Daten:** `test.vollzeit`, TD-03 und TD-10.

1. Am 23.11. eine Buchung 08:00–12:00 ohne Pause und eine weitere 12:00–13:00 ohne Pause für Kundenportal speichern.
2. Eine dritte Buchung 11:30–12:30 ohne Pause versuchen.
3. Auf einem anderen freien vergangenen Tag eine Buchung 23:00–24:00 ohne Pause speichern.

**Soll:** Die ersten beiden Buchungen sind zulässig und ergeben zusammen 300 Minuten. Die überlappende Buchung wird mit Hinweis auf die Überschneidung abgewiesen; die beiden vorhandenen bleiben unverändert. Die Buchung mit Tagesende 24:00 ergibt 60 Minuten.

### ZEIT-03 – Stempeluhr

**Risiko/Anforderung:** R04; F04–F05 · **Priorität:** P1 · **Rolle:** `test.vollzeit`.

**Voraussetzung:** Heute ist ein offener Tag ohne bewilligte Abwesenheit; ein Projekt ist vorhanden und keine Uhr läuft.

1. Uhr für Kundenportal starten und sofort versuchen, eine zweite Uhr zu starten.
2. Nach mindestens einer vollen Minute die erste Uhr mit 0 Minuten Pause stoppen und das Journal erneut öffnen.
3. Eine neue Uhr starten und verwerfen; das Journal erneut lesen.

**Soll:** Zweiter Start wird abgewiesen. Nach dem Stoppen ist eine Buchung ab gespeicherter Startminute bis zur Stoppminute vorhanden; die Uhr ist beendet. Das Verwerfen erzeugt keine weitere Buchung. Die tatsächlichen Zeiten und den Vergleich festhalten. Die Aufteilung über Mitternacht ist ein zusätzlicher gesondert vorzubereitender Fall und wird durch diesen Fall nicht belegt.

## Abrechnung, Teilzeit und Abwesenheiten

Die automatisierten Berechnungsprüfungen ABR-01 bis ABR-03 vom Stammordner des Repositories mit dem .NET 10 SDK ausführen. Das Ergebnis steht im [lokalen Testlaufprotokoll](Testlaeufe/Testlauf-2026-12-03-02.md).

```powershell
dotnet run --configuration Release --project Tempus.Core.Tests/Tempus.Core.Tests.csproj -- --show-test-results all
```

### ABR-01 – Teilzeit und planfreier Tag

**Risiko/Anforderung:** R01; F07–F08, F12 · **Priorität:** P0 · **Rolle/Daten:** `test.teilzeit`, TD-04 und TD-05 in getrennten frischen Läufen.

1. Lauf A: Wochenplan und Anfangssaldo prüfen; am Montag 23.11. 08:00–16:30 mit 30 Minuten Pause buchen. Tages- und Monatsauswertung öffnen.
2. Lauf B mit frischem Ausgangszustand: am Mittwoch 25.11. 08:00–10:00 ohne Pause buchen; Tages- und Monatsauswertung öffnen.

**Soll:** Lauf A: Montag 480 Minuten Arbeit, 480 Soll, Differenz 0. Lauf B: Mittwoch 120 Arbeit, 0 Soll, Differenz +120. Bei Stichtag 25.11. betragen die Saldi −480 bzw. −840 Minuten gemäss TD-04/TD-05. Bei späterem Stichtag die zusätzlichen erreichten Solltage vorab nachrechnen und den abweichenden Sollsaldo im Protokoll festhalten; die genannten Stichtagswerte nicht unverändert übernehmen.

Der [automatisierte Teil von Lauf B](../Tempus.Core.Tests/ArbeitszeitTests.cs) berechnet die Arbeitszeit aus 08:00–10:00 ohne Pause und prüft die Tagesbilanz bei 0 geplanten Minuten. Lauf A, das Speichern der Buchung und die Monatsauswertung bleiben im manuellen Ablauf.

### ABR-02 – Ferien und Gleitzeitabbau

**Risiko/Anforderung:** R01; F09–F12 · **Priorität:** P0 · **Rolle/Daten:** `test.vollzeit`, `hr`, TD-06/TD-07 in getrennten Läufen. November 2026 ist vollständig vergangen und für die Testperson offen. Eintritt, Wochenplan und Anfangssaldo entsprechen TD-P100. Es gibt keine Buchungen oder anderen Abwesenheiten.

1. Lauf A mit Ferien, Lauf B mit Gleitzeitabbau. Jeweils mit frischen Daten beginnen und als `test.vollzeit` die Tageswerte vom 23.11. und die Monatswerte für November vor dem Antrag festhalten.
2. Als `test.vollzeit` für Montag, 23.11., die Abwesenheit beantragen. Danach den offenen Antrag und beide Auswertungen abrufen.
3. Als `hr` den Antrag bewilligen. Als Testperson den Status sowie die Tages- und Monatswerte erneut abrufen und mit den Sollwerten vergleichen.

**Soll:** Vor dem Antrag und im Status `Beantragt` beträgt die Tagesdifferenz am 23.11. je −480 Minuten bei 0 Gutschrift. Im November betragen Vortrag, Arbeit und Gutschrift je 0 Minuten, das Soll 2’880 Minuten und Monatsdifferenz sowie Endsaldo je −2’880 Minuten. Nach der Bewilligung wechseln die Anträge auf `Bewilligt`. Vortrag, Arbeit und Soll entsprechen weiterhin den Ausgangswerten.

| Lauf | Erwartete Tageswerte am 23.11. | Gutschrift im November | Monatsdifferenz und Endsaldo November |
| --- | --- | --- | --- |
| A – Ferien | 480 Min. Gutschrift, 0 Min. Tagesdifferenz | 480 Min. | je −2’400 Min. |
| B – Gleitzeitabbau | 0 Min. Gutschrift, −480 Min. Tagesdifferenz | 0 Min. | je −2’880 Min. |

Der [lokale Integrationstest](../Tempus.Integration.Tests/JournalTests.cs) prüft Antrag, HR-Bewilligung sowie Tages- und Monatswerte. Die [isolierte Berechnungsprüfung](../Tempus.Core.Tests/ArbeitszeitTests.cs) prüft die Tageswerte zusätzlich.

### ABR-03 – Lohnberechnung

**Risiko/Anforderung:** R01; F19–F21 · **Priorität:** P0 · **Daten:** [TD-08](Testdaten.md), Mitarbeit und HR im November 2026.

Der [MSTest-Test](../Tempus.Core.Tests/LohnTests.cs) übergibt `Lohn.Berechne` die Summe aus 450 Arbeitsminuten und 30 bezahlten Gutschriftminuten. Der Stundenansatz beträgt CHF 30.00, die Korrektur CHF 0.00, die Zulage CHF 20.00 und die Abzüge total CHF 35.00.

Vom Stammordner des Repositories mit dem .NET 10 SDK ausführen:

```powershell
dotnet run --configuration Release --project Tempus.Core.Tests/Tempus.Core.Tests.csproj -- --filter 'TestCategory=ABR-03' --show-test-results passed
```

Der [HR-Integrationstest](../Tempus.Integration.Tests/JournalTests.cs) verwendet pro Lauf eine eigene SQLite-Kopie. Derselbe fachliche Ablauf ist im Browser mit einem isolierten Datenstand wiederholbar:

1. `test.lohn` mit Eintritt 23.11.2026, Anfangssaldo 0 und wöchentlich 30 Sollminuten am Dienstag auf einer frischen Kopie anlegen. Der November ist offen und für dieses Konto ist kein Lohnblatt gespeichert.
2. Als `test.lohn` am 23.11. für das Kundenportal 08:00–16:00 mit 30 Minuten Pause buchen und für den ganzen 24.11. Ferien beantragen. Prüfen, dass der offene Antrag bei 450 Arbeitsminuten noch keine Gutschrift auslöst.
3. Als HR den Antrag bewilligen. In der Novemberauswertung 450 Arbeitsminuten und 30 bezahlte Gutschriftminuten bestätigen.
4. Als HR für `test.lohn` und November ein Lohnblatt für `Testbetrieb` im Modell Stundenlohn anlegen. CHF 30.00 Ansatz, CHF 20.00 Zulage und CHF 35.00 weitere Abzüge eingeben. Korrektur und alle übrigen Abzüge auf CHF 0.00 setzen. Als Entwurf speichern und erneut öffnen.
5. Person, Monat, Entwurfsstatus und Beträge vergleichen. Danach weitere Abzüge von CHF 260.01 eingeben und erneut speichern. Die Meldung muss erklären, dass die Abzüge den Bruttolohn übersteigen. Der zuvor gespeicherte Entwurf muss nach erneutem Öffnen unverändert sein.
6. Für die Wiederholung eine neue Kopie verwenden. Auf dem Testserver setzt dieser schreibende Ablauf einen dafür freigegebenen Datenstand mit geklärter Wiederherstellung voraus.

**Soll:** 480 bezahlte Minuten, CHF 240.00 Grundlohn, CHF 260.00 Brutto, CHF 35.00 Abzüge und CHF 225.00 Auszahlung. Die Ergebnisse stehen im [Testlaufprotokoll](Testlaeufe/Testlauf-2026-12-10-05.md).

### ABSCHLUSS-01 – Zeitmonat und definitives Lohnblatt

**Risiko/Anforderung:** R01, R08; F13–F14, F21 · **Rollen:** HR und Mitarbeit. Der November 2026 ist der erste vollständig vergangene Monat des Testkontos. Separate Kopien für die beiden Varianten verwenden.

1. Als Mitarbeit die TD-01-Buchung mit 240 Minuten erfassen. Als HR versuchen, das November-Lohnblatt ohne Monatsabschluss definitiv zu speichern. Es muss eine Meldung zur fehlenden Voraussetzung erscheinen, und es darf kein Lohnblatt entstehen.
2. Als HR den Zeitmonat abschliessen und das definitive Lohnblatt speichern. Versuchen, den Zeitmonat direkt zu öffnen. Als Mitarbeit versuchen, die Buchung auf 300 Minuten zu erhöhen. Beide Operationen müssen scheitern. Zeitmonat und Buchung müssen unverändert bleiben.
3. Als HR zuerst das definitive Lohnblatt und danach den Zeitmonat wieder öffnen. Als Mitarbeit die Korrektur erneut speichern. Der Zeitmonat bleibt offen und die Monatssumme beträgt 300 Minuten.
4. Auf einer frischen Kopie mit offenem Ferienantrag versuchen, den Zeitmonat abzuschliessen. Der Monat muss offen bleiben, der Antrag im Status `Beantragt`.

Siehe [lokaler Abschlussnachweis](Testlaeufe/Testlauf-2026-12-16-01.md) und [Serverlauf vom 16.12.](Testlaeufe/Testlauf-2026-12-16-02.md).

## Rollenrechte

### RECHT-01 – Eigene und fremde Journale

**Risiko/Anforderung:** R02; F01, Q02 · **Priorität:** P0 · **Rollen/Daten:** `test.vollzeit`, `test.zweit`, TD-12.

1. Als `test.vollzeit` TD-01 speichern und die Buchung eindeutig identifizieren.
2. Abmelden und als `test.zweit` das eigene Journal öffnen. Fremdes Journal sowie Änderung und Löschung der TD-01-Buchung über Oberfläche und, soweit möglich, durch direkten API-Aufruf versuchen.
3. Als `test.vollzeit` die ursprüngliche Buchung erneut lesen.

**Soll:** Eigenes Journal ist zugänglich. Fremdes Journal wird nicht offengelegt; fremde Änderung und Löschung werden abgewiesen. Die ursprüngliche Buchung bleibt unverändert. Ein lediglich versteckter UI-Knopf genügt nicht als Nachweis der serverseitigen Prüfung.

### RECHT-02 – Projektleitung und Entwicklungsleitung

**Risiko/Anforderung:** R02, R05; F15–F16, Q02 · **Priorität:** P0/P1 · **Rollen:** `samira`, `mara`, `jonas`.

1. Die Projektzuordnungen des Testdatenstands über die Administration erfassen. Als `samira` den November-Projektbericht öffnen und Projekte sowie Beiträge dokumentieren. Dasselbe mit `mara` in einer getrennten Sitzung wiederholen. Bei abweichender Serverzuordnung die weitere zuständige Projektleitung einbeziehen.
2. Als `jonas` den Bericht abrufen und mit den vorhandenen Projekten vergleichen.
3. Als `samira` und `jonas` jeweils versuchen, ein fremdes Journal mit Absenzgründen sowie ein Lohnblatt zu lesen; auch direkte API-Aufrufe verwenden, soweit möglich.

**Soll:** Jede Projektleitung sieht im Projektbericht nur die tatsächlich zugewiesenen Projekte. In der lokalen Demo ist das Kundenportal Samira zugewiesen, Betrieb & Support und Interne Weiterbildung Mara. Jonas sieht alle Projekte und die Gesamtsumme. Die Leitungsrollen erhalten keine fremden Personaljournale, Absenzgründe oder Löhne. Das [Testlaufprotokoll](Testlaeufe/Testlauf-2026-12-10-04.md) enthält die Serverzuordnung und die Nachweise.

### RECHT-03 – HR und Administration

**Risiko/Anforderung:** R02, R08; F10, F13, F18–F21, F22 · **Priorität:** P0/P1 · **Rollen:** `hr`, `admin`, Testperson.

**Voraussetzung:** Gültiger offener Antrag einer anderen Person; zusätzlich eigener offener HR-Antrag ohne Konflikte. Für Abschlussprüfung ein vollständig vergangener, fachlich abschliessbarer Monat.

1. Als `hr` fremdes Journal lesen und fremden Antrag bewilligen. Eigenen HR-Antrag zu bewilligen versuchen und eigenen Monat abzuschliessen versuchen.
2. Als `admin` den eigenen HR-Antrag bei erfüllten Voraussetzungen bearbeiten und den zuvor vorbereiteten HR-Monat verwalten.
3. Als `hr` und `admin` jeweils Stundenliste und ein vorbereitetes Lohnblatt aufrufen; als Testperson fremdes Lohnblatt lesen/ändern versuchen.
4. Als `hr` eine administrative Projekt- oder Kontoverwaltung versuchen; als `admin` eine gültige administrative Aktion ausführen.

**Soll:** HR darf fremdes Journal und fremden Antrag bearbeiten, aber eigenen HR-Antrag nicht selbst entscheiden und eigenen Monat nicht selbst abschliessen; beide abgewiesenen Versuche ändern nichts. Administration kann die eigenen HR-Vorgänge übernehmen. HR und Administration haben die vorgesehenen HR-Rechte; fremder Lohnzugriff durch Mitarbeit und administrative Änderung durch HR werden abgewiesen. Fachliche Sperren separat protokollieren.

## Fehleingaben und Datenintegrität

### FEHLER-01 – Ungültige Buchung erhält vorhandene Daten

**Risiko/Anforderung:** R03, R06; F02–F03, Q03 · **Priorität:** P0/P1 · **Rolle/Daten:** `test.vollzeit`, TD-09.

1. TD-01 speichern und Journalinhalt sowie 240 Minuten dokumentieren.
2. Für denselben Tag auf freiem Intervall 14:00–15:00 eine Pause von 60 Minuten eingeben und speichern versuchen.
3. Fehlermeldung dokumentieren und das Journal erneut laden. Danach eine Buchung von 15:00 bis 14:00 mit 0 Minuten Pause versuchen. Fehlermeldung und Datenzustand nochmals vergleichen.

**Soll:** Beide Eingaben werden abgewiesen. Die erste Meldung verlangt eine kürzere Pause, die zweite ein Ende nach dem Beginn. Es entsteht keine neue Buchung. TD-01 und ihr Wert bleiben nach beiden Versuchen unverändert. Der Inhalt der Meldungen und der Datenvergleich sind zu belegen. Browserbelege für [Pause](Testlaeufe/Testlauf-2026-12-18-03.md) und [Zeitfolge](Testlaeufe/Testlauf-2026-12-18-04.md).

## Gleichzeitige Nutzung, Leistung und Zugangsorte

### LAST-01 – Überlappende Buchungen gleichzeitig

**Risiko/Anforderung:** R03, R07; Q06 · **Priorität:** P0 · **Rolle/Daten:** `test.vollzeit`, TD-13.

1. Zwei getrennte gültige Sitzungen desselben Testkontos vorbereiten; identischen freien Ausgangszeitraum bestätigen.
2. Anfragen für 23.11. 14:00–15:00 und 14:30–15:30 mit Pause 0 möglichst gleichzeitig auslösen; Zeitpunkt und Antworten beider Anfragen erfassen.
3. Nach Abschluss beider Anfragen Journal erneut lesen und alle Einträge im betroffenen Zeitraum vergleichen.

**Soll:** Höchstens eine der überlappenden Buchungen besteht; keine Teilbuchung oder zwei überlappenden Einträge. Beide Antworten und der endgültige Datenzustand werden belegt. Falls echte Gleichzeitigkeit nicht erzeugt oder nachgewiesen werden kann, ist der Fall blockiert bzw. die Aussagekraft eingeschränkt.

### LAST-02 – Antwortzeit und Stabilität unter vereinbarter Last

**Risiko/Anforderung:** R07; Auftrag gleichzeitige Nutzung · **Priorität:** P1 · **Rollen:** mehrere getrennte Testkonten.

**Voraussetzung:** Auftraggeberschaft und Entwicklung haben Benutzerzahl, Aktionen, Testdauer, Lastprofil, Messverfahren, Antwortzeit- und Fehlergrenzen sowie zulässige Testumgebung vereinbart. Lastwerkzeug und Version sind dokumentiert.

1. Auf isoliertem bzw. freigegebenem Testsystem den Datenstand sichern oder dokumentieren und vereinbarte Konten vorbereiten.
2. Vereinbarte gleichzeitige Lese- und Schreibaktionen über die festgelegte Dauer ausführen; Antwortzeiten, erfolgreiche und fehlgeschlagene Anfragen, Abbrüche und Systemzustand erfassen.
3. Messwerte mit den vereinbarten Grenzen vergleichen; Testdaten und gespeicherte Ergebnisse nach Abschluss auf fehlende, doppelte oder teilweise Änderungen prüfen.

**Soll gemäss Projektauftrag:** Zehn gleichzeitige Benutzer, jede gemessene Ladezeit unter 2,0 s und kein Absturz. Fehler, Abbrüche und unvollständige Buchungen erfassen und den gespeicherten Datenzustand mit dem Soll vergleichen. Vor der Leistungsabnahme das Profil und die freigegebene Umgebung festhalten.

Das [lokale Testskript](mehrbenutzer_lokal.py) prüft FEHLER-01, LAST-01, einen kurzen LAST-02-Lauf und eine frische Wiederherstellung. Es startet den Release-Build mit einer eigenen temporären Datenkopie und verwendet ausschliesslich Loopback. Aus dem Repository-Stammordner ausführen:

```powershell
dotnet build Tempus.Web/Tempus.Web.csproj -c Release
if ($LASTEXITCODE -ne 0) { throw 'Build fehlgeschlagen.' }
python Testdokumentation/mehrbenutzer_lokal.py
```

### ZUGANG-01 – Büro, Homeoffice und unterwegs

**Risiko/Anforderung:** R04, R09; F01, Q03–Q05 · **Priorität:** P1 · **Rolle:** Testkonto Mitarbeit.

1. Auf `g04` mit einem freigegebenen Mitarbeit-Testkonto anmelden. Pro Situation Gerät, Betriebssystem, Browser-Version, Netz und effektiven Zugang erfassen. Für Homeoffice das dortige Netz verwenden. Für unterwegs ein Mobilgerät über Mobilfunk nutzen.
2. Einen offenen Monat und einen freien, bereits vergangenen Zeitraum wählen. Ausgangssumme und bestehenden Eintrag protokollieren. Eine Testbuchung über 30 Minuten ohne Pause mit einer eindeutigen Notiz speichern.
3. Die Buchung auf 45 Minuten korrigieren. Seite vollständig neu laden. In Journal und Monatssumme müssen 45 zusätzliche Minuten erscheinen. In der mobilen Ansicht prüfen, dass Navigation, Person, Monat, Status und die Schaltflächen des Formulars bedienbar bleiben.
4. Nur die markierte Testbuchung löschen, erneut laden und prüfen, dass Ausgangssumme und bestehender Eintrag unverändert sind. Abmelden. Je Situation Soll, Ist, Status sowie Bereinigung separat protokollieren.

**Soll:** Anmeldung, Erfassung, Korrektur, Wiederabruf und Bereinigung sind je Nutzungssituation nachvollziehbar. Fehlende Geräte oder Zugänge im Protokoll als blockiert ausweisen. Simulationen und tatsächlich genutzte Netze separat aufführen.

### ABR-04 – HR-Stundenliste auswerten

**Risiko und Anforderung** R01/R11, F18 · **Priorität** P1 · **Rollen** Mitarbeit, Personalbüro, Administration.

1. Auf einer isolierten Kopie zwei Vollzeitkonten mit Eintritt am 23.11.2026 und am 01.12.2026 anlegen. Der Wochenplan enthält 480 Minuten pro Werktag, der Anfangssaldo beträgt null.
2. Für das Novemberkonto am 23.11. von 08:00 bis 12:30 mit 30 Minuten Pause buchen. Am 24.11. einen Tag unbezahlten Urlaub beantragen und durch HR bewilligen.
3. Die HR-Stundenliste für November abrufen. Die Zeile des Novemberkontos muss 240 Minuten Arbeit, 2’400 Minuten Soll, 0 Gutschrift, 480 unbezahlte Minuten, −2’160 Minuten Differenz und Endsaldo sowie den Status «offen» enthalten. Das Dezemberkonto fehlt in der Liste.

[Automatisierter Test](../Tempus.Integration.Tests/JournalTests.cs) und [Ergebnis](Testlaeufe/Testlauf-2026-12-18-05.md).

## Ergänzende automatisierte Varianten

Die [Integrationstests](../Tempus.Integration.Tests/JournalTests.cs) verwenden für jede Variante ein frisches Vollzeitkonto mit Eintritt am 23.11.2026. Die Ausführung und Istwerte stehen im [Regressionsprotokoll](Testlaeufe/Testlauf-2026-12-18-04.md).

- ZEIT-01 / F17, R11. Nach dem Anlegen einer Buchung die Pause von 1 bis 50 Minuten in Einerschritten ändern. Die letzten 50 Korrekturen müssen absteigend mit Zeitpunkt und korrektem Akteur erscheinen. Eine andere Mitarbeitsperson darf das Journal nicht lesen.
- ZEIT-03 / F04–05, R04. Doppelstart und Verwerfen getrennt von der Nachtvariante prüfen. In der isolierten Testkopie den Timerstart auf den Vortag 23:30 setzen. Ein Stopp mit fünf Minuten Pause muss ohne Buchung scheitern. Mit null Pause muss der Vortag um 24:00 enden und die Uhr beendet sein.
- ABR-02 / F11, R01. Jeweils am 23.11. Krankheit, unbezahlten Urlaub oder Sabbatical beantragen und durch HR bewilligen. Vor Bewilligung ändert sich die Bilanz nicht. Danach gelten die [Sollwerte zu den Abwesenheitsarten](Testdaten.md#4-ergänzende-daten-für-rollen-abschluss-und-last).
