# Prüfung des Projektstands am 26.11.2026

Diese Prüfung gleicht die vorbereiteten Unterlagen mit Aufgabenstellung, Bewertungsraster und Pflichtenheft ab. Sie ist keine Softwareabnahme und keine verbindliche Benotung. Vollständige Zuordnung aller 23 F- und 8 Q-Anforderungen mit Einzellücken: [Anforderungsabdeckung](Anforderungsabdeckung.md). Alle angeführten Testfälle sind vorbereitet, soweit nicht anders vermerkt, und noch nicht als Testserverläufe nachgewiesen.

## Bewertungsraster – alle 30 Teilaspekte

**Vorbereitet** bedeutet, dass eine Grundlage vorhanden ist; **offen** bedeutet, dass eine benötigte Konkretisierung, Durchführung, Vereinbarung oder ein Nachweis fehlt. Vorbereitung allein ist kein Bewertungspunkt.

| Kriterium | Teilaspekt | Stand und Nachweis / offene Arbeit |
| --- | --- | --- |
| Risiken | Risikobereiche erfasst | Vorbereitet: [Risikomatrix](Risiken-und-Prioritaeten.md), R01–R11. |
| Risiken | Folgen beschrieben | Vorbereitet: Folgen je Risiko in der Risikomatrix. |
| Risiken | Reihenfolge und Tiefe aus Folgen abgeleitet | Vorbereitet: Prioritäten und Testtiefe je Risiko; bei neuen Befunden aktualisieren. |
| Testziele | Jedes Risiko mit Ziel verknüpft | Vorbereitet: Tabelle R01–R11 im [Testkonzept](Testkonzept.md). |
| Testziele | Prüfbare Sollwerte | Teilweise: Beispiele und Ziele vorhanden; Leistungsgrenzen und einzelne konkrete Werte fehlen. |
| Testziele | Offene Fragen und Annahmen | Vorbereitet: [Entscheidungsvorlage](Offene-Fragen-und-Entscheidungen.md); Antworten fehlen. |
| Testmethoden | Geeignete Methode je Ziel | Vorbereitet: Ziel-/Methodentabelle; einzelne technische Details müssen konkretisiert werden. |
| Testmethoden | Werkzeuge und manuell/automatisiert begründet | Teilweise: Auswahlarten begründet, konkrete Werkzeuge, Versionen und Ausführung automatisierter Tests noch nicht festgelegt. |
| Testmethoden | Normal-, Grenz- und Fehlerdaten | Vorbereitet: [Testdaten](Testdaten.md); weitere Daten je offener Anforderung fehlen. |
| Zeiterfassung | Erfassen und Ändern | ZEIT-01 vorbereitet; Ausführung und Beleg ausstehend. |
| Zeiterfassung | Büro, Homeoffice, unterwegs | ZUGANG-01 vorbereitet; konkrete Geräte/Netze und tatsächliche Läufe offen. |
| Zeiterfassung | Speicherung nachweisen | ZEIT-01 mit erneutem Abruf vorbereitet; Nachweis ausstehend. |
| Abrechnung | Projekt- und Monatstotal nach Korrektur | ZEIT-01 vorbereitet; Ausführung und Vergleich ausstehend. |
| Abrechnung | Gleitzeitsaldo bei Teilzeit | ABR-01 vorbereitet; Soll zum tatsächlichen Stichtag vor Lauf nachrechnen und Ergebnis belegen. |
| Abrechnung | Monatsabrechnung mit Abwesenheit und nachgerechneten Werten | Tageswerte in ABR-02 vorbereitet; vollständiger konkreter Monatssollwert und Laufnachweis fehlen. |
| Rollenrechte | Testkonten und Sollrechte | [Rollenübersicht](Rollen-und-Testkonten.md) vorbereitet; Serverkonten und Zuordnungen bestätigen. |
| Rollenrechte | Erlaubte eigene, projektbezogene und übergreifende Zugriffe | RECHT-01–03 vorbereitet; konkrete Ausgangslage und Nachweise ergänzen. |
| Rollenrechte | Unzulässiges Lesen und Ändern getrennt nach Rollen | RECHT-01–03 teilweise vorbereitet; konkrete API-Aufrufe und Nachweise ergänzen. |
| Fehleingaben | Ungültige Eingabe | FEHLER-01 vorbereitet; Lauf ausstehend. |
| Fehleingaben | Verständliche Fehlermeldung | FEHLER-01 sieht Beurteilung vor; Beleg ausstehend. |
| Fehleingaben | Gespeicherte Daten vor/nachher vergleichen | FEHLER-01 vorbereitet; Vergleich ausstehend. |
| Gleichzeitige Nutzung | Parallele Zugriffe und definierte Aktionen | LAST-01 konkret vorbereitet; LAST-02 benötigt vereinbartes Lastprofil und ausführbare Umsetzung. |
| Gleichzeitige Nutzung | Antwortzeiten mit Soll vergleichen | Offen: verbindliche Grenzwerte und Messverfahren vereinbaren, messen und vergleichen. |
| Gleichzeitige Nutzung | Fehler, Abbrüche und Datenverlust prüfen | Vorgehen in LAST-02 vorgesehen; Vereinbarung und Nachweis ausstehend. |
| Wiederholbarkeit | Konkrete Schritte und Sollwerte | Kernfälle vorhanden; ABR-03 noch nicht ausführbar, einige Ausgangslagen und weitere Anforderungen fehlen. |
| Wiederholbarkeit | Rollen, Daten und Ausgangszustand wiederherstellbar | Lokale Kopieranleitung und Datenplanung vorhanden; vollständiger Reset nach Änderungen und Serververfahren noch nicht nachgewiesen. |
| Wiederholbarkeit | Andere Person kann wiederholen | Anleitung vorhanden; unabhängige Wiederholung noch nicht nachgewiesen. |
| Ergebnisnachweise | Lauf, Version, Status und Ist je Fall | Vorlagen vorhanden; tatsächliche Testserver-Protokolle fehlen. |
| Ergebnisnachweise | Abweichungen reproduzierbar oder Bestehen belegt | Fehlervorlage vorhanden; echte Belege und Retests fehlen. |
| Ergebnisnachweise | Einführungsempfehlung mit Befunden, Lücken und Risiken | Im Konzept vorgesehen; erst nach tatsächlichen Läufen erstellen. |

