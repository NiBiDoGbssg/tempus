# Testkonzept – Tempus

Stand: 26.11.2026 · Status: Entwurf zur Abstimmung · Projekt M450/M306

## 1. Auftrag und Ziel

Ein unabhängiger Test soll beurteilen, ob Tempus die dokumentierten Anforderungen erfüllt und für den Arbeitsalltag geeignet ist. Das Ergebnis ist eine nachvollziehbare Einführungsempfehlung mit Befunden, offenen Fehlern, nicht getesteten Bereichen und verbleibenden Risiken. Dieses Konzept ist ein Plan; es behauptet keine bestandenen Tests.

Grundlagen sind die `Aufgabenstellung und Bewertungsraster.pdf`, das `Pflichtenheft Tempus.pdf` (Version 1.1.0, F01–F23 und Q01–Q08), die mitgelieferte Bedienungsanleitung sowie [Testumgebung und Softwarestand](Testumgebung-und-Softwarestand.md) und [Risiken und Prioritäten](Risiken-und-Prioritaeten.md). Bei Widersprüchen oder fehlenden Angaben wird die Auftraggeberschaft einbezogen; Annahmen und Entscheidungen werden dokumentiert.

## 2. Umfang und Vorgehen

Getestet werden Zeiterfassung und Stempeluhr; Teilzeit, Gleitzeit und Abwesenheiten; Monats- und Projektabrechnung; Abschluss und Lohnblatt; Rollen, Anmeldung und Sicherheit; Fehlerbehandlung und Datenspeicherung; gleichzeitige Nutzung und Antwortzeiten; Bedienung, Gerätezugriff, Export und Wiederherstellung. Die Anforderungen F01–F23 und Q01–Q08 werden über eine Anforderungs-Testfall-Matrix den konkreten Fällen zugeordnet. Nicht verfügbare Umgebungen oder nicht durchgeführte Fälle werden als Lücken ausgewiesen.

Die Reihenfolge folgt der Risikomatrix: P0 zuerst (Berechnungen, Berechtigungen, Datenintegrität), danach P1 (Kernabläufe, Korrekturen, Abschluss und gleichzeitige Nutzung), anschliessend P2 (Bedienbarkeit und ergänzende Ausgaben). Jeder Risikobereich wird mindestens durch einen reproduzierbaren Fall abgedeckt; besonders folgenreiche Bereiche erhalten mehrere Normal-, Grenz- und Fehlerfälle. Wo Infrastruktur oder Zeit fehlt, wird die Lücke samt Auswirkung dokumentiert, nicht als bestanden gewertet.

## 3. Testziele, Sollwerte und Methoden

