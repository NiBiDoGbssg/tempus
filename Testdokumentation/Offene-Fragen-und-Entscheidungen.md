# Offene Fragen und Entscheidungen – Tempus

Stand: 26.11.2026 · Status: zur Klärung vorbereitet; **noch keine Antworten oder Grenzwerte vereinbart**. Die Fragen dienen dem Gespräch mit Auftraggeberschaft, Entwicklung und der für den Testserver verantwortlichen Stelle. Die Zuständigkeiten unten sind Vorschläge, keine bereits bestätigten Zusagen. Grundlage: Aufgabenstellung, Pflichtenheft Tempus 1.1.0 (insbesondere offene Abnahmegrösse und Q04–Q06), [Testkonzept](Testkonzept.md) und [Testfälle](Testfaelle.md).

## 1. Priorisierte Fragen

| ID | Frage und benötigte Entscheidung | Vorschlag / Grund | Zuständig für Entscheidung | Status |
| --- | --- | --- | --- | --- |
| OF-01 | Wie viele Personen sollen gleichzeitig angemeldet sein und wie viele davon führen gleichzeitig Aktionen aus? Welches typische und welches Spitzenlast-Szenario ist relevant? | Ausgangspunkt zur Diskussion: 10 gleichzeitig aktive Personen; nicht aus den rund 50 Mitarbeitenden als Vorgabe ableiten. Realistische Spitzenlast mit Auftraggeber klären. | Auftraggeberschaft und Entwicklung | Offen |
| OF-02 | Welche konkreten Aktionen und welcher Anteil je Aktion bilden die Nutzung ab? | Login, persönliche Monatsübersicht, Buchung speichern sowie Projektbericht; Konten, Datenumfang und Verhältnis Lesen/Schreiben ausdrücklich festlegen. | Auftraggeberschaft und Entwicklung | Offen |
| OF-03 | Welche Antwortzeit ist für welche Aktion zulässig und wie wird sie bewertet? | Vorschlag zur Diskussion: 95 % der gemessenen Antworten je Aktionsart höchstens 2 Sekunden; zusätzlich Maximum und Anzahl Messungen ausweisen. Keine vereinbarte Grenze. | Auftraggeberschaft und Entwicklung | Offen |
| OF-04 | Welche Fehlerquote, welche Abbrüche und welcher Datenverlust sind zulässig? | Vorschlag: kein Datenverlust und keine teilweisen oder unzulässig überlappenden Buchungen; zulässige technische Fehlerquote explizit vereinbaren. | Auftraggeberschaft und Entwicklung | Offen |
| OF-05 | Wie lange dauert der Lastlauf, welche Vorlaufzeit gilt und von wo wird gemessen? | Vorschlag zur Diskussion: 2 Minuten Vorlauf, anschliessend 10 Minuten Messung; Zeitpunkt, Netzwerkweg, Werkzeug, Anzahl Messungen und Serverkonfiguration dokumentieren. | Entwicklung und Testserver-Verantwortliche mit Auftraggeberschaft | Offen |
| OF-06 | Wann und unter welcher Adresse wird der Testserver bereitgestellt? Welche Version, Konfiguration und Zugangswege gelten? | Gemäss Auftrag ist die Woche ab 30.11. vorgesehen; tatsächliche Bereitstellung und Build/Commit vor dem Lauf festhalten. | Testserver-Verantwortliche | Offen |
| OF-07 | Welche Konten, Rollen, Projektzuweisungen und Testdaten stehen bereit? Wie werden Daten isoliert und zurückgesetzt? | Getrennte Konten und reproduzierbarer Ausgangsstand; kein eigenmächtiges Zurücksetzen gemeinsamer Daten. | Testserver-Verantwortliche und Auftraggeberschaft | Offen |
| OF-08 | Welche Browser, Versionen und Geräte sowie welche Zugänge für Büro, Homeoffice und unterwegs sind verbindlich zu prüfen? | Desktop und mobile Ansicht sowie tatsächlich verfügbare externe Zugangswege dokumentieren; Simulationen gesondert kennzeichnen. | Auftraggeberschaft | Offen |
| OF-09 | Wer erhält kritische Fehler, über welchen Kanal und innerhalb welcher Frist? Wer entscheidet über Schweregrad und Priorität? | Kritische Probleme frühzeitig mit reproduzierbaren Schritten und Auswirkungen melden; konkrete Zuständigkeit und Frist festlegen. | Auftraggeberschaft und Entwicklung | Offen |
| OF-10 | Welche Kriterien und welche Person bestimmen Einführung, Abbruch bzw. Freigabe trotz offener Fehler? | Offene kritische Datenschutz-, Datenverlust- oder Abrechnungsfehler sprechen aus Testsicht gegen Einführung. Verbindliche Kriterien und Risikoverantwortung abstimmen. | Auftraggeberschaft | Offen |
| OF-11 | Wie ist die Abgabe einzureichen und welche Nachweise bzw. Formate werden verlangt? | Auftrag nennt Abgabe bis 20.12.2026; Form wird separat bekannt gegeben. | Lehrperson / Auftraggeberschaft | Offen |

