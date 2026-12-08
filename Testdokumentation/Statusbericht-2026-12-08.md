# Statusbericht M450 – Softwaretest Tempus

**Projekt:** Softwaretest Zeiterfassungssystem, Projekt 001

**Klasse und Gruppe:** Ina3a · g04

**Projektgruppe:** Nicola Bianchini (Projektleitung und Testentwicklung), Nico Reisacher und Aaron Hellmüller (Test)

**Auftraggeber:** Riccardo Russo · **Stichtag und Druckdatum:** 08.12.2026

**Inhaltsverzeichnis** · 1 Projektüberblick, 2 Zielerreichung, 3 Soll-Ist-Vergleich, 4 Aufwände (S. 1) · 5 Abweichungen und Massnahmen, 6 Risiken, 7 Ausblick, Glossar, Quellen (S. 2)

## 1 Projektüberblick

**Gelb.** Sieben lokale Testausführungen sind dokumentiert. Der Testserver war zum geplanten Testzeitpunkt nicht erreichbar. Am 08.12. ist er verfügbar, die Online-Tests stehen noch aus. Für Merges nach main wartet Nicola auf die Pipeline von Nico und das Review durch Aaron. [5, 7]

## 2 Zielerreichung

| Ziel | Stand am 08.12.2026 und Beleg |
| --- | --- |
| Testvorbereitung | **Erreicht.** Testkonzept, Testfälle mit Sollwerten, Rollen, Testdaten und Protokollvorlagen liegen vor. [4] |
| Zeiterfassung und Abrechnung | **Teilweise erreicht.** ZEIT-01 weist 240 Min. nach dem Speichern und +60 Min. nach Korrektur aus. ABR-01 bestätigt +120 Min. am planfreien Tag. ABR-02 ergibt −2’400 Min. Endsaldo bei Ferien und −2’880 Min. bei Gleitzeitabbau. ABR-03 ergibt CHF 225 Auszahlung. [5] |
| Online-Nachweise und Einführungsempfehlung | **Offen.** Browser, Einsatzorte, Rollenrechte, Robustheit, Last und weitere Fachfälle sind auf dem Testserver noch zu prüfen. Vorgabe sind 100 % der Muss- und mindestens 90 % der Soll-Testfälle. Die Quote ist offen. [3, 4, 7] |
| Integration nach main | **Offen.** Nico erstellt die Merge-Pipeline. Aaron prüft sie. Nicola integriert die Teständerungen nach dem Review. [7] |

Lauf 2026-12-03-03 (Tempus 1.1.0, Commit 9ca5dac) belegt vier Berechnungs- und drei Integrationstests. Die Integrationsläufe liefen lokal mit SQLite unter Windows x64 und .NET 10. [5]

## 3 Soll-Ist-Vergleich zum Stichtag

| Grösse | Soll | Ist | Abweichung |
| --- | --- | --- | --- |
| Intern bis Ende Konzept | 18 h / CHF 1’800. [2, 3] | Ca. 14 h / CHF 1’400. [2, 6] | Ca. −4 h / −CHF 400. |
| Intern · Realisierung | 18 h / CHF 1’800 bis Phasenende. [2, 3] | Ca. 5–6 h / CHF 500–600 inkl. 1 h Zwischenbericht. [6, 7] | Restbudget 12–13 h / CHF 1’200–1’300. Kein separates Stichtags-Soll. |
| Externer Aufwand und Kosten | 3 h / CHF 300 fürs Gesamtprojekt. [2] | 0 h / CHF 0 ausgewiesen. [6, 7] | Gesamtbudget von 3 h / CHF 300 noch verfügbar. |
| Statusbericht | 03.12. gemäss GBS-Kickoff. [1] | Zwischenstand vom 03.12., aktualisiert am 08.12. | Aktualisierung +5 Kalendertage zum Berichtsstichtag. |
| Online-Testbeginn | Woche ab 30.11. [1] | 0 Online-Läufe bis 08.12. Server inzwischen verfügbar. [7] | Geplante Startwoche verpasst. Online-Protokolle fehlen. |

## 4 Aufwände

Intern ca. 19–20 h (CHF 1’900–2’000 kalkulatorisch). Basis sind 6 h Vorleistung, ca. 8 h Konzept, ca. 4–5 h Realisierung und 1 h für den Zwischenbericht. Der Zwischenbericht zählt zur Realisierung. Der Gesamtplan umfasst 42 h intern und 3 h extern (CHF 4’500 bei CHF 100/h). Die Konzeptarbeit erfolgte intern mit vorhandenen Mitteln und GitHub. Dafür fielen keine externen Aufwände an. [2, 3, 6, 7]

<!-- PDF page break -->

## 5 Abweichungen und Massnahmen

Nicos Zieltermin ist Donnerstag, 10.12. Die Termine für Online-Start und Review sind Vorschläge.