| Risiko | Testziel und überprüfbares Soll | Methode und vorgesehene Testdaten |
| --- | --- | --- |
| R01 Abrechnung | Arbeitszeit, Teilzeit, Abwesenheiten und Lohn stimmen mit unabhängig berechneten Werten überein. 08:00–12:30 minus 30 Minuten ergibt 240 Minuten. Bei 480 Minuten Soll und bewilligten Ferien ohne Arbeit: 480 Minuten Gutschrift, Differenz 0. 450 Minuten Arbeit + 30 Minuten Gutschrift zu CHF 30/h, CHF 20 Zulage und CHF 35 Abzug ergeben CHF 225 Auszahlung. | Berechnungen anhand festgehaltener Ausgangswerte manuell nachrechnen; wiederholbare Berechnungs- und Integrationstests automatisieren. 100 % und 60 %, Arbeitstag/planfreier Tag, Ferien/Gleitzeitabbau, Rundung und ungültige Werte. |
| R02 Rollenrechte | Erlaubte eigene, projektbezogene und übergreifende Zugriffe funktionieren gemäss Rollenmatrix; unzulässiges Lesen gibt keine geschützten Daten zurück und unzulässiges Schreiben verändert nichts. | Getrennte Konten für Mitarbeit, beide Projektleitungen, Entwicklungsleitung, HR und Administration; Oberfläche und direkte API-Aufrufe für Lesen und Ändern prüfen. Sollrechte aus Pflichtenheft vorab tabellieren. |
| R03 Datenintegrität | Gespeicherte gültige Daten bleiben nach erneutem Lesen und nach ungültiger Eingabe erhalten; keine Teilbuchung. Bei gleichzeitig überlappenden Buchungen derselben Person bleibt höchstens eine gültige Buchung bestehen. | Vorher-/Nachher-Vergleich über Oberfläche oder API; parallele Anfragen und erneutes Lesen auf isolierter Datenkopie. Normaler Schreibvorgang, ungültige Eingabe und konkurrierende Intervalle. |
| R04 Erfassung und Zugang | Eine eigene Buchung kann erstellt, geändert, gelöscht und nach erneutem Abruf geprüft werden; Stempeluhr verhält sich gemäss F04–F05. Die vorgesehenen Nutzungssituationen werden abgedeckt. | Wiederholbare UI-/API-Fälle; Büro, Homeoffice und unterwegs auf verfügbaren Geräten und Netzen prüfen. Nicht verfügbare Situationen als Lücke ausweisen. |
| R05 Projektsummen | Nach Änderung einer Buchung entsprechen persönliches Monatstotal und Projektsumme beim nächsten Abruf den unabhängig neu berechneten Werten. | Definierte Ausgangssummen erfassen, eine bekannte Buchung ändern, beide Summen vergleichen; Projektleitung und Entwicklungsleitung getrennt prüfen. |
| R06 Fehleingaben | Ungültige Eingabe wird abgewiesen, die Meldung erklärt den Anlass und vorhandene Daten bleiben unverändert; zulässige Grenzwerte werden akzeptiert. | Beispielsweise Pause mindestens so lang wie Anwesenheit und Überschneidung prüfen; angrenzende Intervalle und 24:00 als zulässiges Ende testen. Daten vor/nachher vergleichen; Meldung manuell beurteilen. |
| R07 Last und Stabilität | Gemessene Antwortzeiten erfüllen die mit der Auftraggeberschaft vereinbarten Grenzen; Fehler, Abbrüche und Datenverlust bleiben innerhalb vereinbarter Grenzen. Ohne Vereinbarung keine Leistungsabnahme behaupten. | Definierte gleichzeitige Lese- und Schreibaktionen mit mehreren Konten, protokollierter Benutzerzahl, Dauer und Umgebung; Antwortzeiten, Fehlerrate, Abbrüche und Datenzustand erfassen. |
| R08 Abschluss | Vergangene Monate werden je Person in der vorgesehenen Reihenfolge geschlossen; offene Anträge oder laufende Uhr verhindern den Abschluss. Wiederöffnung beginnt beim jüngsten Abschluss und berücksichtigt definitive Lohnblätter. | HR-/Admin-Fälle mit offenen und geschlossenen Monaten; positive und blockierte Schritte sowie unveränderte Daten prüfen. |
| R09 Bedienung | Person, Monat und Status sind erkennbar; Navigation und Formulare bleiben bei repräsentativen Bildschirmbreiten nutzbar; Meldungen benennen den Anlass. | Manuelle Szenarien mit dokumentiertem Browser, Gerät und Bildschirmbreite; Desktop und schmale Ansicht. |
| R10 Betrieb/Wiederherstellung | Eine neue Testkopie lässt sich gemäss Anleitung starten und zum dokumentierten Ausgangsstand zurückführen. Gerätezugriff und Migration entsprechen den Voraussetzungen und Anforderungen, soweit Umgebung verfügbar. | Anleitung von zweiter Person ausführen lassen; Datenbank-Prüfsumme vor dem Lauf vergleichen. Offline, HTTPS und Migration mit geeigneten Voraussetzungen separat prüfen. |
| R11 Ausgabe/Protokoll | CSV, Druck und Stundenliste enthalten für ausgewählte Fälle dieselben relevanten Werte wie die Auswertung; Änderungsprotokoll zeigt Zeitpunkt, handelnde Person und Aktion gemäss F17. | Manuelle Sichtprüfung und Vergleich ausgewählter Datensätze und Summen; Export bei Bedarf automatisiert auf Inhalt prüfen. |