## 2. Leistungstest: Entscheidungsvorlage

Der Test LAST-02 kann erst als Leistungsabnahme beurteilt werden, wenn OF-01 bis OF-05 verbindlich entschieden und die Infrastruktur für den Lauf freigegeben ist. Die obigen Zahlen sind **Diskussionsvorschläge**, keine Produkteigenschaften oder bereits geltende Anforderungen. Die Masszahl «95 %» bedeutet: je definierter Aktion liegen mindestens 95 % der im Messzeitraum erfassten Antwortzeiten innerhalb der vereinbarten Grenze; Anzahl und Verteilung der Messungen werden mitgeliefert. Fehler und Zeitüberschreitungen dürfen nicht stillschweigend aus dem Bericht verschwinden.

Für die Entscheidung festzuhalten:

| Parameter | Vereinbarter Wert |
| --- | --- |
| Gleichzeitige aktive Benutzer / Konten | Offen |
| Aktionen und Verteilung | Offen |
| Vorlauf, Messdauer und Lastprofil | Offen |
| Antwortzeitgrenze und Auswertung je Aktion | Offen |
| Fehlerquote, Timeouts und Abbrüche | Offen |
| Datenintegrität und Abgleich nach dem Lauf | Offen |
| Messpunkt, Werkzeug/Version und Umgebung | Offen |
| Entscheidende Personen und Datum | Offen |

Unabhängig von einer Zeitgrenze ist der separate Integritätsfall LAST-01 gemäss Q06 vorgesehen. Messungen ohne bestätigte Kriterien dürfen als Beobachtung berichtet werden, aber nicht als bestandene Leistungsabnahme.

## 3. Entscheidungsprotokoll

Für jede Antwort Frage-ID, Entscheidung und konkrete Werte, entscheidende Person/Rolle, Datum, Quelle bzw. Gespräch und allfällige Auswirkungen auf Testkonzept und Testfälle festhalten. Danach Testfälle und Sollwerte versioniert aktualisieren und offene Widersprüche klären. Ein fehlender Eintrag bedeutet nicht Zustimmung.

| Frage-ID | Entscheidung / Wert | Person / Rolle | Datum und Quelle | Folge für Tests |
| --- | --- | --- | --- | --- |
| OF-01–OF-11 | Noch keine Entscheidung dokumentiert | Offen | Offen | Betroffene Fälle vorbereiten; Ausführung oder Abnahme bei fehlender Voraussetzung blockieren |

## 4. Nächster Schritt im Projekt

Fragen OF-01 bis OF-07 vor Testbeginn beziehungsweise vor dem Lastlauf zur Klärung vorlegen; OF-08 bis OF-11 für Testumfang, Fehlerkommunikation und Abgabe rechtzeitig abstimmen. Es wurde mit dieser Datei keine Nachricht versendet und keine Vereinbarung getroffen. Bis Antworten vorliegen, betroffene Testfälle als offen oder blockiert führen und die Auswirkungen im Statusbericht ausweisen.
