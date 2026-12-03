# Anforderungsabdeckung – Tempus

Stand: 03.12.2026. Bewertet wird, ob die vorhandenen [Testfälle](Testfaelle.md) konkrete Prüfschritte und Sollwerte für die jeweilige Anforderung enthalten. **Teilweise** bedeutet, dass nur einzelne Aspekte enthalten sind. **Offen** bedeutet, dass ein geeigneter konkreter Testfall fehlt. Ein Verweis auf eine Risiko-, Daten- oder Rollenidee allein gilt nicht als fertiger Testfall. Die Ergebnisse stehen in den Testlaufprotokollen.

## Funktionale Anforderungen

| ID | Anforderung | Testfall / Stand | Fehlende Aspekte oder nächste Arbeit |
| --- | --- | --- | --- |
| F01 | Arbeitszeit buchen | ZEIT-01; teilweise | Notizgrenze und mehrere weitere Voraussetzungen gesondert prüfen. |
| F02 | Zeiten minutengenau prüfen | ZEIT-01, ZEIT-02, FEHLER-01; teilweise | Datumsgrenzen, Eintritt, aktuelles Ende, negative Pause und weitere Grenzwerte als Fälle ausarbeiten. |
| F03 | Buchungskonflikte erkennen | ZEIT-02, LAST-01; teilweise | Konflikte mit laufender Uhr, bewilligter Abwesenheit und abgeschlossenem Monat ergänzen. |
| F04 | Stempeluhr bedienen | ZEIT-03; teilweise | Stopp vor voller Minute und weitere Randbedingungen konkret ergänzen. |
| F05 | Über Mitternacht buchen | Kein Fall; offen | Automatische Tagesaufteilung und Pausenregel sowie manuelle Tagesbuchungen vorbereiten. |
| F06 | Journal und Übersicht | ZEIT-01, teilweise mit lokaler Prüfung der 240 Minuten im Journal und in der Projektsumme | Journalfilter und Übersicht im Browser prüfen. |
| F07 | Wochenplan datieren | ABR-01; teilweise | Plan anlegen/ändern, Wirksamkeits- und Summengrenzen, Eintritt und geschlossene Monate prüfen. |
| F08 | Zeitkonto berechnen | ABR-01 und ABR-02, teilweise mit automatisierten Tagesdifferenzen | Monatswerte mit Vortrag, aktuelles volles Tagessoll und Vorschau zukünftiger Tage gesondert prüfen. |
| F09 | Abwesenheit beantragen | ABR-02; teilweise | Grenzen, Überschneidungen, inklusive Enddatum und Rückzug ergänzen. |
| F10 | Über Anträge entscheiden | ABR-02, RECHT-03; teilweise | Ablehnung, Widerruf, Konflikte und Sperren gesondert prüfen. |
| F11 | Abwesenheitsarten verrechnen | ABR-02, teilweise mit automatisierter Tagesbilanz für bewilligte Ferien und Gleitzeitabbau | Krankheit, unbezahlter Urlaub und Sabbatical mit nachgerechneten Werten ergänzen. |
| F12 | Persönliche Monatsauswertung | ABR-01, ABR-02 und ZEIT-01, teilweise mit lokalen Prüfungen der Monatswerte zu Abwesenheiten und Buchungsänderungen | Monatlichen Teilzeitsaldo, von null abweichenden Vortrag, Anzeige im Browser, CSV und Druck nachweisen. |
| F13 | Zeitmonat abschliessen | RECHT-03; teilweise | Positiven Abschluss und Blockierungen durch Zeit, Reihenfolge, Antrag und Uhr konkret ausarbeiten. |
| F14 | Abschluss wieder öffnen | Kein Fall; offen | Jüngster Abschluss, definitives Lohnblatt und anschliessende Korrektur prüfen. |
| F15 | Projektstunden auswerten | ZEIT-01, RECHT-02; teilweise | Projekt ohne Buchungen, Summen und Rollenabgrenzung vollständig nachweisen. |
| F16 | Projekte und Leitung verwalten | RECHT-03; teilweise | Eindeutige Namen, Zuweisung, Wechsel, Entfernung und sofortige Wirkung auf Monate ergänzen. |
| F17 | Änderungen nachvollziehen | Kein Fall; offen | Protokollfelder, letzte 50 Vorgänge und Journalrechte prüfen. |
| F18 | Stundenliste erstellen | RECHT-03; teilweise | Spalten, Eintrittsgrenze, unbezahlte Minuten, Druck und CSV mit Sollwerten prüfen. |
| F19 | Grundlohn bestimmen | ABR-03; teilweise, automatisierter Stundenlohnfall | Rundungsfall, Monatslohn, Korrekturen und Ermittlung der bezahlten Minuten im UI-/HR-Ablauf ergänzen. |
| F20 | Auszahlungsbetrag berechnen | ABR-03; teilweise, automatisierter Normalfall mit Zulage und Abzügen | Ungültige Beträge und Grenzwerte für Brutto und Auszahlung ergänzen. |
| F21 | Lohnblatt speichern und ausgeben | RECHT-03; teilweise | Entwurf, Neuberechnung, definitiver Stand, Schutz, Wiederöffnung und Ausgabe prüfen. |
| F22 | Konten anlegen | RECHT-03; teilweise | Konkrete gültige und ungültige Konten, Login-, Saldo-, Passwort- und Plangrenzen prüfen. |
| F23 | Anmeldung und Kontowechsel | ZEIT-01, RECHT-01; teilweise | Passwortwechsel, ungültiges altes Passwort und Sitzungsinvalidierung konkret prüfen. |