Die Tabelle definiert die Testziele; konkrete Testfall-IDs, einzelne Schritte, eindeutige Daten und erwartete Werte je Fall entstehen in der anschliessenden Testfallarbeit. Insbesondere sind F01–F23 und Q01–Q08 dort vollständig zuzuordnen, inklusive Passwortwechsel, Sitzungs- und Zugangsschutz, Projekten, Lohnblatt, Datenmigration und Netzbetrieb. Falls eine Anforderung nicht geprüft werden kann, ist dies ausdrücklich zu begründen.

## 4. Methoden und Werkzeuge

- **Fachliche Blackbox-Tests:** Oberfläche und öffentliche API gegen Pflichtenheft prüfen. Äquivalenzklassen und Grenzwerte wählen, z. B. gültige/ungültige Pause, 24:00, 60-%-Wochenplan und unterschiedliche Abwesenheitsarten. Sollwerte unabhängig von der Implementierung berechnen.
- **Automatisierung, soweit eingerichtet:** Wiederholbare Berechnungs-, API-, Rechte- und Integrationsfälle eignen sich für Skripte oder ein .NET-Testprojekt; sie liefern schnelle Regressionen. Die konkrete Werkzeugauswahl und Ausführungsbefehle werden bei Implementierung samt Version dokumentiert. Es sind noch keine solchen Tests als vorhanden vorausgesetzt.
- **Manuelle Tests:** Bedienbarkeit, verständliche Meldungen, Bildschirmgrössen, Druck und repräsentative Gerätezugriffe werden anhand wiederholbarer Schritte beurteilt. Screenshots dürfen keine echten Personendaten oder Passwörter enthalten.
- **Last- und Parallelitätstests:** Ein geeignetes Skript oder Lastwerkzeug erzeugt definierte gleichzeitige Aktionen. Messverfahren und Werkzeugversion werden vor dem Lauf festgehalten; Datenintegrität wird nach dem Lauf gesondert geprüft.
- **Regression und Retest:** Korrekturen zuerst mit dem ursprünglichen Fehlerfall nachtesten, danach betroffene Nachbarfälle und priorisierte Kernfälle erneut ausführen.

## 5. Umgebung und Testdaten

Lokale Vorbereitung und identifizierter Softwarestand stehen in [Testumgebung und Softwarestand](Testumgebung-und-Softwarestand.md). Offizielle Testläufe erfolgen nach Bereitstellung auf dem Testserver; pro Lauf werden Version/Build, Umgebung, URL bzw. Zugangsweg, Browser und Version, Datum/Uhrzeit, Testkonto, Datenstand und Konfiguration festgehalten. Lokale Ergebnisse werden getrennt ausgewiesen.

Die bereitgestellte SQLite-Ausgangsdatenbank ist laut Anleitung ein fiktiver gemeinsamer Datenstand. Für lokale Tests pro Lauf eine eigene Kopie verwenden und die Originaldatei nicht verändern. Vor Testbeginn Konten, Rollen, Projektzuordnungen, Pensen, offene bzw. geschlossene Monate und vorhandene Buchungen gegen den tatsächlichen Ausgangsstand prüfen. Für Serverläufe Bereitstellung und Reset mit der verantwortlichen Stelle klären; keine gemeinsame Datenbank ohne abgestimmte Isolation zurücksetzen.

