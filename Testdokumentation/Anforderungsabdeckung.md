# Anforderungsabdeckung – Tempus

Stand 16.12.2026. Die Übersicht bewertet, ob die vorhandenen [Testfälle](Testfaelle.md) konkrete Prüfschritte und Sollwerte für die jeweilige Anforderung enthalten. **Teilweise** bedeutet, dass einzelne Aspekte abgedeckt sind. **Offen** bedeutet, dass ein geeigneter konkreter Testfall fehlt. Die ausgeführten Prüfungen sind mit ihren Protokollen verknüpft. Die [zusätzlichen lokalen Nachweise](Testlaeufe/Testlauf-2026-12-16-01.md) unterscheiden Anwendungsschicht, lokales HTTP und ausstehende Serverprüfungen.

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
| F13 | Zeitmonat abschliessen | RECHT-03 und ABSCHLUSS-01; lokal bestanden für positiven Abschluss und offenen Antrag. | Sperren bei laufender Uhr und Reihenfolge ergänzen, Nachweis auf dem Server steht aus. |
| F14 | Abschluss wieder öffnen | ABSCHLUSS-01; lokal bestanden für Sperre bei definitivem Lohnblatt sowie Wiederöffnung und nachfolgende Korrektur. | Reihenfolge mehrerer geschlossener Monate und Servernachweis offen. |
| F15 | Projektstunden auswerten | ZEIT-01, RECHT-02, teilweise. [Projektberichte, Summen und Rollen](Testlaeufe/Testlauf-2026-12-10-04.md) auf g04 geprüft. | Projekt ohne Buchungen prüfen. |
| F16 | Projekte und Leitung verwalten | RECHT-03; teilweise | Eindeutige Namen, Zuweisung, Wechsel, Entfernung und sofortige Wirkung auf Monate ergänzen. |
| F17 | Änderungen nachvollziehen | Kein Fall; offen | Protokollfelder, letzte 50 Vorgänge und Journalrechte prüfen. |
| F18 | Stundenliste erstellen | RECHT-03; teilweise | Spalten, Eintrittsgrenze, unbezahlte Minuten, Druck und CSV mit Sollwerten prüfen. |
| F19 | Grundlohn bestimmen | ABR-03, teilweise. [Berechnung und HR-Integration](Testlaeufe/Testlauf-2026-12-10-05.md) belegen Arbeit und bezahlte Gutschrift beim Stundenlohn. | Testserver-Lohnblatt, Rundungsfall, Monatslohn und Korrekturen prüfen. |
| F20 | Auszahlungsbetrag berechnen | ABR-03, teilweise. [HR-Integration](Testlaeufe/Testlauf-2026-12-10-05.md) belegt Zulage, Abzüge, Auszahlung und Abweisung bei Abzügen über Brutto. | Weitere Betragsgrenzen und Varianten prüfen. |
| F21 | Lohnblatt speichern und ausgeben | ABR-03, RECHT-03 und ABSCHLUSS-01, teilweise. Entwurf, definitiver Stand, Schutz und Wiederöffnung lokal geprüft. | Ablauf auf g04, Neuberechnung und Ausgabe prüfen. |
| F22 | Konten anlegen | RECHT-03; teilweise | Konkrete gültige und ungültige Konten, Login-, Saldo-, Passwort- und Plangrenzen prüfen. |
| F23 | Anmeldung und Kontowechsel | ZEIT-01, RECHT-01; teilweise | Passwortwechsel, ungültiges altes Passwort und Sitzungsinvalidierung konkret prüfen. |

## Qualitätsanforderungen

