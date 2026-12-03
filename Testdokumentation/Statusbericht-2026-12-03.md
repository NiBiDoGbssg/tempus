# Statusbericht M450 – Softwaretest Tempus

**Projekt:** Softwaretest Zeiterfassungssystem, Projekt 001

**Klasse und Gruppe:** Ina3a · g04

**Projektgruppe:** Nicola Bianchini (Projektleitung), Aaron Hellmüller und Nico Reisacher (Test)

**Auftraggeber:** Riccardo Russo · **Stichtag und Druckdatum:** 03.12.2026

**Inhaltsverzeichnis** · 1 Projektüberblick, 2 Zielerreichung, 3 Soll-Ist-Vergleich, 4 Aufwände (S. 1) · 5 Abweichungen und Massnahmen, 6 Risiken, 7 Ausblick, Glossar, Quellen (S. 2)

## 1 Projektüberblick

**Gelb.** Ziel ist eine belastbare Empfehlung zur Einführung von Tempus. Die Testvorbereitung steht, lokal sind sieben Testausführungen bestanden. Der fehlende Testserverzugang blockiert die offiziellen Läufe und gefährdet den Terminplan.

## 2 Zielerreichung

| Ziel | Stand am 03.12.2026 und Beleg |
| --- | --- |
| Testvorbereitung | **Erreicht.** Testkonzept, Kernfälle mit Sollwerten, Rollen, Testdaten und Protokollvorlagen liegen vor. [4] |
| Zeiterfassung und Abrechnung | **Teilweise erreicht.** ZEIT-01 bestätigt 240 Min. nach dem Speichern und je +60 Min. in Monats- und Projektsumme nach Korrektur. ABR-01 ergibt +120 Min. am planfreien Tag. ABR-02 ergibt bei 2’880 Min. Monatssoll −2’400 Min. Endsaldo bei Ferien und −2’880 Min. bei Gleitzeitabbau. ABR-03 ergibt CHF 225 Auszahlung. [5] |
| Offizielle Nachweise und Einführungsempfehlung | **Offen.** Es fehlen Nachweise für Browser und Einsatzorte, monatlichen Teilzeitsaldo, Rollenrechte, Robustheit, Last und Bedienbarkeit. Das Ausführungsziel liegt bei 100 % der Muss- und mindestens 90 % der Soll-Testfälle. Die Quote ist noch offen. [3, 4] |

Lauf 2026-12-03-03 (Tempus 1.1.0, Commit 9ca5dac) belegt vier Berechnungs- und drei Integrationstests. Die Integrationstests liefen lokal auf der Anwendungsschicht mit SQLite unter Windows x64 und .NET 10. [5]

## 3 Soll-Ist-Vergleich zum Stichtag

| Grösse | Soll | Ist | Abweichung |
| --- | --- | --- | --- |
| Intern bis Ende Konzept | 18 h / CHF 1’800. [2, 3] | Ca. 14 h / CHF 1’400. [2, 6] | Ca. −4 h / −CHF 400. |
| Intern · Realisierung bis 03.12. | Bis Phasenende 18 h / CHF 1’800. [2, 3] | Ca. 4–5 h / CHF 400–500. [6] | Restbudget 13–14 h / CHF 1’300–1’400. Kein separates Stichtags-Soll. |
| Externer Aufwand und Kosten | 3 h / CHF 300 für die geplante Bereitstellung, Gesamtprojekt. [2] | 0 h externer Aufwand und CHF 0 bezahlte Ausgaben bis 03.12. [6] | Das externe Gesamtbudget von 3 h / CHF 300 ist bisher unbeansprucht. |
| Zwischenstand | 12.11. im Projektauftrag, 03.12. im GBS-Kickoff. [1, 2] | Bericht und lokale Protokolle liegen per 03.12. vor. | +21 Kalendertage zum ursprünglichen Berichtsdatum. Stand gemäss GBS-Kickoff. |
| Serverstart | Testbeginn in der Woche ab 30.11. [1] | Bis 03.12. kein Zugang, 0 offizielle Läufe. | Start ausstehend. Kein fixer Starttag vorgegeben. |
| Testergebnisse | Kernabläufe auf Testserver prüfen und protokollieren. [1, 3] | 7 lokale Ausführungen bestanden, siehe Abschnitt 2. [5] | Prüfprotokolle für die Serverumgebung fehlen. |

## 4 Aufwände

Intern ca. 18–19 h (CHF 1’800–1’900 kalkulatorisch). Basis sind 6 h dokumentierte Vorleistung und die Teamschätzung von 8 h fürs Konzept und 4–5 h für die Realisierung. Der Gesamtplan umfasst 42 interne und 3 externe Personenstunden (CHF 4’500 bei CHF 100/h). Externe Stunden sind für Testumgebung, Daten und Konten vorgesehen. [2, 3, 6]

<!-- PDF page break -->

## 5 Abweichungen und Massnahmen

Die folgenden Massnahmen haben vorgeschlagene interne Zieltermine.