Die Datenplanung umfasst 100 % und 60 % Pensum, planfreie Tage, mehrere Projekte, bewilligte und offene Abwesenheiten, offene und abgeschlossene Monate sowie Stunden- und Monatslohn. Zusätzlich Eingaben an Grenzen und ausserhalb der erlaubten Bereiche vorsehen. Konkrete Datumswerte, Vorträge und erwartete Monatssummen pro Testfall festhalten, damit Ergebnisse unabhängig nachgerechnet und Läufe wiederholt werden können. Zugangsdaten nur für die vorgesehene Testumgebung verwenden.

## 6. Testfall- und Ergebnisnachweise

Jeder Testfall erhält ID, Titel, Anforderungs- und Risikobezug, Priorität, Ziel, Methode, Rolle, Voraussetzungen, Ausgangsdaten, genaue Schritte, erwartetes Ergebnis und Hinweise zur Wiederherstellung. Für jeden Lauf zusätzlich Datum, ausführende Person, Version/Umgebung, tatsächliches Ergebnis, Status und Beleg oder Fehler-ID erfassen. Status: **nicht ausgeführt**, **bestanden**, **fehlgeschlagen** oder **blockiert** mit Grund. Ein bestandener Fall benötigt einen nachvollziehbaren Beleg.

Ein Fehlerbericht enthält ID, Schweregrad, Version und Umgebung, Rolle/Daten, reproduzierbare Schritte, Soll/Ist, Auswirkungen, Belege, Status und Retest. Kritische Abweichungen frühzeitig über den mit der Auftraggeberschaft vereinbarten Weg melden; keine Meldung oder Freigabe ohne tatsächliche Prüfung behaupten.

## 7. Eintritt, Abschluss und Empfehlung

**Voraussetzungen für einen offiziellen Lauf:** Testserver freigegeben und erreichbar; Version und Konfiguration bekannt; Testkonten, Rechte und geeigneter Datenstand verfügbar; Testfälle mit Sollwerten und Protokollvorlage vorbereitet; Wiederherstellung oder Isolation geklärt. Fehlende Voraussetzungen als Blockierung dokumentieren.

**Vorschlag für Abschluss und Empfehlung:** Alle priorisierten Fälle ausführen oder mit Begründung als Lücke ausweisen, Befunde reproduzierbar dokumentieren und Korrekturen nachtesten. Offene kritische Fehler, insbesondere Datenschutzverletzung, Datenverlust oder nachgewiesen falsche Abrechnung, sprechen gegen eine Einführung. Eine positive Empfehlung setzt darüber hinaus voraus, dass die vereinbarten Freigabekriterien erfüllt und verbleibende Risiken akzeptiert sind. Diese Kriterien und die zuständige entscheidende Person sind noch abzustimmen; sie sind keine bereits erteilte Freigabe.

Der Abschlussbericht zeigt je Risiko Abdeckung, Ergebnisse, offene Fehler und Lücken sowie deren Einfluss auf die Empfehlung. Er enthält keine erfundenen Messergebnisse und unterscheidet lokale Vorprüfung und Testserverlauf.

## 8. Termine und offene Entscheidungen

- **26.11.2026:** Testkonzept, Testfälle und Testdaten vorbereiten.
- **Woche ab 30.11.2026:** Tests nach Bereitstellung auf dem Testserver beginnen.
- **03.12.2026:** Statusbericht; **10.12.2026:** Projektarbeit und Präsentation gemäss Kickoff; **17.12.2026:** M306-Präsentation aller Gruppen; **20.12.2026, 23:59:** Projektabgabe. Abgabeform separat klären.
- Auftraggeberschaft/Entwicklung: Anzahl gleichzeitiger Benutzer, Aktionen, Testdauer, Antwortzeitgrenze, zulässige Fehlerquote und Messmethode vereinbaren. Beispielwerte sind keine verbindlichen Vorgaben.
- Unterstützte Browser und Geräte, Zugriff im Homeoffice/unterwegs, Serverversion, Testkonten, Rücksetzung, Fehler-Meldeweg und verbindliche Freigabekriterien klären. Bis zur Entscheidung als offen führen.
