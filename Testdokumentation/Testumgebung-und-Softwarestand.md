# Testumgebung und Softwarestand – Tempus

Lokale Bestandsaufnahme vom 26.11.2026, ergänzt am 18.12.2026 um die Zuordnung der Serverläufe.

## Testobjekt und Identifikation

| Merkmal | Stand |
| --- | --- |
| Anwendung | Tempus, browserbasierte Zeiterfassung |
| Produktversion | 1.1.0 laut `tempus/Tempus.Web/Tempus.Web.csproj` und Bedienungsanleitung |
| Referenz im Pflichtenheft | Quellstand `009b57c`; der lokale HEAD stimmt mit diesem Referenz-Commit überein. |
| Versionskontrolle | Git-Repository im Unterordner `tempus`, Branch `testkonzept/aufgabe-1`, HEAD `009b57c734c803caec9c251e35cf710875018091` vor dem Dokumentations-Commit; Arbeitsverzeichnis vor dieser Dokumentation sauber. |
| Projekt | `tempus/Tempus.sln`; `Tempus.Web` als Startprojekt, `Tempus.Core` für Berechnungsregeln |
| Datenhaltung | SQLite, lokale Datenbankdatei |
| Paketabhängigkeiten | Dapper 2.1.66 und Microsoft.Data.Sqlite 10.0.15 laut Projektdatei |

Der angegebene HEAD beschreibt den Softwarestand vor dem Dokumentations-Commit. Für spätere Testläufe die tatsächlich getestete Version und den Commit oder die Paket-Prüfsumme erneut festhalten.

## Lokale Umgebung

| Merkmal | Ermittelter Stand |
| --- | --- |
| Betriebssystem | Windows 11 Pro, Version 10.0.26200, 64 Bit |
| Architektur | Windows x64 |
| .NET SDK | 10.0.400 |
| .NET- und ASP.NET-Core-Laufzeit | 10.0.11 installiert |
| Browser | Für den bisherigen technischen Kurztest nicht verwendet; Name und Version je Browserlauf festhalten |
| Lokale Adresse für feste Portwahl | `http://127.0.0.1:5184` |
| Netzwerkzugriff | Optional HTTPS mit konfigurierter Adresse und Zertifikat; in dieser Bestandsaufnahme nicht geprüft |

Voraussetzungen für den Quellcodebetrieb: .NET 10 SDK, beschreibbarer Datenordner und beim ersten Wiederherstellen der Pakete gegebenenfalls Zugriff auf NuGet. Port 5184 muss frei sein; alternativ einen anderen freien Port wählen und dokumentieren. Datum und lokale Uhrzeit des Rechners beeinflussen die Auswertung und sind bei zeitabhängigen Tests festzuhalten.

## Ausgangsdaten und Isolation

Die mitgelieferte Ausgangsdatei liegt unter `tempus/Demodaten/tempus.sqlite3`. Ihr am 26.11.2026 ermittelter SHA-256-Wert lautet:

`02102128CBAA8FF66C06A6CCB0C6441907B4FBCB725721C9085C9F34C70415E0`

Laut Bedienungsanleitung enthält sie 50 fiktive Personen, drei Projekte und 1'896 Arbeitsbuchungen; diese Anzahl wurde hier nicht unabhängig nachgezählt. Die Anleitung beschreibt Buchungen vom 01.10. bis 25.11.2026. Die Originaldatei dient als Ausgangsbasis; Tests arbeiten auf einer separaten Kopie.

Für lokale Tests stehen laut Anleitung unter anderem `nora` und `luca` (Mitarbeit), `samira` und `mara` (Projektleitung), `jonas` (Entwicklungsleitung), `hr` und `admin` zur Verfügung. Das lokale Demo-Anfangspasswort ist in `tempus/Verteilung/LIESMICH.md` dokumentiert; für HTTPS gelten gemäss Anleitung besondere Einschränkungen.

## Lokalen Testlauf vorbereiten und starten

1. PowerShell im Projektstamm mit `Tempus.sln` öffnen.
2. Einen neuen, leeren Ordner für den Testlauf anlegen. Beispiel: `New-Item -ItemType Directory -Path .\Testlauf-01`. Falls dieser Ordner bereits existiert, einen neuen Namen wählen und keine bestehende Datenbank überschreiben.
3. Die Ausgangsdaten kopieren: `Copy-Item -LiteralPath .\Demodaten\tempus.sqlite3 -Destination .\Testlauf-01\tempus.sqlite3`.
4. Starten: `dotnet run --project .\Tempus.Web -- --Port 5184 --DataDir (Resolve-Path .\Testlauf-01).Path --NoBrowser true`.
5. `http://127.0.0.1:5184` im Browser öffnen. Für den Lauf Browser und Version, Datum/Uhrzeit, Benutzerkonto, Datenordner und Port protokollieren.
6. Mit Strg+C beenden. Für einen weiteren unveränderten Ausgangszustand einen neuen Testlaufordner mit einer frischen Kopie verwenden. Vor Sicherung oder Kopie der Arbeitsdatenbank die Anwendung beenden.