| Abweichung und Ursache | Massnahme, Zuständigkeit und Zieltermin |
| --- | --- |
| Der Zugang zum Testserver fehlt. | Nicola Bianchini klärt bis **04.12.** Freigabe, Softwarestand, Konten und Testdaten mit Riccardo Russo und der zuständigen IT. Bei weiter fehlendem Zugang am **07.12.** Testumfang und Termine abstimmen. |
| Die Abnahmevorgaben unterscheiden sich. Das Projektpflichtenheft nennt 42 h/Woche bei Vollzeit und 50 gleichzeitige Nutzer. Tempus definiert 40 h/Woche und lässt die Lastgrenzen offen. Im Projektauftrag stehen 10 gleichzeitige Nutzer. [2, 3] | Nico Reisacher klärt bis **07.12.** mit Riccardo Russo Vollzeit-Soll, Benutzerzahl, Messverfahren, Antwortzeit und Stabilitätsgrenzen. Entscheide dokumentieren. |
| Das Konzept beanspruchte ca. 4 h weniger als geplant. Die Realisierung läuft noch. | Nicola Bianchini überprüft bis **10.12.** den Restaufwand für die priorisierten Serverläufe gegen das verbleibende Phasenbudget. |

## 6 Risiken

| Risiko und Auswirkung | Massnahme |
| --- | --- |
| Später Serverstart verkürzt das Zeitfenster für Nachtests und gefährdet die vollständige Abnahme. | Nicola Bianchini priorisiert Zeiterfassung, Abrechnung und Rollenrechte. Ausfälle und ihre Folgen im Abschlussbericht ausweisen. |
| Ungeklärte Sollwerte können zu falschen Abnahmeentscheiden führen. Ungeprüfte Rollen und Parallelzugriffe lassen Datenschutz- und Datenrisiken offen. | Nico Reisacher prüft Salden mit nachgerechneten Sollwerten, Fehleingaben und Last. Aaron Hellmüller prüft erlaubte und verweigerte Zugriffe. |

## 7 Ausblick

| Termin | Aktivität und Verantwortung |
| --- | --- |
| Bis 10.12. · Projektarbeit und Präsentation | Aaron Hellmüller und Nico Reisacher starten nach Freigabe die Kernprüfungen. Version, Ist-Ergebnis und Status erfassen. Aaron meldet kritische Fehler innerhalb von 24 h, hohe innerhalb von 48 h. Die Entwicklung behebt, das Testteam prüft Korrekturen erneut. [2, 3] |
| 17.12. · M306-Präsentation | Nicola Bianchini koordiniert die Präsentation der Ergebnisse und Lücken. |
| 20.12., 23:59 · M450-Abgabe | Nicola Bianchini bündelt Testkonzept, ausführbare Tests, Daten, Anleitung und Belege. Endtermin des ursprünglichen Projektauftrags: 14.01.2027. [1, 2] |

Die M450-Abgabe am 20.12. ist weiterhin erreichbar. Die vollständigen Testziele sind gefährdet, solange Zugang und Abnahmewerte offen sind. Fehlt der Zugang am 07.12. weiterhin, legt Nicola mit Riccardo Russo den machbaren Testumfang fest. Lücken und Restrisiken fliessen in die Einführungsempfehlung ein.

## Glossar

**ABR** Kennung für Abrechnungstests. **CHF** Schweizer Franken. **GBS** Gewerbliches Berufs- und Weiterbildungszentrum St.Gallen. **Gleitzeitsaldo** Vortrag plus Arbeitszeit und Gutschriften minus Sollzeit. **Grenzfall** Fall an einer Regelgrenze. **Integrationstest** Prüfung des Zusammenspiels mehrerer Komponenten. **IT** Informationstechnik. **Lasttest** Messung von Antwortzeit und Stabilität bei gleichzeitiger Nutzung. **Personenstunde (h)** Arbeitsstunde einer Person. **Retest** Nachprüfung eines behobenen Fehlers. **Soll-Ist-Vergleich** Abgleich von Plan und Ergebnis. **SQLite** eingebettete Datenbank. **ZEIT** Kennung für Tests zur Zeiterfassung.

## Quellenverzeichnis

[1] GBS, *M450_Aufgabenstellung_Statusbericht_GBS*, S. 1–2, *Kickoff Softwaretest* und *Aufgabenstellung und Bewertungsraster*.

[2] *Projektauftrag Softwaretest Zeiterfassungssystem*, V1.0, 21.10.2026, Kap. 8 und 10.

[3] *Pflichtenheft M306*, V1.0, Kap. 3–6, und *Pflichtenheft Tempus*, V1.1.0, F07, Q06 und offene Abnahmegrösse.

[4] Tempus, [Testkonzept](Testkonzept.md), [Testfälle](Testfaelle.md), [Anforderungsabdeckung](Anforderungsabdeckung.md), [offene Entscheidungen](Offene-Fragen-und-Entscheidungen.md).

[5] Tempus, [Testlaufprotokoll 2026-12-03-03](Testlaeufe/Testlauf-2026-12-03-03.md).

[6] Rückmeldung des Projektteams vom 03.12.2026 zu Zeitaufwand und Ausgaben.

**Fusszeile PDF** · Statusbericht M450 · Nicola Bianchini, Aaron Hellmüller, Nico Reisacher · Druckdatum 03.12.2026