## Qualitätsanforderungen

| ID | Anforderung | Testfall / Stand | Fehlende Aspekte oder nächste Arbeit |
| --- | --- | --- | --- |
| Q01 | Sitzungen und Zugang schützen | Kein Fall; offen | Zwölfstundenablauf, Anmeldebegrenzung, Passwortspeicherung und Cookieattribute prüfen. |
| Q02 | Rechte serverseitig durchsetzen | RECHT-01–03; teilweise | Anmeldung, gezielte API-Schreibtests, Herkunft/Kopfzeile, Cache, Host und Einbettung konkretisieren. |
| Q03 | Bedienung am Gerät unterstützen | FEHLER-01, ZUGANG-01; teilweise | Konkrete Bildschirmgrössen und weitere Status-/Meldungsfälle festlegen. |
| Q04 | Lokal und offline betreiben | Kein vollständiger Fall; offen | Windows-Paket, Offline-Betrieb, Loopback, Port und Benutzerrechte wiederholbar prüfen. Ein lokaler Kurztest ist kein vollständiger Nachweis. |
| Q05 | Mehrere Geräte verbinden | ZUGANG-01; teilweise | HTTPS-Zertifikat, Bindung, gemeinsamer Datenstand und Sperre von Demopasswörtern gezielt prüfen. |
| Q06 | Gleichzeitige Änderungen konsistent speichern | LAST-01; teilweise | Transaktionsfehler/Teilbuchungen gezielt und wiederholbar prüfen; echte Gleichzeitigkeit nachweisen. |
| Q07 | Ausgangsstand und Sicherung bereitstellen | Anleitung und Kurztest vorhanden; kein vollständiger Fall | Sicherung und Wiederherstellung nach Änderung sowie Starterverhalten als Testfall durchführen und belegen. |
| Q08 | Bestehende Daten und Entwicklungsbetrieb | Kein vollständiger Fall; offen | Migration alter Daten/Passwörter und konfigurierbarer Testbetrieb gezielt prüfen. |

## Bewertungsraster: Soll und Nachweise

