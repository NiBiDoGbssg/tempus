# Statusbericht M450 – Softwaretest Tempus

**Projekt:** Softwaretest Zeiterfassungssystem, Projekt 001

**Klasse und Gruppe:** Ina3a · Projektteam 001

**Projektgruppe:** Nicola Bianchini (Projektleitung), Aaron Hellmüller und Nico Reisacher (Test)

**Auftraggeber:** Riccardo Russo · **Stichtag und Druckdatum:** 03.12.2026

**Inhaltsverzeichnis** · 1 Projektüberblick, 2 Zielerreichung, 3 Soll-Ist-Vergleich, 4 Aufwände (S. 1) · 5 Abweichungen und Massnahmen, 6 Risiken, 7 Ausblick, Glossar, Quellen (S. 2)

## 1 Projektüberblick

**Gelb.** Ziel ist eine belastbare Empfehlung zur Einführung von Tempus. Die Testvorbereitung steht, lokal sind sieben Testausführungen bestanden. Der fehlende Testserverzugang blockiert die offiziellen Läufe und gefährdet den Terminplan.

## 2 Zielerreichung

| Ziel | Stand am 03.12.2026 und Beleg |
| --- | --- |
| Testvorbereitung | **Erreicht.** Testkonzept, Kernfälle mit Sollwerten, Rollen, Testdaten und Protokollvorlagen liegen vor. [4] |
| Zeiterfassung und Abrechnung | **Teilweise erreicht.** ZEIT-01 bestätigt 240 Min. nach dem Speichern und je +60 Min. in Monats- und Projektsumme nach Korrektur. ABR-01 ergibt +120 Min. am planfreien Tag. ABR-02 ergibt im November −2’400 Min. bei Ferien und −2’880 Min. bei Gleitzeitabbau. ABR-03 ergibt CHF 225 Auszahlung. [5] |
| Offizielle Nachweise und Einführungsempfehlung | **Offen.** Es fehlen Nachweise für Browser und Einsatzorte, monatlichen Teilzeitsaldo, Rollenrechte, Robustheit, Last und Bedienbarkeit. Das Ausführungsziel liegt bei 100 % der Muss- und mindestens 90 % der Soll-Testfälle. Die Quote ist noch nicht ermittelt. [3, 4] |

Lauf 2026-12-03-03 (Tempus 1.1.0, Commit 9ca5dac) belegt vier Berechnungs- und drei Integrationstests. Die Integrationstests liefen lokal auf der Anwendungsschicht mit SQLite unter Windows x64 und .NET 10. [5]

## 3 Soll-Ist-Vergleich zum Stichtag

| Grösse | Soll | Ist | Abweichung |
| --- | --- | --- | --- |
| Interner Aufwand und Kosten | 18 h / CHF 1’800 bis Ende Konzept. Gesamt 42 h / CHF 4’200. [2, 3] | 6 h Vorleistung laut Projektauftrag (CHF 600 kalkulatorisch). Weitere Ist-Werte nicht belegt. | Nicht berechenbar. Vollständige Ist-Daten und Zeitbudget für den Stichtag fehlen. |
| Aufwand und Kosten ausserhalb des Teams | 3 h / CHF 300 für Auftraggeber und IT, geschätzt für das Gesamtprojekt. [2] | Ist-Aufwand und Ausgaben nicht bestätigt. | Nicht berechenbar. |
| Zwischenstand | 12.11. im Projektauftrag, 03.12. im GBS-Kickoff. [1, 2] | Bericht mit lokalen Protokollen vom 03.12. erstellt. | +21 Kalendertage zum ursprünglichen Berichtsdatum. GBS-Stichtag eingehalten. |
| Serverstart und Ergebnisse | Testbeginn in der Woche ab 30.11. [1] | 0 offizielle Serverläufe. 7 lokale Ausführungen bestanden. [5] | Serverstart ausstehend. Lokale Ergebnisse liegen als Vorprüfung vor. |

## 4 Aufwände