| ID | Anforderung | Testfall / Stand | Fehlende Aspekte oder nächste Arbeit |
| --- | --- | --- | --- |
| Q01 | Sitzungen und Zugang schützen | Kein Fall; offen | Zwölfstundenablauf, Anmeldebegrenzung, Passwortspeicherung und Cookieattribute prüfen. |
| Q02 | Rechte serverseitig durchsetzen | RECHT-01–03, teilweise. [RECHT-02](Testlaeufe/Testlauf-2026-12-10-04.md) belegt abgewiesene Lesezugriffe beider Leitungsrollen auf g04. Weitere Lese- und Schreibprüfungen für alle Geschäftsrollen sind lokal belegt. | Zusätzliche Rollenprüfungen in der bereitgestellten Umgebung und übrige Schnittstellenvoraussetzungen prüfen. |
| Q03 | Bedienung am Gerät unterstützen | FEHLER-01, ZUGANG-01; teilweise | Konkrete Bildschirmgrössen und weitere Status-/Meldungsfälle festlegen. |
| Q04 | Lokal und offline betreiben | Kein vollständiger Fall; offen | Windows-Paket, Offline-Betrieb, Loopback, Port und Benutzerrechte wiederholbar prüfen. Ein lokaler Kurztest ist kein vollständiger Nachweis. |
| Q05 | Mehrere Geräte verbinden | ZUGANG-01; teilweise | HTTPS-Zertifikat, Bindung, gemeinsamer Datenstand und Sperre von Demopasswörtern gezielt prüfen. |
| Q06 | Gleichzeitige Änderungen konsistent speichern | LAST-01 hat im lokalen HTTP-Lauf genau eine vollständige Buchung aus zwei gleichzeitig angestossenen Anfragen nachgewiesen. LAST-02 mit 10 Konten ohne Datenabweichung. | Serverlauf und weitere Transaktionsfehler bzw. Teilbuchungsszenarien prüfen. |
| Q07 | Ausgangsstand und Sicherung bereitstellen | Prüfsumme und frische Datenkopie nach Änderungen sind lokal belegt. | Unabhängige Wiederholung und Starterverhalten belegen, Server-Wiederherstellung klären. |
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
| Rollenrechte | [Rollenübersicht](Rollen-und-Testkonten.md), RECHT-02 auf g04 sowie lokale Rollenprüfungen RECHT-01–03 mit Zustandsvergleich. | Ergänzte lokale Fälle auf g04 oder einer bereitgestellten isolierten Instanz wiederholen. |
| Fehleingaben | FEHLER-01: Zwei ungültige Eingaben, Fehlertexte und unveränderte Buchung und Summe lokal per HTTP belegt. | Browseranzeige, weitere Erfassungsmasken und g04 bleiben offen. |
| Gleichzeitige Nutzung | Lokale HTTP-Prüfung LAST-01 und LAST-02 mit zehn aktiven Konten, Zeitmessung und Datenabgleich. | Lastprofil und Umgebung für die Serverabnahme freigeben und Lauf dort wiederholen. |
| Wiederholbarkeit | Testdaten, Testfälle, [Ausführungsanleitung](Ausfuehrung-und-Wiederherstellung.md) | Alle Ausgangszustände und blockierten Fälle vervollständigen; Wiederherstellung nach Änderung und Wiederholung durch eine andere Person nachweisen. |
| Ergebnisnachweise | Verlinkte Läufe zu ZEIT-01, ABR-01–03 und RECHT-02 mit Istwerten und dokumentierten Grenzen. | Übrige Läufe und allfällige Retests auswerten. Empfehlung zur Einführung mit Lücken und Restrisiken abschliessen. |

## Priorisierte nächste Schritte

1. Lohnblatt, Abschluss/Wiederöffnung und zusätzliche Rollenprüfungen auf dem Testserver durchführen, sobald isolierte Testdaten und die Wiederherstellung geklärt sind.
2. Lasttest auf der freigegebenen Serverumgebung, Fehleingaben im Browser sowie Büro, Homeoffice und unterwegs belegen. Die Wiederherstellung durch ein weiteres Teammitglied wiederholen lassen.
3. Weitere P0/P1-Fälle für Abschlussreihenfolge, Stempeluhr, Abwesenheitsarten und Wochenplangrenzen ergänzen. Abdeckung, offene Befunde und Freigabeempfehlung aus den ausgeführten Fällen ableiten.