Die folgende Übersicht schätzt die **Vorbereitung**, vergibt keine Punkte und ersetzt keine Ausführung. Jeder der zehn Bereiche hat drei Unterpunkte; ein tatsächlicher Punktestand hängt von den geforderten Nachweisen und der Bewertung ab.

| Bereich | Vorhandene Grundlage | Offener Nachweis / Lücke |
| --- | --- | --- |
| Risiken und Prioritäten | [Risiken und Prioritäten](Risiken-und-Prioritaeten.md): Bereiche, Folgen, Reihenfolge und Tiefe | Prüfen, ob Änderungen oder neue Erkenntnisse bei der Ausführung berücksichtigt werden. |
| Testziele | [Testkonzept](Testkonzept.md), [offene Fragen](Offene-Fragen-und-Entscheidungen.md) | Last-Sollwerte und weitere Annahmen mit Auftraggeberschaft klären; offene Entscheidungen dokumentieren. |
| Testmethoden | Testkonzept und [Testdaten](Testdaten.md) | Konkrete Werkzeugwahl und Umsetzung der geplanten Automatisierung ergänzen; Daten je Fall auf Serverstand abstimmen. |
| Zeiterfassung | ZEIT-01, ZUGANG-01 | Fälle auf Testserver bzw. tatsächlich verfügbaren Nutzungssituationen ausführen und Speichern belegen. |
| Abrechnung | ZEIT-01 und ABR-02 prüfen Monatstotal und Projektsumme nach Buchungsänderungen sowie feste November-Sollwerte für Abwesenheiten lokal. ABR-01 prüft die Tagesdifferenz bei Teilzeit. | Monatlichen Teilzeitsaldo prüfen und die vorbereiteten Fälle auf dem Testserver ausführen. |
| Rollenrechte | [Rollenübersicht](Rollen-und-Testkonten.md), RECHT-01–03 | Getrennte Rollen und erlaubte/verbotene Lese- und Schreibzugriffe tatsächlich ausführen und belegen. |
| Fehleingaben | FEHLER-01 | Ungültige Eingabe, Verständlichkeit und Datenvergleich im Lauf belegen. |
| Gleichzeitige Nutzung | LAST-01, LAST-02; [Entscheidungsvorlage](Offene-Fragen-und-Entscheidungen.md) | Benutzerzahl/Aktionen, Antwortzeit- und Stabilitätskriterien vereinbaren; Last erzeugen, messen und Zustand prüfen. |
| Wiederholbarkeit | Testdaten, Testfälle, [Ausführungsanleitung](Ausfuehrung-und-Wiederherstellung.md) | Alle Ausgangszustände und blockierten Fälle vervollständigen; Wiederherstellung nach Änderung und Wiederholung durch eine andere Person nachweisen. |
| Ergebnisnachweise | [Vorlagen](Vorlagen/README.md) | Tatsächliche Läufe, Istwerte, Belege, Fehler/Retests sowie Empfehlung mit Lücken und Restrisiken erstellen. |

## Priorisierte nächste Schritte

1. Für die offenen P0-Anforderungen den UI-/HR-Integrationsfall zum Lohnblatt, die Rollen- und API-Rechte sowie die Monatsabrechnung mit vollständigen, unabhängig berechneten Sollwerten konkretisieren.
2. Abschluss/Wiederöffnung, Abwesenheitsarten, Wochenplangrenzen und Datenintegrität um konkrete Fälle ergänzen; anschliessend weitere oben offene F- und Q-Anforderungen ausarbeiten.
3. Lastkriterien und Testserverzugang gemäss offenen Fragen abstimmen. Fehlende Voraussetzungen als blockiert ausweisen.
4. Alle Fälle nach Serverfreigabe durchführen und dokumentieren; danach Matrix um Lauf-ID, Ergebnis, Fehler und verbleibende Lücken erweitern. Bis dahin bleibt die Abdeckung eine Planungsprüfung und keine Abnahme.
