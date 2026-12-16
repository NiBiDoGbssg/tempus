# M450-Abgabe · Softwaretest Tempus · Ina3a / g04

Projektteam: Nicola Bianchini, Aaron Hellmüller und Nico Reisacher. Testobjekt: Tempus 1.1.0. Abgabetermin: 20. Dezember 2026, 23:59 Uhr. Die Aufgabenstellung kündigt die Abgabeform separat an. Der bestätigte Abgabekanal war bei der Zusammenstellung offen.

## Abgabeunterlagen

| Bestandteil | Einstieg |
| --- | --- |
| Abschlussbericht und Freigabeempfehlung | [Abschlussbericht-M450-g04.pdf](Abschlussbericht-M450-g04.pdf) · [editierbare Fassung](Abschlussbericht.md) |
| Testkonzept, Risiken und Entscheidungen | [Testkonzept](Testkonzept.md) · [Risikomatrix](Risiken-und-Prioritaeten.md) · [offene Fragen](Offene-Fragen-und-Entscheidungen.md) |
| Manuelle Testfälle, Rollen und Sollwerte | [Testfälle](Testfaelle.md) · [Testdaten](Testdaten.md) · [Rollen und Testkonten](Rollen-und-Testkonten.md) · [Anforderungsabdeckung](Anforderungsabdeckung.md) |
| Automatisierte Tests und Ausgangsdaten | [Berechnungstests](../Tempus.Core.Tests/Tempus.Core.Tests.csproj) · [Integrationstests](../Tempus.Integration.Tests/Tempus.Integration.Tests.csproj) · [lokaler HTTP- und Lasttest](mehrbenutzer_lokal.py) · [SQLite-Demodaten](../Demodaten/tempus.sqlite3) |
| Ausführung und Wiederherstellung | [Ausführungsanleitung](Ausfuehrung-und-Wiederherstellung.md) · [Testumgebung und Softwarestand](Testumgebung-und-Softwarestand.md) |
| Abweichungen und Status | [Abweichungen im Abschlussbericht](Abschlussbericht.md#abweichungen-und-nacharbeiten) · [Fehlerberichtsvorlage](Vorlagen/Fehlerbericht-Vorlage.md) · [Statusbericht vom 08.12.](Statusbericht-2026-12-08.md) |

## Ergebnisnachweise

| Umgebung | Ausgeführte Prüfungen | Protokolle |
| --- | --- | --- |
| `g04` | Zeiterfassung und Summen, Teilzeit, Abwesenheiten sowie Projektberichte und Rollen-Lesezugriffe. | [ZEIT-01](Testlaeufe/Testlauf-2026-12-10-01.md) · [ABR-01](Testlaeufe/Testlauf-2026-12-10-02.md) · [ABR-02](Testlaeufe/Testlauf-2026-12-10-03.md) · [RECHT-02](Testlaeufe/Testlauf-2026-12-10-04.md) |
| Lokale Berechnung und Integration | Berechnungen, Journal und Monatswerte, HR-Lohnentwurf, weitere Rollenrechte und Monatsabschluss. | [Berechnung](Testlaeufe/Testlauf-2026-12-03-02.md) · [Journal und Abrechnung](Testlaeufe/Testlauf-2026-12-03-03.md) · [ABR-03 mit Server-Vorprüfung](Testlaeufe/Testlauf-2026-12-10-05.md) · [Abschlussnachweise](Testlaeufe/Testlauf-2026-12-16-01.md) |
| Lokales HTTP | Fehleingaben, parallele Buchungen, Kurzlast mit zehn Konten und Wiederherstellung. | [Abschlussnachweise vom 16.12.](Testlaeufe/Testlauf-2026-12-16-01.md#fehleingaben-gleichzeitige-nutzung-und-datenwiederherstellung) |

## Bewertungsraster

| Kriterium | Nachweis und bekannte Lücke |
| --- | --- |
| Risiken und Prioritäten | Die [Risikomatrix](Risiken-und-Prioritaeten.md) begründet Risiken, Folgen und Prüfreihenfolge. Der [Abschlussbericht](Abschlussbericht.md) weist Ergebnisse und Restrisiken je Risiko aus. |
| Testziele | Das [Testkonzept](Testkonzept.md) verbindet Risiken mit prüfbaren Sollwerten. [Offene Entscheidungen](Offene-Fragen-und-Entscheidungen.md) enthalten die ungeklärten Sollwerte. |
| Testmethoden | Das [Testkonzept](Testkonzept.md) begründet manuelle und automatisierte Prüfungen. Die [Testdaten](Testdaten.md) enthalten Ausgangslagen und Sollwerte für Normal-, Grenz- und Fehlerfälle. |
| Zeiterfassung | [ZEIT-01](Testlaeufe/Testlauf-2026-12-10-01.md) belegt Erfassen, Ändern und erneutes Laden. Büro, Homeoffice und unterwegs sind als separate Nutzungssituationen offen. |
| Abrechnung | [ZEIT-01](Testlaeufe/Testlauf-2026-12-10-01.md) belegt korrigierte Projektsummen und Monatstotal. [ABR-01](Testlaeufe/Testlauf-2026-12-10-02.md) und [ABR-02](Testlaeufe/Testlauf-2026-12-10-03.md) belegen Teilzeitsaldo und Abwesenheiten mit nachgerechneten Werten. |
| Rollenrechte | [Rollenmatrix](Rollen-und-Testkonten.md), [erlaubte Projektberichte und gesperrte Lesezugriffe auf g04](Testlaeufe/Testlauf-2026-12-10-04.md) sowie [lokale Lese- und Schreibprüfungen](Testlaeufe/Testlauf-2026-12-16-01.md). Weitere Serverprüfungen sind offen. |
| Fehleingaben | [FEHLER-01](Testlaeufe/Testlauf-2026-12-16-01.md) dokumentiert zwei Fehlertexte und unveränderte gespeicherte Daten nach beiden Versuchen. Die Darstellung im Browser ist offen. |
| Gleichzeitige Nutzung | [LAST-01 und LAST-02](Testlaeufe/Testlauf-2026-12-16-01.md) dokumentieren Aktionen, Antwortzeiten, erwartete Statuscodes und Datenabgleich. Der Lastnachweis auf `g04` ist offen. |
| Wiederholbarkeit | [Testfälle](Testfaelle.md), [Anleitung](Ausfuehrung-und-Wiederherstellung.md) und [Wiederherstellungsnachweis](Testlaeufe/Testlauf-2026-12-16-01.md) dokumentieren Ausgangsstand, Prüfschritte und Checks. Eine Wiederholung durch eine andere Person ist offen. |
| Ergebnisnachweise | Die Protokolle oben enthalten Soll/Ist, Status und Teststand. Der [Abschlussbericht](Abschlussbericht.md) nennt die Freigabeempfehlung, Abweichungen und Testlücken. |

## Lokal ausführen

Voraussetzungen: .NET 10 SDK, für den ersten Paketbezug Zugriff auf NuGet sowie Python 3.12 für den lokalen HTTP- und Lasttest. Die folgenden Befehle im Stammordner des entpackten Projekts ausführen. Die Fehlercodes prüfen oder die Befehle einzeln ausführen.

```powershell
dotnet run --project Tempus.Core.Tests --configuration Release
if ($LASTEXITCODE -ne 0) { throw 'Berechnungstests fehlgeschlagen.' }
dotnet run --project Tempus.Integration.Tests --configuration Release
if ($LASTEXITCODE -ne 0) { throw 'Integrationstests fehlgeschlagen.' }
python Testdokumentation/mehrbenutzer_lokal.py
if ($LASTEXITCODE -ne 0) { throw 'Lokaler HTTP-Test fehlgeschlagen.' }
```

Die Integrationstests erstellen pro Fall eine isolierte Kopie der Demodaten im Arbeitsspeicher. Das Python-Skript startet den mit dem Integrationsprojekt gebauten Release-Stand auf Loopback und legt eine separate temporäre Datenbank an. Für manuelle Prüfungen die [Ausführungs- und Wiederherstellungsanleitung](Ausfuehrung-und-Wiederherstellung.md) verwenden. Zugangsdaten für die bereitgestellte Serverinstanz werden separat über die Schule bezogen.
