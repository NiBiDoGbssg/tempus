# Statusbericht M450 – Softwaretest Tempus

**3. Dezember 2026** · Testvorbereitung und erste lokale Testläufe

Das Testkonzept und die manuellen Kernfälle sind vorbereitet. Die ersten automatisierten Berechnungsprüfungen sind lokal bestanden. Der Start der offiziellen Testläufe ist für die Woche ab dem 30. November vorgesehen. Zum Stichtag fehlt dem Projektteam der Zugang zum Testserver. Dadurch sind die Serverläufe blockiert. Die Vorbereitung kann lokal weitergehen.

## Erledigte Arbeiten

- Das Testkonzept beschreibt die Risiken, Prioritäten, Testziele, Methoden und Sollwerte und liegt zur Abstimmung vor. Die Anforderungsabdeckung weist offene und teilweise vorbereitete Prüfungen aus. [Testkonzept](Testkonzept.md) · [Anforderungsabdeckung](Anforderungsabdeckung.md)
- Für die manuellen Kernfälle sind Rollen, Ausgangsdaten, Prüfschritte und Sollwerte dokumentiert. Ausführungshinweise und Vorlagen für Testläufe und Fehlerberichte liegen vor. [Testfälle](Testfaelle.md) · [Testdaten](Testdaten.md) · [Ausführungshinweise](Ausfuehrung-und-Wiederherstellung.md) · [Vorlagen](Vorlagen/README.md)
- Die Berechnungsprüfungen ABR-01 bis ABR-03 sind im MSTest-Projekt ausführbar. Der gemeinsame lokale Testlauf `2026-12-03-02` prüfte den Release-Build von `Tempus.Core` auf Windows x64 mit .NET 10. Getestet wurde der Quellstand `261cdc5` auf Basis von Tempus 1.1.0. **Vier von vier Ausführungen bestanden.** [Testlaufprotokoll](Testlaeufe/Testlauf-2026-12-03-02.md)

| Fall | Lokales Ist-Ergebnis | Status |
| --- | --- | --- |
| ABR-01 / TD-05 – Arbeit am planfreien Tag | 120 Minuten Arbeit bei 0 Minuten Soll und 0 Minuten Gutschrift ergeben +120 Minuten Tagesdifferenz. | Bestanden |
| ABR-02 / TD-06 – Bewilligte Ferien | 480 Minuten Soll und 480 Minuten Gutschrift bei 0 Minuten Arbeit ergeben 0 Minuten Tagesdifferenz. | Bestanden |
| ABR-02 / TD-07 – Bewilligter Gleitzeitabbau | 480 Minuten Soll und 0 Minuten Gutschrift bei 0 Minuten Arbeit ergeben −480 Minuten Tagesdifferenz. | Bestanden |
| ABR-03 / TD-08 – Stundenlohn | 480 bezahlte Minuten ergeben CHF 240.00 Grundlohn, CHF 260.00 Brutto und nach CHF 35.00 Abzügen CHF 225.00 Auszahlung. | Bestanden |

Im geprüften lokalen Umfang wurden keine fachlichen Abweichungen festgestellt. Beim Wiederherstellen der Pakete konnte NuGet die Online-Sicherheitsdaten nicht abrufen (`NU1900`). Der Testlauf wurde mit Exitcode 0 abgeschlossen.

## Blocker und offene Nachweise

| Thema | Stand und Auswirkung |
| --- | --- |
| Testserver (OF-06 bis OF-08) | Zugang ausstehend. Vor dem ersten offiziellen Lauf sind Serverversion und Konfiguration, Testkonten und Rollen, Ausgangsdaten und Rücksetzung sowie die Zugangswege zu bestätigen. |
| Fachliche Kernabläufe | Der monatliche Teilzeitsaldo, die Monatsabrechnung mit Abwesenheiten und die Wirkung einer Buchungskorrektur auf Monatstotal und Projektsumme sind noch nachzuweisen. Die Prüfungen zu Rollenrechten, Datenerhalt nach Fehleingaben und Zeiterfassung im Büro, im Homeoffice und unterwegs sind ebenfalls noch auszuführen. |
| Gleichzeitige Nutzung (OF-01 bis OF-05) | Für LAST-02 fehlen vereinbarte Vorgaben zu Benutzerzahl, Aktionen, Messverfahren, Antwortzeit und Stabilität. Für LAST-01 steht der Nachweis zur Datenintegrität bei parallelen Buchungen aus. |

Die Nachweise für eine Einführungsempfehlung stehen damit noch aus. Die offenen Entscheidungen werden in der [Entscheidungsliste](Offene-Fragen-und-Entscheidungen.md) geführt.

## Nächste Schritte

1. Für ABR-02 einen festen Stichtag und vollständige Monats-Sollwerte für Ferien und Gleitzeitabbau vorbereiten. Bei ZEIT-01 ergänzen, dass nach dem ersten Speichern 240 Arbeitsminuten im Journal stehen und die Projektsumme um 240 Minuten steigt.
2. Testserverzugang und Voraussetzungen mit der verantwortlichen Stelle klären. Parallel mit der Auftraggeberschaft und der Entwicklung die Kriterien für Antwortzeit und Stabilität vereinbaren.
3. Nach der Freigabe zuerst die priorisierten Fälle zu Abrechnung, Rollenrechten und Datenintegrität durchführen. Je Lauf Version, Umgebung, Ist-Ergebnis, Status und Belege erfassen. Kritische Abweichungen frühzeitig melden und bereitgestellte Korrekturen erneut prüfen.
4. Vor der Abgabe Rücksetzung und Wiederholbarkeit belegen. Die Ergebnisse je Risiko zusammenführen und die Einführungsempfehlung anhand der Befunde, offenen Fehler, Testlücken und Restrisiken begründen.

**Nächste Termine gemäss Kickoff** Projektarbeit und Präsentation am 10. Dezember, M306-Präsentation am 17. Dezember und Projektabgabe am 20. Dezember 2026 um 23:59 Uhr. Die Abgabeform ist noch offen.
