# M450-Abgabe · Softwaretest Tempus · Ina3a / g04

Projektteam: Nicola Bianchini, Aaron Hellmüller und Nico Reisacher. Referenzversion: Tempus 1.1.0. Abgabetermin: 20. Dezember 2026, 23:59 Uhr. Die Abgabe erfolgt in Microsoft Teams als ZIP-Datei mit einem Link zum [GitHub-Repository](https://github.com/NiBiDoGbssg/tempus).

## Abgabeunterlagen

| Bestandteil | Einstieg |
| --- | --- |
| Abschlussbericht und Freigabeempfehlung | [Abschlussbericht-M450-g04.pdf](Abschlussbericht-M450-g04.pdf) · [editierbare Fassung](Abschlussbericht.md) |
| Testkonzept, Risiken und Entscheidungen | [Testkonzept](Testkonzept.md) · [Risikomatrix](Risiken-und-Prioritaeten.md) · [offene Fragen](Offene-Fragen-und-Entscheidungen.md) |
| Manuelle Testfälle, Rollen und Sollwerte | [Testfälle](Testfaelle.md) · [Testdaten](Testdaten.md) · [Rollen und Testkonten](Rollen-und-Testkonten.md) · [Anforderungsabdeckung](Anforderungsabdeckung.md) |
| Automatisierte Tests und Ausgangsdaten | [Berechnungstests](../Tempus.Core.Tests/Tempus.Core.Tests.csproj) · [Integrationstests](../Tempus.Integration.Tests/Tempus.Integration.Tests.csproj) · [lokaler HTTP- und Lasttest](mehrbenutzer_lokal.py) · [SQLite-Demodaten](../Demodaten/tempus.sqlite3) |
| Ausführung und Wiederherstellung | [Ausführungsanleitung](Ausfuehrung-und-Wiederherstellung.md) · [Testumgebung und Softwarestand](Testumgebung-und-Softwarestand.md) |
| Abweichungen | [Abweichungen im Abschlussbericht](Abschlussbericht.md#abweichungen-und-nacharbeiten) · [PERF-01](Fehlerberichte/PERF-01.md) |

## Ergebnisnachweise

| Umgebung | Ausgeführte Prüfungen | Protokolle |
| --- | --- | --- |
| `g04` | Zeiterfassung und Summen, Teilzeit, Abwesenheiten sowie Projektberichte und Rollen-Lesezugriffe. | [ZEIT-01](Testlaeufe/Testlauf-2026-12-10-01.md) · [ABR-01](Testlaeufe/Testlauf-2026-12-10-02.md) · [ABR-02](Testlaeufe/Testlauf-2026-12-10-03.md) · [RECHT-02](Testlaeufe/Testlauf-2026-12-10-04.md) |
| `g04` | Ergänzende Rollenprüfungen, Lohnentwurf, Monatsabschluss, Fehleingaben, gleichzeitige Schreibvorgänge und Lastgrenze. | [Serverlauf vom 16.12.](Testlaeufe/Testlauf-2026-12-16-02.md) · [PERF-01](Fehlerberichte/PERF-01.md) |
| `g04` im Browser | Zeiterfassung im Büro, Simulation der schmalen Ansicht und eines gedrosselten Netzes sowie verständliche Meldung bei einer ungültigen Pause. | [Bürolauf](Testlaeufe/Testlauf-2026-12-18-01.md) · [Simulation](Testlaeufe/Testlauf-2026-12-18-02.md) · [Fehleingabe](Testlaeufe/Testlauf-2026-12-18-03.md) |
| `g04` im Homeoffice | Testbuchung erfasst, korrigiert und nach Neuladen bestätigt. Anschliessend Ausgangsstand wiederhergestellt. | [Homeoffice-Lauf](Testlaeufe/Testlauf-2026-12-19-01.md) |
| `g04` auf dem Smartphone | Chrome über Mobilfunk bei ausgeschaltetem WLAN. Die 45 Minuten blieben nach Neuladen gespeichert, und die Monatssumme passte sich an. | [Smartphone-Lauf](Testlaeufe/Testlauf-2026-12-19-02.md) |
| Lokal und g04 | Regression, erneuter Slow-4G-Lauf und zweiter Browserfehler | [Lauf vom 18.12.](Testlaeufe/Testlauf-2026-12-18-04.md) |
| Lokale Berechnung und Integration | Berechnungen, Journal und Monatswerte, HR-Lohnentwurf, weitere Rollenrechte und Monatsabschluss. | [Berechnung](Testlaeufe/Testlauf-2026-12-03-02.md) · [Journal und Abrechnung](Testlaeufe/Testlauf-2026-12-03-03.md) · [ABR-03 mit Server-Vorprüfung](Testlaeufe/Testlauf-2026-12-10-05.md) · [Abschlussnachweise](Testlaeufe/Testlauf-2026-12-16-01.md) |
| Lokales HTTP | Fehleingaben, parallele Buchungen, Kurzlast mit zehn Konten und Wiederherstellung. | [Abschlussnachweise vom 16.12.](Testlaeufe/Testlauf-2026-12-16-01.md#fehleingaben-gleichzeitige-nutzung-und-datenwiederherstellung) |

Die [lokale Regression mit HR-Stundenliste und Paketstart](Testlaeufe/Testlauf-2026-12-18-05.md) ergänzt die Servernachweise.

## Bewertungsraster

Die [Nachweismatrix](Bewertungsraster-Nachweise.md) führt die zugehörigen Belege für alle 30 Teilaspekte und den teilweise belegten Versionsnachweis auf. Die [Anforderungsabdeckung](Anforderungsabdeckung.md) enthält zusätzlich einen Abgleich mit dem Projektpflichtenheft M306 und führt offene Entscheide und Testvarianten auf.

Aaron Hellmüller wiederholte FEHLER-01 mit dem unten dokumentierten HTTP-Skript auf einer frischen lokalen Kopie der Demodaten. Das [Protokoll](Testlaeufe/Testlauf-2026-12-19-03.md) belegt die Wiederholbarkeit für Rasterpunkt 27. Für eine separate manuelle Prüfung steht die [Browser-Anleitung](Wiederholung-FEHLER-01.md) bereit.

## Umfang der Abgabe

- Das Projekt mit Tempus-Quellcode, den beiden Testprojekten, der unveränderten Demo-Datenbank, Startdateien und den zugehörigen Lizenzhinweisen übernehmen.
- Die oben verlinkte Testdokumentation, die ausgefüllten lokalen und g04-Testprotokolle, den Fehlerbericht und die Wiederholungsanleitung mitnehmen. Die Protokolle halten auch blockierte und fehlgeschlagene Durchläufe fest.
- Der Kickoff-Check, leere Protokollvorlagen und die beiden Statusbericht-Entwürfe bleiben in der Projekthistorie. Statusbericht und Präsentation folgen den separaten M306-Abgabevorgaben.
- Alte Pakete, Arbeitsdatenbanken, lokale Zugangsdaten, Build-Ausgaben und temporäre Prüfdateien aus der Abgabe ausschliessen.

Das endgültige Paket gemäss Abgabevorgabe in einem frischen Ordner öffnen. Diese Übersicht und den Abschlussbericht aufrufen und die nachstehenden Testbefehle aus dem entpackten Projektstamm ausführen.

## Lokal ausführen

Voraussetzungen: .NET 10 SDK, für den ersten Paketbezug Zugriff auf NuGet sowie Python 3.12 für den lokalen HTTP- und Lasttest. Die folgenden Befehle im Stammordner des entpackten Projekts ausführen. Die Fehlercodes prüfen oder die Befehle einzeln ausführen.

```powershell
foreach ($projekt in 'Tempus.Core.Tests', 'Tempus.Integration.Tests') {
    dotnet build $projekt -c Release --disable-build-servers -m:1 -p:UseSharedCompilation=false
    if ($LASTEXITCODE -ne 0) { throw "Build fehlgeschlagen: $projekt" }
}
dotnet run --project Tempus.Core.Tests --configuration Release --no-build
if ($LASTEXITCODE -ne 0) { throw 'Berechnungstests fehlgeschlagen.' }
dotnet run --project Tempus.Integration.Tests --configuration Release --no-build
if ($LASTEXITCODE -ne 0) { throw 'Integrationstests fehlgeschlagen.' }
python Testdokumentation/mehrbenutzer_lokal.py
if ($LASTEXITCODE -ne 0) { throw 'Lokaler HTTP-Test fehlgeschlagen.' }
```

Die Integrationstests erstellen pro Fall eine isolierte Kopie der Demodaten im Arbeitsspeicher. Das Python-Skript startet den mit dem Integrationsprojekt gebauten Release-Stand auf Loopback und legt eine separate temporäre Datenbank an. Für manuelle Prüfungen die [Ausführungs- und Wiederherstellungsanleitung](Ausfuehrung-und-Wiederherstellung.md) verwenden. Zugangsdaten für die bereitgestellte Serverinstanz werden separat über die Schule bezogen.