## Was am 26.11. noch zu tun ist

Laut Aufgabenstellung ist heute das Testkonzept zu erarbeiten und sind Testfälle und Testdaten vorzubereiten; eine formale Detailabgabe nur für heute ist dort nicht zusätzlich genannt. Es gibt eine belastbare Grundlage, aber die Vorbereitung ist noch nicht vollständig:

1. Fehlende bzw. nur teilweise abgedeckte Anforderungen aus der Abdeckungsmatrix priorisiert in konkrete wiederholbare Testfälle überführen. Zuerst Abrechnung, Rechte, Datenintegrität, Monatsabschluss sowie vollständigen Monatssollwert bei Abwesenheit; anschliessend weitere F-/Q-Lücken.
2. ABR-03 mit einer tatsächlich ausführbaren Berechnungsprüfung oder fachlich gültigen UI-Ausgangslage vervollständigen. Direkte API-Prüfungen und Parallelitätsschritte mit konkretem Werkzeug/Ausführung versehen.
3. Testdaten und Ausgangszustände für die ergänzten Fälle einschliesslich unabhängig nachgerechneter Sollwerte fertigstellen. Lokalen Reset nach Datenänderung durch Wiederholung überprüfen, soweit möglich.
4. Fragen zu Last, Antwortzeiten, Server, Konten, Reset und Freigabe zur Klärung vorlegen; Antworten stehen noch aus. Bis zur Entscheidung keine Beispielwerte als vereinbart ausgeben.
5. Rollen im Team und konkrete Verantwortlichkeiten für Testfallerstellung, Durchführung, Fehlermeldung und Statusbericht festlegen, sofern nicht anderweitig bereits vereinbart.

Die eigentliche Durchführung auf dem bereitgestellten Testserver beginnt laut Auftrag nach dessen Freigabe in der Woche ab 30.11.; Ergebnisse, Retests und Einführungsempfehlung folgen danach. Projektabgabe: 20.12.2026, 23:59 gemäss Kickoff; Abgabeform ist noch zu klären.

## Technische Dokumentenprüfung

Am 26.11. wurden die Markdown-Dateien in `Testdokumentation` automatisiert auf das scharfe s sowie relative Markdown-Verweise geprüft. Die Prüfergebnisse beziehen sich auf diese Dokumentation, nicht auf sämtliche mitgelieferten Dateien und PDFs. Die Anforderungsmatrix enthält 23 F- und 8 Q-Kennungen. Die Anleitung für neue Datenordner wurde bei dieser Prüfung um einen Existenzcheck und Kopierschutz ergänzt; die vollständige Wiederherstellung nach einer Änderung ist weiterhin nicht nachgewiesen.
