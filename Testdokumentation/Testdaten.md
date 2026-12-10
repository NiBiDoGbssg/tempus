# Testdaten – Tempus

Stand: 26.11.2026 · Status: vorbereitetes Datenkonzept; Konten und Buchungen unten sind für spätere Testläufe anzulegen und noch nicht als ausgeführt oder auf dem Testserver vorhanden nachgewiesen. Grundlage: Pflichtenheft Tempus 1.1.0, insbesondere F01–F23 und Q01–Q08. Verknüpfung: [Testkonzept](Testkonzept.md), [Rollen und Testkonten](Rollen-und-Testkonten.md).

## 1. Ausgangsdaten und Isolation

Die Datei `Demodaten/tempus.sqlite3` wurde am 26.11.2026 lesend geprüft: 50 Personen, 3 Projekte, 1'896 Buchungen, 0 Abwesenheiten und 0 Monatsabschlüsse. SHA-256: `02102128CBAA8FF66C06A6CCB0C6441907B4FBCB725721C9085C9F34C70415E0`. Die Prüfung betrifft diese lokale Datei, nicht den späteren Testserver.

| Element | Verifizierter Ausgangswert |
| --- | --- |
| `nora` | Mitarbeit, Eintritt 01.10.2026, Anfangssaldo +90 Minuten, 480 Minuten Montag–Freitag |
| `luca` | Mitarbeit, Eintritt 01.10.2026, Anfangssaldo 0, 480 Minuten Montag, Dienstag und Donnerstag; übrige Tage 0 |
| `samira` / `mara` | Projektleitung; Samira: Kundenportal; Mara: Betrieb & Support und Interne Weiterbildung |
| `jonas` / `hr` / `admin` | Entwicklungsleitung / Personalbüro / Administration |
| Projekte | Kundenportal (ID 1), Betrieb & Support (ID 2), Interne Weiterbildung (ID 3) |

IDs und Zuordnungen gelten für die lokale Ausgangsdatei und sind auf anderen Systemen vor Verwendung zu prüfen. Der laufende Monat und Saldo hängen vom Rechnerdatum ab. Nora und Luca haben bereits Buchungen: Ihre gesamten Monatswerte nicht mit den isolierten Beispielen unten gleichsetzen.

Für jeden unabhängigen Fall eine frische Kopie gemäss [Testumgebung und Softwarestand](Testumgebung-und-Softwarestand.md) verwenden. Die Ausgangsdatei nicht verändern. Bei gemeinsamem Testserver zunächst Konten, Datenstand, Rechte und Isolation bzw. Rücksetzung mit der verantwortlichen Stelle klären; keine fremden oder gemeinsamen Daten eigenmächtig zurücksetzen. Keine echten Personendaten oder Passwörter in Belegen erfassen.

## 2. Definierter Ausgangszustand für Rechenfälle

Auf einer frischen lokalen Arbeitskopie als `admin` über die Anwendung folgende fiktive Konten anlegen. Die Namen/Logins sind für den Test vorgesehen und vor Anlage auf Eindeutigkeit zu prüfen; bei abweichenden Namen die Zuordnung im Protokoll festhalten. Je Konto ein gültiges, nur für die Testumgebung bestimmtes Passwort verwenden. Nicht direkt in SQLite schreiben.

| Daten-ID | Name / Login | Rolle | Eintritt | Anfangssaldo | Wochenplan Mo–So in Minuten |
| --- | --- | --- | --- | --- | --- |
| TD-P100 | Test Vollzeit / `test.vollzeit` | Mitarbeit | 23.11.2026 | 0 | 480, 480, 480, 480, 480, 0, 0 |
| TD-P60 | Test Teilzeit / `test.teilzeit` | Mitarbeit | 23.11.2026 | 0 | 480, 480, 0, 480, 0, 0, 0 |
| TD-P2 | Test Zweitperson / `test.zweit` | Mitarbeit | 23.11.2026 | 0 | 480, 480, 480, 480, 480, 0, 0 |

Pro Konto vor dem Fall prüfen: keine Buchungen, keine Abwesenheiten, keine laufende Uhr und kein Abschluss. Die Fälle sind voneinander unabhängig: Nach einem schreibenden Fall neue Kopie und Konten erneut anlegen oder nach abgestimmtem Verfahren den identischen Ausgangszustand wiederherstellen. Zeitangaben sind lokal; Fälle mit Buchungsende am 26.11. erst ausführen, wenn das Ende nicht mehr in der Zukunft liegt. Für die folgenden vergangenen Tage gilt: 23.11. Montag, 24.11. Dienstag, 25.11. Mittwoch. Bei Ausführung vor dem jeweiligen Datum ist der Fall blockiert.

