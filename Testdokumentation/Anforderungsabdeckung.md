# Anforderungsabdeckung – Tempus

Stand 10.12.2026. Die Übersicht bewertet, ob die vorhandenen [Testfälle](Testfaelle.md) konkrete Prüfschritte und Sollwerte für die jeweilige Anforderung enthalten. **Teilweise** bedeutet, dass einzelne Aspekte abgedeckt sind. **Offen** bedeutet, dass ein geeigneter konkreter Testfall fehlt. Die ausgeführten Prüfungen sind mit ihren Protokollen verknüpft.

## Funktionale Anforderungen

| ID | Anforderung | Testfall / Stand | Fehlende Aspekte oder nächste Arbeit |
| --- | --- | --- | --- |
| F01 | Arbeitszeit buchen | ZEIT-01; teilweise | Notizgrenze und mehrere weitere Voraussetzungen gesondert prüfen. |
| F02 | Zeiten minutengenau prüfen | ZEIT-01, ZEIT-02, FEHLER-01; teilweise | Datumsgrenzen, Eintritt, aktuelles Ende, negative Pause und weitere Grenzwerte als Fälle ausarbeiten. |
| F03 | Buchungskonflikte erkennen | ZEIT-02, LAST-01; teilweise | Konflikte mit laufender Uhr, bewilligter Abwesenheit und abgeschlossenem Monat ergänzen. |
| F04 | Stempeluhr bedienen | ZEIT-03; teilweise | Stopp vor voller Minute und weitere Randbedingungen konkret ergänzen. |
| F05 | Über Mitternacht buchen | Kein Fall; offen | Automatische Tagesaufteilung und Pausenregel sowie manuelle Tagesbuchungen vorbereiten. |
| F06 | Journal und Übersicht | ZEIT-01, teilweise. [Serverlauf](Testlaeufe/Testlauf-2026-12-10-01.md) belegt erneuten Abruf, Korrektur und Summen. | Weitere Journalfilter und Übersichtsvarianten prüfen. |
| F07 | Wochenplan datieren | ABR-01; teilweise | Plan anlegen/ändern, Wirksamkeits- und Summengrenzen, Eintritt und geschlossene Monate prüfen. |
| F08 | Zeitkonto berechnen | ABR-01 und ABR-02, teilweise mit automatisierten Tagesdifferenzen | Monatswerte mit Vortrag, aktuelles volles Tagessoll und Vorschau zukünftiger Tage gesondert prüfen. |
| F09 | Abwesenheit beantragen | ABR-02; teilweise | Grenzen, Überschneidungen, inklusive Enddatum und Rückzug ergänzen. |
| F10 | Über Anträge entscheiden | ABR-02, RECHT-03, teilweise. [ABR-02 auf g04](Testlaeufe/Testlauf-2026-12-10-03.md) belegt Bewilligung und Widerruf. | Ablehnung, Konflikte und Sperren gesondert prüfen. |
| F11 | Abwesenheitsarten verrechnen | ABR-02, teilweise mit automatisierter Tagesbilanz für bewilligte Ferien und Gleitzeitabbau | Krankheit, unbezahlter Urlaub und Sabbatical mit nachgerechneten Werten ergänzen. |
| F12 | Persönliche Monatsauswertung | ABR-01, ABR-02 und ZEIT-01, teilweise. [Teilzeitsaldo](Testlaeufe/Testlauf-2026-12-10-02.md) sowie [Abwesenheiten mit Vortrag](Testlaeufe/Testlauf-2026-12-10-03.md) im Browser nachgerechnet. | CSV und Druck nachweisen. |
| F13 | Zeitmonat abschliessen | RECHT-03; teilweise | Positiven Abschluss und Blockierungen durch Zeit, Reihenfolge, Antrag und Uhr konkret ausarbeiten. |
| F14 | Abschluss wieder öffnen | Kein Fall; offen | Jüngster Abschluss, definitives Lohnblatt und anschliessende Korrektur prüfen. |
| F15 | Projektstunden auswerten | ZEIT-01, RECHT-02, teilweise. [Projektberichte, Summen und Rollen](Testlaeufe/Testlauf-2026-12-10-04.md) auf g04 geprüft. | Projekt ohne Buchungen prüfen. |
| F16 | Projekte und Leitung verwalten | RECHT-03; teilweise | Eindeutige Namen, Zuweisung, Wechsel, Entfernung und sofortige Wirkung auf Monate ergänzen. |
| F17 | Änderungen nachvollziehen | Kein Fall; offen | Protokollfelder, letzte 50 Vorgänge und Journalrechte prüfen. |
| F18 | Stundenliste erstellen | RECHT-03; teilweise | Spalten, Eintrittsgrenze, unbezahlte Minuten, Druck und CSV mit Sollwerten prüfen. |
| F19 | Grundlohn bestimmen | ABR-03, teilweise. [Berechnung und HR-Integration](Testlaeufe/Testlauf-2026-12-10-05.md) belegen Arbeit und bezahlte Gutschrift beim Stundenlohn. | Testserver-Lohnblatt, Rundungsfall, Monatslohn und Korrekturen prüfen. |
| F20 | Auszahlungsbetrag berechnen | ABR-03, teilweise. [HR-Integration](Testlaeufe/Testlauf-2026-12-10-05.md) belegt Zulage, Abzüge, Auszahlung und Abweisung bei Abzügen über Brutto. | Weitere Betragsgrenzen und Varianten prüfen. |
| F21 | Lohnblatt speichern und ausgeben | ABR-03 und RECHT-03, teilweise. [Lokaler Test](Testlaeufe/Testlauf-2026-12-10-05.md) belegt Speichern und erneutes Lesen des Entwurfs. | Ablauf auf g04, Neuberechnung, definitiven Stand, Schutz, Wiederöffnung und Ausgabe prüfen. |
| F22 | Konten anlegen | RECHT-03; teilweise | Konkrete gültige und ungültige Konten, Login-, Saldo-, Passwort- und Plangrenzen prüfen. |
| F23 | Anmeldung und Kontowechsel | ZEIT-01, RECHT-01; teilweise | Passwortwechsel, ungültiges altes Passwort und Sitzungsinvalidierung konkret prüfen. |