| Abweichung und Ursache | Massnahme, Zuständigkeit und Termin |
| --- | --- |
| Online-Teststart verpasst, weil der Server zum geplanten Testzeitpunkt nicht erreichbar war. [7] | Nicola koordiniert bis **10.12.** den ersten Online-Lauf. Aaron prüft mit ihm die Kernfälle und protokolliert die Ergebnisse. |
| Teständerungen warten auf den Merge. Die Pipeline und ihr Review stehen aus. [7] | Nico Reisacher erstellt die Pipeline bis **10.12.** Aaron Hellmüller prüft sie bis **11.12.** Nicola Bianchini integriert die Tests nach erfolgreichem Review. |
| Abnahmewerte weichen ab. Im Projektpflichtenheft stehen 42 h Vollzeit pro Woche und 50 gleichzeitige Nutzer. Tempus nennt 40 h und offene Lastgrenzen. Der Projektauftrag nennt 10 Nutzer. [2, 3] | Nico Reisacher klärt mit Riccardo Russo bis **10.12.** Vollzeit-Soll, Nutzerzahl und Lastgrenzen. |
| KI-Unterstützung verkürzte den Konzeptaufwand auf ca. 8 h statt 12 h. [6] | Nicola Bianchini überprüft bis **10.12.** den Restaufwand der Realisierung. |

## 6 Risiken

| Risiko und Auswirkung | Massnahme |
| --- | --- |
| Der verspätete Online-Start verkürzt die Zeit für Nachtests. Abnahmebelege können fehlen. | Nicola priorisiert Zeiterfassung, Abrechnung und Rollenrechte. Offene Nachweise werden im Abschlussbericht aufgeführt. |
| Späte Pipeline-Freigabe verzögert die Integration der Tests. | Nico und Aaron priorisieren Erstellung und Review. Nicola hält die Teständerungen bis dahin im Testbranch. |
| Ungeklärte Sollwerte können zu falschen Abnahmeentscheiden führen. | Nico dokumentiert bestätigte Sollwerte. Aaron und Nico prüfen Rechte, Datenintegrität und Last im Testbetrieb. |

## 7 Ausblick

| Termin | Aktivität und Verantwortung |
| --- | --- |
| 10.12. · Projektarbeit und Präsentation | Nicola zeigt den Stand der Online-Tests und der Integration. Das Testteam protokolliert Version, Ist-Ergebnis und Status. |
| 17.12. · M306-Präsentation | Nicola koordiniert die Präsentation der Ergebnisse und offenen Nachweise. |
| 20.12., 23:59 · M450-Abgabe | Nicola bündelt Testkonzept, Tests, Daten, Anleitung und Belege. Endtermin des ursprünglichen Projektauftrags ist der 14.01.2027. [1, 2] |

Die Abgabe am 20.12. bleibt erreichbar. Die vollständige Zielerreichung hängt vom Verlauf der Online-Tests, der Pipeline-Freigabe und den geklärten Abnahmewerten ab. Restrisiken fliessen in die Einführungsempfehlung ein.

## Glossar

**ABR** Kennung für Abrechnungstests. **CHF** Schweizer Franken. **GBS** Gewerbliches Berufs- und Weiterbildungszentrum St.Gallen. **Gleitzeitsaldo** Vortrag plus Arbeit und Gutschriften minus Sollzeit. **Integrationstest** Prüfung mehrerer Komponenten im Zusammenspiel. **Lasttest** Messung von Leistung und Stabilität bei gleichzeitiger Nutzung. **Merge** Zusammenführen von Änderungen aus einem Branch. **Pipeline** automatisierter Prüfablauf. **Soll-Ist-Vergleich** Abgleich von Plan und Ergebnis. **ZEIT** Kennung für Zeiterfassungstests.

## Quellenverzeichnis

[1] GBS, *M450_Aufgabenstellung_Statusbericht_GBS*, S. 1–2, *Kickoff Softwaretest* und *Aufgabenstellung und Bewertungsraster*.

[2] *Projektauftrag Softwaretest Zeiterfassungssystem*, V1.0, 21.10.2026, Kap. 8 und 10.

[3] *Pflichtenheft M306*, V1.0, Kap. 3–6, und *Pflichtenheft Tempus*, V1.1.0, F07, Q06 und offene Abnahmegrösse.

[4] Tempus, [Testkonzept](Testkonzept.md), [Testfälle](Testfaelle.md), [Anforderungsabdeckung](Anforderungsabdeckung.md) und [offene Entscheidungen](Offene-Fragen-und-Entscheidungen.md).

[5] Tempus, [Testlaufprotokoll 2026-12-03-03](Testlaeufe/Testlauf-2026-12-03-03.md).

[6] Rückmeldung des Projektteams vom 03.12.2026 zu Aufwand und KI-Unterstützung.

[7] Rückmeldung von Nicola Bianchini vom 08.12.2026 zu Online-Tests, Pipeline, Review und Berichtsaufwand.

**Fusszeile PDF** · Statusbericht M450 · Nicola Bianchini, Aaron Hellmüller, Nico Reisacher · Druckdatum 08.12.2026