Intern sind 6 h für Initialisierung, 12 h für Konzept, 18 h für Realisierung und 6 h für den Abschluss vorgesehen. Kalkuliert wird mit CHF 100 je Personenstunde. Die geschätzten 3 h ausserhalb des Teams betreffen Testumgebung, Testdaten und Konten. Der Gesamtplan beträgt CHF 4’500. Weitere externe Leistungen sind im Projektauftrag nicht budgetiert. Der Verrechnungssatz ist ein Planwert. Für die Realisierung liegt kein auf den Stichtag datierter Stundenplan vor.

<!-- PDF page break -->

## 5 Abweichungen und Massnahmen

Die folgenden Massnahmen haben vorgeschlagene interne Zieltermine.

| Abweichung und Ursache | Massnahme, Zuständigkeit und Zieltermin |
| --- | --- |
| Der Zugang zum Testserver fehlt. | Nicola Bianchini klärt bis **04.12.** Freigabe, Softwarestand, Konten und Testdaten mit Riccardo Russo und der zuständigen IT. Bei weiter fehlendem Zugang am **07.12.** Testumfang und Termine abstimmen. |
| Die Abnahmevorgaben unterscheiden sich. Das Projektpflichtenheft nennt 42 h/Woche bei Vollzeit und 50 gleichzeitige Nutzer. Tempus definiert 40 h/Woche und lässt die Lastgrenzen offen. Im Projektauftrag stehen 10 gleichzeitige Nutzer. [2, 3] | Nico Reisacher klärt bis **07.12.** mit Riccardo Russo Vollzeit-Soll, Benutzerzahl, Messverfahren, Antwortzeit und Stabilitätsgrenzen. Entscheide dokumentieren. |
| Aufwand und Kosten zum Stichtag sind nur teilweise nachvollziehbar. | Nicola Bianchini gleicht bis **07.12.** Arbeitsjournal und Rückmeldung der Auftraggeberseite ab und ergänzt die Soll-Ist-Abweichung. |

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

Die M450-Abgabe bleibt erreichbar. Die vollständigen Testziele hängen von einer zeitnahen Serverfreigabe und geklärten Abnahmewerten ab. Die Einführungsempfehlung folgt nach Auswertung, Nachtests und Beurteilung der Restrisiken.

## Glossar

**CHF** Schweizer Franken. **Gleitzeitsaldo** Vortrag plus Arbeitszeit und Gutschriften minus Sollzeit. **Grenzfall** Fall an einer Regelgrenze. **Integrationstest** Prüfung des Zusammenspiels mehrerer Komponenten. **Lasttest** Messung von Antwortzeit und Stabilität bei gleichzeitiger Nutzung. **Personenstunde (h)** Arbeitsstunde einer Person. **Retest** Nachprüfung eines behobenen Fehlers. **Soll-Ist-Vergleich** Abgleich von Plan und Ergebnis. **SQLite** eingebettete Datenbank.

## Quellenverzeichnis

[1] GBS, *M450_Aufgabenstellung_Statusbericht_GBS*, S. 1–2, *Kickoff Softwaretest* und *Aufgabenstellung und Bewertungsraster*.

[2] *Projektauftrag Softwaretest Zeiterfassungssystem*, V1.0, 21.10.2026, Kap. 8 und 10.

[3] *Pflichtenheft M306*, V1.0, Kap. 3–6, und *Pflichtenheft Tempus*, V1.1.0, F07, Q06 und offene Abnahmegrösse.

[4] Tempus, [Testkonzept](Testkonzept.md), [Testfälle](Testfaelle.md), [Anforderungsabdeckung](Anforderungsabdeckung.md), [offene Entscheidungen](Offene-Fragen-und-Entscheidungen.md).

[5] Tempus, [Testlaufprotokoll 2026-12-03-03](Testlaeufe/Testlauf-2026-12-03-03.md).

**Fusszeile PDF** · Statusbericht M450 · Nicola Bianchini, Aaron Hellmüller, Nico Reisacher · Druckdatum 03.12.2026