## Qualitätsanforderungen

| ID | Anforderung | Testfall / Stand | Fehlende Aspekte oder nächste Arbeit |
| --- | --- | --- | --- |
| Q01 | Sitzungen und Zugang schützen | Kein Fall; offen | Zwölfstundenablauf, Anmeldebegrenzung, Passwortspeicherung und Cookieattribute prüfen. |
| Q02 | Rechte serverseitig durchsetzen | RECHT-01–03, teilweise. [RECHT-02](Testlaeufe/Testlauf-2026-12-10-04.md) belegt abgewiesene Lesezugriffe beider Leitungsrollen auf g04 und lokal. | Negative Schreibprüfungen, weitere Rollenkombinationen und übrige Schnittstellenvoraussetzungen prüfen. |
| Q03 | Bedienung am Gerät unterstützen | FEHLER-01, ZUGANG-01; teilweise | Konkrete Bildschirmgrössen und weitere Status-/Meldungsfälle festlegen. |
| Q04 | Lokal und offline betreiben | Kein vollständiger Fall; offen | Windows-Paket, Offline-Betrieb, Loopback, Port und Benutzerrechte wiederholbar prüfen. Ein lokaler Kurztest ist kein vollständiger Nachweis. |
| Q05 | Mehrere Geräte verbinden | ZUGANG-01; teilweise | HTTPS-Zertifikat, Bindung, gemeinsamer Datenstand und Sperre von Demopasswörtern gezielt prüfen. |
| Q06 | Gleichzeitige Änderungen konsistent speichern | LAST-01; teilweise | Transaktionsfehler/Teilbuchungen gezielt und wiederholbar prüfen; echte Gleichzeitigkeit nachweisen. |
| Q07 | Ausgangsstand und Sicherung bereitstellen | Anleitung und Kurztest vorhanden; kein vollständiger Fall | Sicherung und Wiederherstellung nach Änderung sowie Starterverhalten als Testfall durchführen und belegen. |
| Q08 | Bestehende Daten und Entwicklungsbetrieb | Kein vollständiger Fall; offen | Migration alter Daten/Passwörter und konfigurierbarer Testbetrieb gezielt prüfen. |

