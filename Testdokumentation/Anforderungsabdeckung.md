# Anforderungsabdeckung – Tempus

Stand 20.12.2026. Die Übersicht bewertet, ob die vorhandenen [Testfälle](Testfaelle.md) konkrete Prüfschritte und Sollwerte für die jeweilige Anforderung enthalten. **Teilweise** bedeutet, dass einzelne Aspekte abgedeckt sind. **Offen** bedeutet, dass ein geeigneter konkreter Testfall fehlt. Die ausgeführten Prüfungen sind mit ihren Protokollen verknüpft.

## Reichweite der ausgeführten Prüfungen

Für **29 von 31 Produktanforderungen (93,5 %)** liegt mindestens ein ausgeführter fachlicher Teilnachweis vor. Gezählt werden F01–F23 sowie Q02–Q07 jeweils einmal. Grundlage sind die [lokalen Regressionstests und die Paketprüfung](Testlaeufe/Testlauf-2026-12-18-05.md) sowie die [Serverprüfungen](M450-Abgabe.md#ergebnisnachweise). Ein einzelner geprüfter Aspekt reicht für diese Bestandsaufnahme. Die vollständige Erfüllung einer Anforderung kann weitere Varianten erfordern.

Für Q01 (Sitzungsschutz) und Q08 (Migration und Entwicklungsbetrieb) fehlt ein gezielter Ergebnisnachweis. Q05 zählt aufgrund der Browserläufe auf dem Desktop und dem Smartphone über Mobilfunk als teilweise belegt. Der geräteübergreifende Abgleich derselben Buchung und die übrigen Zugangsvoraussetzungen sind offen.

## Auswertung für Muss und Hoch

Die Einzelprioritäten sind aus den Systemzielen 1–3, 7 und 8 des Projektauftrags, den Muss-Anforderungen des Projektpflichtenhefts M306 und den Risiken R01–R11 hergeleitet. Für die technische Auswertung gelten die Sollwerte von Tempus 1.1.0. Die Zuordnung dient der Abgabeauswertung. Die formelle Bestätigung der Auftraggeberschaft liegt in den Unterlagen nicht vor.

| Priorität | Produktanforderungen | Begründung |
| --- | --- | --- |
| Muss (23) | F01–F15, F17–F21, F23, Q02, Q05 | Zeiterfassung, Berechnung, Monatsabschluss, Auditierbarkeit und Zugriffskontrolle im Kernbetrieb. Der Zugriff aus den drei Nutzungssituationen gehört zum Projektauftrag. |
| Hoch (6) | F16, F22, Q01, Q03, Q06, Q07 | Korrekte Verwaltung von Konten und Projekten, Sitzungsschutz, Fehlermeldungen und mobile Bedienung, konkurrierende Schreibvorgänge sowie Wiederherstellung. |
| Ergänzend (2) | Q04, Q08 | Die portable Offline-Ausgabe und Migration ergänzen den Kernbetrieb auf g04. |

**Abdeckung nach Systemziel 4: 28 von 29 Muss-/Hoch-Anforderungen (96,6 %).** Kriterium ist mindestens ein ausgeführter Teilnachweis am Produkt. Dazu zählen lokale und g04-Nachweise, die in der Matrix gekennzeichnet sind. Q01 fehlt. Ungeprüfte Varianten bleiben in der Matrix sichtbar.

**Bestanden auf g04 für Systemziel 6: 9 von 14 Muss-Testfällen (64,3 %).** Gezählt wird je Fall-ID. Lokal bestandene Prüfungen und g04-Teilnachweise weisen die jeweilige Variante nach. Für ein bestandenes Gesamtergebnis wird die vollständige Prüfung der vorgesehenen Soll-Ergebnisse auf g04 verlangt. Für die Freigabe unter Auflagen wären bei 14 Muss-Fällen mindestens 12 bestandene Fälle erforderlich. Die 95-%-Schwelle für die Freigabe entspricht 14 bestandenen Fällen. Die Backend-Buildkennung ist separat im Bewertungsraster ausgewiesen.

| Stand | Muss-Testfälle und Nachweis |
| --- | --- |
| 9 auf g04 bestanden | ZEIT-01/02, ABR-01/02/03, RECHT-01/02, FEHLER-01 und LAST-01. Die [Abgabeübersicht](M450-Abgabe.md#ergebnisnachweise) führt die zugehörigen Serverprotokolle. |
| 5 auf g04 teilweise belegt oder mit lokalem Nachweis | ZEIT-03: regulärer Stopp offen. ABSCHLUSS-01: der vollständige Ablauf inklusive fehlender Voraussetzung vor der definitiven Speicherung ist lokal belegt, auf g04 ausgewählte Varianten. ABR-04: HR-Stundenliste lokal belegt. RECHT-03: ergänzende HR-/Administrationsvarianten vorwiegend lokal. ZUGANG-01: Smartphone-Protokoll enthält noch keine vollständigen Vorher-/Nachher-Summen. |
| Hoch, ausserhalb der Muss-Bestehensquote | LAST-02: gemischter Kurzlauf auf g04 verfehlt das Antwortzeitsoll ([PERF-01](Fehlerberichte/PERF-01.md)). |

Der Projektauftrag verlangt zusätzlich drei vorgerechnete Fälle je Berechnungsart bei sieben Arten, pro Geschäftsrolle je einen Negativtest für Einsicht und Änderung sowie zwei ungültige Eingaben je Erfassungsmaske. Das ergibt mindestens 21 vorgerechnete Fälle und acht negative Rollenprüfungen für die vier Geschäftsrollen. Die Quote der Teilnachweise ersetzt diese separat zu prüfende Testtiefe.

## Funktionale Anforderungen

| ID | Anforderung | Testfall / Stand | Fehlende Aspekte oder nächste Arbeit |
| --- | --- | --- | --- |
| F01 | Arbeitszeit buchen | ZEIT-01; teilweise | Notizgrenze und mehrere weitere Voraussetzungen gesondert prüfen. |
| F02 | Zeiten minutengenau prüfen | ZEIT-01, ZEIT-02, FEHLER-01; teilweise | Datumsgrenzen, Eintritt, aktuelles Ende, negative Pause und weitere Grenzwerte als Fälle ausarbeiten. |
| F03 | Buchungskonflikte erkennen | ZEIT-02, LAST-01; teilweise | Konflikte mit laufender Uhr, bewilligter Abwesenheit und abgeschlossenem Monat ergänzen. |
| F04 | Stempeluhr bedienen | [Lokaler Nachweis](Testlaeufe/Testlauf-2026-12-18-04.md) · Doppelstart und Verwerfen ohne Buchung lokal bestanden. | Regulären Stopp nach einer vollen Minute im Browser prüfen. |
| F05 | Über Mitternacht buchen | [Lokaler Nachweis](Testlaeufe/Testlauf-2026-12-18-04.md) · Nachtstopp mit Pause abgewiesen. Vortag bis 24:00 und beendete Uhr lokal geprüft. | Folgetag und nachträgliche Pause prüfen. |
| F06 | Journal und Übersicht | ZEIT-01, teilweise. [Serverlauf](Testlaeufe/Testlauf-2026-12-10-01.md) belegt erneuten Abruf, Korrektur und Summen. | Weitere Journalfilter und Übersichtsvarianten prüfen. |
| F07 | Wochenplan datieren | ABR-01; teilweise | Plan anlegen/ändern, Wirksamkeits- und Summengrenzen, Eintritt und geschlossene Monate prüfen. |
| F08 | Zeitkonto berechnen | ABR-01 und ABR-02, teilweise mit automatisierten Tagesdifferenzen | Monatswerte mit Vortrag, aktuelles volles Tagessoll und Vorschau zukünftiger Tage gesondert prüfen. |
| F09 | Abwesenheit beantragen | ABR-02; teilweise | Grenzen, Überschneidungen, inklusive Enddatum und Rückzug ergänzen. |
| F10 | Über Anträge entscheiden | ABR-02, RECHT-03, teilweise. [ABR-02 auf g04](Testlaeufe/Testlauf-2026-12-10-03.md) belegt Bewilligung und Widerruf. | Ablehnung, Konflikte und Sperren gesondert prüfen. |
| F11 | Abwesenheitsarten verrechnen | [Lokaler Nachweis](Testlaeufe/Testlauf-2026-12-18-04.md) · ABR-02 hat alle fünf Abwesenheitsarten lokal vor und nach der Bewilligung verglichen. | Mehrtägige und kombinierte Varianten ergänzen. |
| F12 | Persönliche Monatsauswertung | ABR-01, ABR-02 und ZEIT-01, teilweise. [Teilzeitsaldo](Testlaeufe/Testlauf-2026-12-10-02.md) sowie [Abwesenheiten mit Vortrag](Testlaeufe/Testlauf-2026-12-10-03.md) im Browser nachgerechnet. | CSV und Druck nachweisen. |
| F13 | Zeitmonat abschliessen | [ABSCHLUSS-01 auf g04](Testlaeufe/Testlauf-2026-12-16-02.md) belegt Sperren bei offenem Antrag und falscher Abschlussreihenfolge. | Sperre bei laufender Uhr prüfen. |
| F14 | Abschluss wieder öffnen | [ABSCHLUSS-01 auf g04](Testlaeufe/Testlauf-2026-12-16-02.md) belegt Sperre bei definitivem Lohnblatt, Reihenfolge mehrerer Monate und Korrektur nach Wiederöffnung. | Weitere Varianten der Wiederöffnung prüfen. |
| F15 | Projektstunden auswerten | ZEIT-01, RECHT-02, teilweise. [Projektberichte, Summen und Rollen](Testlaeufe/Testlauf-2026-12-10-04.md) auf g04 geprüft. | Projekt ohne Buchungen prüfen. |
| F16 | Projekte und Leitung verwalten | [Lokaler Nachweis](Testlaeufe/Testlauf-2026-12-18-04.md) · RECHT-03 bestätigt die Projektanlage durch Administration und deren Abweisung für HR. | Leitungswechsel und Entfernung prüfen. |
| F17 | Änderungen nachvollziehen | [Lokaler Nachweis](Testlaeufe/Testlauf-2026-12-18-04.md) · ZEIT-01 prüft nach 50 Korrekturen Zeitpunkt, Akteur, Aktion, Reihenfolge und Schutz des Journals. | Darstellung im Browser prüfen. |
| F18 | Stundenliste erstellen | [ABR-04 lokal](Testlaeufe/Testlauf-2026-12-18-05.md) belegt Eintrittsgrenze, unbezahlte Minuten und nachgerechnete Summen. | Browseranzeige, Druck und CSV auf `g04` prüfen. |
| F19 | Grundlohn bestimmen | [ABR-03 auf g04](Testlaeufe/Testlauf-2026-12-16-02.md) belegt 450 Arbeitsminuten, 30 Minuten Gutschrift und CHF 240.00 Grundlohn. | Rundungsfälle und Monatslohn prüfen. |
| F20 | Auszahlungsbetrag berechnen | [ABR-03 auf g04](Testlaeufe/Testlauf-2026-12-16-02.md) belegt CHF 225.00 netto und die Abweisung überhöhter Abzüge. | Weitere Betragsgrenzen und Varianten prüfen. |
| F21 | Lohnblatt speichern und ausgeben | [ABR-03 und ABSCHLUSS-01 auf g04](Testlaeufe/Testlauf-2026-12-16-02.md) belegen Speicherung, Schutz, Wiederöffnung und Neuberechnung auf CHF 255.00 netto. | Ausgabe prüfen. |
| F22 | Konten anlegen | [Lokaler Nachweis](Testlaeufe/Testlauf-2026-12-18-04.md) · Administration legt ein Vollzeitkonto mit Eintritt und Wochenplan in den Integrationstests an. | Ungültige Konto- und Plangrenzen prüfen. |
| F23 | Anmeldung und Kontowechsel | ZEIT-01, RECHT-01; teilweise | Passwortwechsel, ungültiges altes Passwort und Sitzungsinvalidierung konkret prüfen. |

## Qualitätsanforderungen

| ID | Anforderung | Testfall / Stand | Fehlende Aspekte oder nächste Arbeit |
| --- | --- | --- | --- |
| Q01 | Sitzungen und Zugang schützen | Kein Fall; offen | Zwölfstundenablauf, Anmeldebegrenzung, Passwortspeicherung und Cookieattribute prüfen. |
| Q02 | Rechte serverseitig durchsetzen | [RECHT-01–03 auf g04](Testlaeufe/Testlauf-2026-12-16-02.md) belegen ausgewählte erlaubte und verweigerte Lese- und Schreibzugriffe mit getrennten Rollen. | Weitere Rollen- und Schnittstellenvarianten prüfen. |
| Q03 | Bedienung am Gerät unterstützen | [Schmale Ansicht](Testlaeufe/Testlauf-2026-12-18-02.md) mit 390 CSS-Pixeln geprüft. Zeiterfassung und Wiederabruf [auf dem Smartphone](Testlaeufe/Testlauf-2026-12-19-02.md) bestätigt. [FEHLER-01](Testlaeufe/Testlauf-2026-12-18-03.md) belegt die verständliche Meldung im Browser. | Weitere Status- und Meldungsfälle auf dem Mobilgerät prüfen. |
| Q04 | Lokal und offline betreiben | [Start des bestehenden Windows-Pakets](Testlaeufe/Testlauf-2026-12-18-05.md) ohne Administratorrechte. Startseite und JavaScript über Loopback abgerufen. | Vollständigen Ablauf bei getrennter Netzwerkverbindung und automatisches Öffnen des Standardbrowsers prüfen. |
| Q05 | Mehrere Geräte verbinden | Zeiterfassung auf `g04` [im Büro](Testlaeufe/Testlauf-2026-12-18-01.md), [im Homeoffice](Testlaeufe/Testlauf-2026-12-19-01.md) und [auf dem Smartphone über Mobilfunk](Testlaeufe/Testlauf-2026-12-19-02.md) geprüft. | Den gemeinsamen Datenstand gezielt über mehrere Geräte und weitere Zugangsvoraussetzungen prüfen. |
| Q06 | Gleichzeitige Änderungen konsistent speichern | [LAST-01 und LAST-02 auf g04](Testlaeufe/Testlauf-2026-12-16-02.md) belegen genau eine vollständige Buchung aus zwei konkurrierenden Anfragen sowie vollständige Buchungen beim Lasttest. Die Antwortzeitgrenze wurde verfehlt. | Weitere Transaktionsfehler prüfen und [PERF-01](Fehlerberichte/PERF-01.md) nach einer Korrektur erneut testen. |
| Q07 | Ausgangsstand und Sicherung bereitstellen | Aaron Hellmüller bestätigte im [lokalen HTTP-Wiederholungslauf](Testlaeufe/Testlauf-2026-12-19-03.md) dieselbe SHA-256-Prüfsumme für die frische Datenkopie wie für das Original. Die angelegten Lasttestkonten fehlten in der frischen Kopie. | Starterverhalten prüfen und Server-Wiederherstellung klären. |
| Q08 | Bestehende Daten und Entwicklungsbetrieb | Kein vollständiger Fall; offen | Migration alter Daten/Passwörter und konfigurierbarer Testbetrieb gezielt prüfen. |

## Abgleich mit dem Projektpflichtenheft M306

Das Projektpflichtenheft M306 V1.0 nutzt FANQ-, NFANQ- und PANQ-Kennungen mit Muss- und Soll-Prioritäten. Die folgende Zuordnung verweist auf vorhandene Nachweise und verbleibende Lücken. Die [Auswertungsgrundlage](Offene-Fragen-und-Entscheidungen.md) hält abweichende Sollwerte und ihre Anwendung für Tempus fest.

| M306-Anforderung | Bezug zu Tempus und Prüfungen | Fehlende oder abweichende Nachweise |
| --- | --- | --- |
| FANQ_01_01 · Zeiterfassung | F01, F06, Q05; ZEIT-01 und ZUGANG-01 belegen Projektzuordnung, Erfassen und Wiederabruf. | Die geforderte Bestätigung innerhalb von 1,5 Sekunden wurde nicht gemessen. |
| FANQ_01_02 · Abwesenheiten, Korrekturen und Grenzfälle | F02–F05, F07, F09–F14, F17; ZEIT-02/03, ABR-02, ABSCHLUSS-01 und das lokale Änderungsprotokoll. | Ferienkontingent, ursprüngliche Werte im Audit-Log, rückwirkende Buchung am Monatswechsel, Planwechsel im Monat, Folgetag beim Nachtstopp und Zeitumstellung. Die Meldung bei einem gesperrten Monat mit dem M306-Soll abgleichen. |
| FANQ_01_03 · Abrechnung | F07, F08, F12, F15; ABR-01/02 und ZEIT-01 belegen Teilzeitsaldo und nachgerechnete Summen. | Für Tempus gilt F07 mit 40 h Vollzeit und 20 h bei 50 %. Das ältere M306-Soll von 42 h bzw. 21 h bleibt als Abweichung dokumentiert. |
| FANQ_01_04 · Übersichten | F15, F18–F21; RECHT-02, ABR-03/04 und ABSCHLUSS-01 belegen Monatsprojektbericht, lokale HR-Stundenliste und Lohnblattvarianten. | Wochen- und Jahresfilter sowie vollständige Browserprüfung der HR-Stundenliste und der Absenzen. |
| NFANQ_01_01 · Rollenrechte | Q02, F10, F15, F18–F21; RECHT-01–03 und ABR-03 belegen ausgewählte erlaubte und verweigerte Zugriffe. | HR-Projektrechte gemäss beiden Pflichtenheften abgleichen. Für verweigerte Buchungsänderungen wurde HTTP 400 protokolliert. M306 nennt für die dort definierten Manipulationsversuche HTTP 403. |
| NFANQ_01_02 · Robustheit | F02, F03, Q06; FEHLER-01 und LAST-01 belegen Fehlermeldungen, unveränderte Daten und konkurrierende Neuanlagen. | Verbindungsabbruch beim Speichern, parallele Änderungen einer bestehenden Buchung und zwei Browser-Fehleingaben je weiterer Erfassungsmaske. |
| NFANQ_01_03 · Last | LAST-02 auf g04 gemäss Projektauftrag; zehn gleichzeitige Nutzer, jede Antwort unter zwei Sekunden als Testsoll, Grenzwert verfehlt. | Die M306-Variante mit 50 parallelen Nutzern und 95 % der Antworten unter zwei Sekunden bleibt ungeprüft. |
| NFANQ_01_04 · Bedienbarkeit | Q03, ZUGANG-01 und FEHLER-01 belegen ausgewählte Bedienabläufe. | M306 verlangt fünf Personen und maximal drei Minuten ohne Schulung. Das qualitative Feedback der drei Teammitglieder gemäss Projektauftrag ist ebenfalls offen. |
| PANQ_01_01–04 · Vorgehen und Ergebnisse | Risikomatrix, Testkonzept, Testläufe, PERF-01 und Abschlussbericht liefern die methodischen und fachlichen Belege. | Muss-/Soll-Zuordnung zur Nachweisreihenfolge, fristgerechte Übergabe der Lieferobjekte und Meldung von PERF-01 separat belegen. Retest und Regression nach einer bereitgestellten Korrektur protokollieren. |

## Bewertungsraster: Soll und Nachweise

Die [Nachweismatrix zum Bewertungsraster](Bewertungsraster-Nachweise.md) ordnet die Belege und Lücken allen 30 Teilaspekten der Schulabgabe zu.

## Priorisierte nächste Schritte

1. Die fünf teilweise belegten Muss-Fälle auf g04 vervollständigen und die technische Versionslücke separat nachführen.
2. [PERF-01](Fehlerberichte/PERF-01.md) nach einer Korrektur mit demselben Lastprofil erneut prüfen. Weitere risikorelevante Varianten gemäss den offenen Spalten ergänzen.