Die Monatswerte in TD-04 und TD-05 gelten nur bei **Stichtag 25.11.2026**. Wird später getestet, zusätzlich die Sollzeit der inzwischen erreichten Tage gemäss Wochenplan berücksichtigen und den neuen Sollwert vor dem Lauf unabhängig berechnen. Die Systemuhr nicht ohne Abstimmung verstellen. Tageswerte und die übrigen angegebenen Differenzen bleiben auch bei späterer Ausführung prüfbar, sofern der Monat offen ist.

## 3. Normal-, Grenz- und Fehlerdaten

| ID / Klasse | Konto, Eingabe und Voraussetzung | Unabhängiger Sollwert / Erwartung |
| --- | --- | --- |
| TD-01 Normal | TD-P100, 23.11., Kundenportal, 08:00–12:30, Pause 30 Minuten. | 270 − 30 = **240 Arbeitsminuten**. Buchung nach erneutem Abruf vorhanden; bei isolierter Person sind deren Projektstunden für diese Buchung 240 Minuten. |
| TD-02 Korrektur | TD-01 zuerst anlegen; dieselbe Buchung auf Ende 13:30 ändern, übrige Werte unverändert. | 330 − 30 = **300 Minuten**, also +60 gegenüber TD-01. Das persönliche Monatstotal und die Kundenportal-Projektsumme erhöhen sich gegenüber dem zuvor festgehaltenen Wert jeweils um 60 Minuten. Andere Beteiligte können die Projektgesamtsumme beeinflussen. |
| TD-03 Grenze | TD-P100, 23.11., zwei Buchungen 08:00–12:00 und 12:00–13:00, je Pause 0. Separat mit freiem Datum Ende 24:00 prüfen. | Direkt angrenzende Intervalle zulässig; Netto 240 + 60 = **300 Minuten**. 24:00 ist als Ende zulässig, sofern Datum und übrige Voraussetzungen stimmen. |
| TD-04 Teilzeit | TD-P60, Montag 23.11., 08:00–16:30, Pause 30; keine weiteren Buchungen/Absenzen bis 25.11. | Montag Arbeit 480, Soll 480, Differenz 0; Dienstag Soll 480 ohne Arbeit = −480; Mittwoch Soll 0 = 0. Bei Stichtag 25.11., Vortrag 0: **Monatssaldo −480 Minuten**. |
| TD-05 Planfreier Tag | TD-P60, Mittwoch 25.11., 08:00–10:00, Pause 0; sonst keine Buchungen/Absenzen bis 25.11. | Mittwoch Soll 0, Arbeit 120, Differenz +120. Bei Stichtag 25.11.: Montag und Dienstag je −480, Mittwoch +120; **Saldo −840 Minuten**, Vortrag 0. |
| TD-06 Ferien | TD-P100, Ferien am 23.11. beantragen und durch `hr` bewilligen. November ist offen, ohne Buchungen, laufende Uhr oder andere Abwesenheiten. | Am 23.11. je 480 Minuten Soll und Gutschrift, Arbeit 0, Tagesdifferenz 0. November hat 0 Vortrag, 0 Arbeit, 2’880 Soll, 480 Gutschrift und **−2’400 Minuten Monatsdifferenz und Endsaldo**. |
| TD-07 Gleitzeitabbau | Frischer Ausgangszustand wie TD-06. Gleitzeitabbau am 23.11. beantragen und durch `hr` bewilligen. | Am 23.11. 480 Minuten Soll, keine Arbeit oder Gutschrift, Tagesdifferenz −480. November hat 0 Vortrag, 0 Arbeit, 2’880 Soll, 0 Gutschrift und **−2’880 Minuten Monatsdifferenz und Endsaldo**. |
| TD-08 Lohn | `test.lohn` auf frischer Kopie, Eintritt 23.11., 30 Sollminuten am Dienstag. 450 Arbeitsminuten am 23.11., bewilligte ganztägige Ferien am 24.11. ergeben 30 Gutschriftminuten. Ansatz CHF 30.00, Zulage CHF 20.00, Abzüge CHF 35.00, Korrektur CHF 0.00. [Ablauf](Testfaelle.md#abr-03--lohnberechnung) | 480 / 60 × 30 = **CHF 240.00 Grundlohn**, Brutto CHF 260.00, **Auszahlung CHF 225.00**. Abzüge von CHF 260.01 werden abgewiesen. Der bestehende Entwurf bleibt unverändert. |
| TD-09 Fehler Pause | TD-01 zuerst speichern; neue Buchung auf freiem Intervall 14:00–15:00 mit Pause 60. | Abweisung, verständlicher Hinweis auf Pause; zuvor gespeicherte TD-01-Buchung bleibt unverändert bei 240 Minuten. |
| TD-10 Fehler Überschneidung | TD-01 zuerst speichern; weitere Buchung 23.11. 12:00–13:00, Pause 0. | Abweisung wegen Überschneidung; Bestand und ursprüngliche Buchung bleiben unverändert. |
| TD-11 Datumsgrenze | TD-P100: 22.11.2026 vor Eintritt; separat ein Datum nach dem tatsächlichen heutigen Tag. | Beide Buchungen werden abgewiesen; es entsteht keine Buchung. |
| TD-12 Fremdzugriff | TD-P100 und TD-P2; TD-P100 speichert TD-01. TD-P2 versucht deren Journal und Buchung zu lesen/ändern/löschen. | Kein fremder Journalinhalt, keine fremde Änderung oder Löschung; TD-01 bleibt erhalten. IDs und Status dokumentieren, keine Passwörter oder Cookies. |
| TD-13 Parallelität | TD-P100, zwei gleichzeitige Anfragen für 23.11. 14:00–15:00 und 14:30–15:30, Pause 0; anfänglich keine Buchung in diesem Zeitraum. | Nach beiden Antworten und erneutem Lesen höchstens eine gültige Buchung; keine überlappenden oder teilweisen Einträge. Antworten und Endzustand protokollieren. |
| TD-14 Plan-Grenze | TD-P2 durch `admin`: sieben Tageswerte mit Summe 2'400 Minuten; separat Summe 2'401 und ein Tageswert 1'441 Minuten. | 2'400 ist bei gültigem Datum zulässig; 2'401 und Tageswert 1'441 werden abgewiesen. Nach Fehlern den zuvor gespeicherten Plan vergleichen. |

Für TD-06 und TD-07 gilt der vollständige November 2026 bis 30.11. Seit Eintritt am 23.11. sind der 23.–27.11. und der 30.11. Solltage. Sechs Tage à 480 Minuten ergeben 2’880 Minuten Soll. Vor dem Antrag und solange er offen ist, gelten für beide Läufe 0 Vortrag, 0 Arbeit und 0 Gutschrift. Daraus ergeben sich −2’880 Minuten Endsaldo.

## 4. Ergänzende Daten für Rollen, Abschluss und Last

- **Rollen:** `nora`, `luca`, `samira`, `mara`, `jonas`, `hr` und `admin` gemäss [Rollenübersicht](Rollen-und-Testkonten.md) getrennt anmelden. Für Projektberichte die vorhandenen Projektzuweisungen vor jedem Lauf prüfen; für verbotene Zugriffe die fremde Person und den Datensatz eindeutig bestimmen.
- **Abschluss:** Auf einer frischen Kopie einen vollständig vergangenen Beschäftigungsmonat wählen. Für TD-P100/TD-P60/TD-P2 ist November 2026 der Eintrittsmonat und kann erst ab 01.12.2026 vollständig vergangen sein. Separat offene Anträge, laufende Uhr und definitives Lohnblatt als blockierende Zustände vorbereiten; je Fall Ausgangsstatus und Reihenfolge dokumentieren.
- **Last:** Mehrere getrennte Testkonten und definierte Aktionen vorbereiten; Anzahl, Dauer und Grenzwerte mit der Auftraggeberschaft vereinbaren. TD-13 ist ein Integritätsfall und ersetzt keinen Lasttest mit vereinbarten Antwortzeitkriterien.
- **Weitere Abdeckung:** Für Krankheit, unbezahlten Urlaub, Sabbatical, Ein-/Austritt, Lohn-Grenzen, Passwortregeln, CSV, Druck, Geräte und Migration werden bei der Testfallerstellung ergänzende konkrete Fälle und Sollwerte festgelegt. Diese Liste allein ist noch keine vollständige Testfallabdeckung.

## 5. Nachweis und offene Punkte

Für jeden tatsächlichen Lauf Daten-ID, Konto/Rolle, Datum und Uhrzeit, Version, Datenbank-Ausgangsstand, Umgebung, tatsächlich angelegte Werte, Soll, Ist, Status und Beleg festhalten. Vorher-/Nachher-Summen auf dem konkreten Datenstand erfassen; Fehlerfälle getrennt wiederholen. Testserver-Version, Konten, Rücksetzung und Lastgrenzen sind noch offen. Diese Datenplanung belegt keine erfolgreiche Testdurchführung.