## Bewertungsraster: Soll und Nachweise

Die folgende Übersicht ordnet Grundlagen, vorhandene Nachweise und verbleibende Lücken den zehn Bereichen des Bewertungsrasters zu.

| Bereich | Vorhandene Grundlage | Offener Nachweis / Lücke |
| --- | --- | --- |
| Risiken und Prioritäten | [Risiken und Prioritäten](Risiken-und-Prioritaeten.md): Bereiche, Folgen, Reihenfolge und Tiefe | Prüfen, ob Änderungen oder neue Erkenntnisse bei der Ausführung berücksichtigt werden. |
| Testziele | [Testkonzept](Testkonzept.md), [offene Fragen](Offene-Fragen-und-Entscheidungen.md) | Last-Sollwerte und weitere Annahmen mit Auftraggeberschaft klären; offene Entscheidungen dokumentieren. |
| Testmethoden | Testkonzept und [Testdaten](Testdaten.md) | Konkrete Werkzeugwahl und Umsetzung der geplanten Automatisierung ergänzen; Daten je Fall auf Serverstand abstimmen. |
| Zeiterfassung | [ZEIT-01](Testlaeufe/Testlauf-2026-12-10-01.md) belegt Speichern, Korrigieren, erneuten Abruf und Löschen auf g04. | ZUGANG-01 in den vereinbarten Nutzungssituationen ausführen. |
| Abrechnung | [ZEIT-01](Testlaeufe/Testlauf-2026-12-10-01.md), [ABR-01](Testlaeufe/Testlauf-2026-12-10-02.md) und [ABR-02](Testlaeufe/Testlauf-2026-12-10-03.md) belegen Projekt- und Monatssummen, Teilzeit und Abwesenheiten auf g04. [ABR-03](Testlaeufe/Testlauf-2026-12-10-05.md) belegt das Lohnrechnen lokal. | ABR-03 auf g04 nach Freigabe eines isolierten Lohntestdatenstands abschliessen. |
| Rollenrechte | [Rollenübersicht](Rollen-und-Testkonten.md) und [RECHT-02](Testlaeufe/Testlauf-2026-12-10-04.md) mit erlaubten Projektberichten und abgewiesenen Personaldaten-Lesezugriffen. | Negative Schreibzugriffe und weitere Rollenfälle RECHT-01 und RECHT-03 ausführen. |
| Fehleingaben | FEHLER-01 | Ungültige Eingabe, Verständlichkeit und Datenvergleich im Lauf belegen. |
| Gleichzeitige Nutzung | LAST-01, LAST-02; [Entscheidungsvorlage](Offene-Fragen-und-Entscheidungen.md) | Benutzerzahl/Aktionen, Antwortzeit- und Stabilitätskriterien vereinbaren; Last erzeugen, messen und Zustand prüfen. |
| Wiederholbarkeit | Testdaten, Testfälle, [Ausführungsanleitung](Ausfuehrung-und-Wiederherstellung.md) | Alle Ausgangszustände und blockierten Fälle vervollständigen; Wiederherstellung nach Änderung und Wiederholung durch eine andere Person nachweisen. |
| Ergebnisnachweise | Verlinkte Läufe zu ZEIT-01, ABR-01–03 und RECHT-02 mit Istwerten und dokumentierten Grenzen. | Übrige Läufe und allfällige Retests auswerten. Empfehlung zur Einführung mit Lücken und Restrisiken abschliessen. |

## Priorisierte nächste Schritte

1. Für die offenen P0-Anforderungen den Lohnblatt-Lauf auf g04 und weitere Rechteprüfungen vorbereiten. Die fehlenden Testdaten und die Wiederherstellung klären.
2. Abschluss/Wiederöffnung, Abwesenheitsarten, Wochenplangrenzen und Datenintegrität um konkrete Fälle ergänzen; anschliessend weitere oben offene F- und Q-Anforderungen ausarbeiten.
3. Lastkriterien und Testserverzugang gemäss offenen Fragen abstimmen. Fehlende Voraussetzungen als blockiert ausweisen.
4. Die übrigen Fälle in der verfügbaren Testumgebung durchführen. Laufprotokolle, Abweichungen und verbleibende Lücken für die Einführungsempfehlung zusammenführen.