Diese Anleitung folgt den mitgelieferten Start- und Datenhinweisen. Ein vollständiger Wiederherstellungstest mit genau diesen Schritten steht noch aus.

## Bisheriger technischer Nachweis

Am 26.11.2026 wurde `dotnet build tempus\Tempus.sln --nologo` erfolgreich ausgeführt: 0 Fehler, 0 Warnungen. Bei einem lokalen technischen Kurztest antwortete die Startseite mit HTTP 200; die Anmeldung als `nora` lieferte HTTP 204 und der anschliessende Zustandsabruf HTTP 200. Dieser Kurztest verwendete eine separat erzeugte Datenbank, nicht nachweislich die mitgelieferte Ausgangskopie. Er ersetzt weder Browser- noch Fach-, Rollen- oder Servertests. Der Prozess wurde anschliessend beendet.

## Bereitgestellter Testserver

**Stand vom 19.12.2026.** Testserver [g04](https://g04.ina3a.gbssg.ch/) über HTTPS mit vorgeschalteter Anmeldung und Tempus-Testkonten. Die folgenden Angaben gelten jeweils für den angegebenen Zeitraum.

| Lauf | Belegter Softwarestand und Konfiguration |
| --- | --- |
| 10.12., 01–05 | Die Browserprotokolle nennen Windows und Chrome. Die installierte Serverversion liess sich im Browser nicht ablesen. [Erster Journaltest](Testlaeufe/Testlauf-2026-12-10-01.md) |
| 16.12., 02 | [HTTPS-Lauf](Testlaeufe/Testlauf-2026-12-16-02.md) unter Windows mit Python 3.12. Die drei Frontenddateien entsprachen nach Normalisierung der Zeilenenden dem Referenzstand 1.1.0. Schreibvorgänge liefen auf separaten Testkonten. |
| 18.12., 01–04 | [Büro](Testlaeufe/Testlauf-2026-12-18-01.md), [Simulation](Testlaeufe/Testlauf-2026-12-18-02.md) und [Browserprüfung](Testlaeufe/Testlauf-2026-12-18-03.md) sowie [Slow-4G-Nachtest](Testlaeufe/Testlauf-2026-12-18-04.md) über Chrome auf Windows. Die Versionsangabe vom 16.12. gilt nur als Referenz. |
| 19.12., 01–02 | [Homeoffice](Testlaeufe/Testlauf-2026-12-19-01.md) mit Chrome auf Windows am Heimanschluss. [Smartphone](Testlaeufe/Testlauf-2026-12-19-02.md) mit Chrome über Mobilfunk und ausgeschaltetem WLAN. |

Das lokale Webprojekt deklariert Version 1.1.0 und .NET 10. Gegenüber dem Ausgangsstand `009b57c` enthält der lokale Produktstand `113b3c4` eine Formatänderung in Projektbericht.cs und eine Startkonfiguration. Die [Anwendung](../Tempus.Web/Program.cs) stellt über ihre dokumentierten Aufrufe keine Buildkennung bereit. Für die genaue Zuordnung des laufenden Backends braucht es den Bereitstellungsnachweis der Serververantwortlichen mit Version, Commit und Gültigkeitszeitraum. Auch Serverbetriebssystem und Laufzeit bleiben unbestätigt.

## Lokale Regression und unabhängige Wiederholung

Das [Protokoll der Regression und des Paketstarts](Testlaeufe/Testlauf-2026-12-18-05.md) weist den Release-Quellstand und die SHA-256-Kennung des bestehenden Windows-Pakets separat aus. Aaron Hellmüller wiederholte [FEHLER-01 und die Wiederherstellung](Testlaeufe/Testlauf-2026-12-19-03.md) am 19.12. auf einer isolierten lokalen Kopie.

## Quellen

- `Aufgabenstellung und Bewertungsraster.pdf`: Testumgebung, Nachvollziehbarkeit und Zeitplan.
- `Pflichtenheft Tempus.pdf`: Version 1.1.0 und angegebener Referenzstand.
- `tempus/README.md`, `tempus/Verteilung/LIESMICH.md` und `tempus/Tempus.Web/Tempus.Web.csproj`: Start, Testdaten und technische Konfiguration.
