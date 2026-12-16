# Offene Fragen und Entscheidungen – Tempus

Stand: 16.12.2026. Der Projektauftrag V1.0, Systemziel 7, gibt den Arbeitsmassstab für den Lasttest vor. Ergänzende Messbedingungen und die Freigabe der Umgebung sind offen. Grundlage sind ausserdem die Aufgabenstellung, das Pflichtenheft Tempus 1.1.0 sowie [Testkonzept](Testkonzept.md) und [Testfälle](Testfaelle.md).

## 1. Priorisierte Fragen

| ID | Frage und benötigte Entscheidung | Vorschlag / Grund | Zuständig für Entscheidung | Status |
| --- | --- | --- | --- | --- |
| OF-01 | Wie viele Personen sollen gleichzeitig angemeldet sein und wie viele davon führen gleichzeitig Aktionen aus? Welches typische und welches Spitzenlast-Szenario ist relevant? | Zehn gleichzeitige Benutzer gemäss Systemziel 7 und Annahme A2. Das konkrete Aktionsprofil bleibt offen. | Auftraggeberschaft und Entwicklung | Testsoll dokumentiert, Bestätigung offen |
| OF-02 | Welche konkreten Aktionen und welcher Anteil je Aktion bilden die Nutzung ab? | Login, persönliche Monatsübersicht, Buchung speichern sowie Projektbericht; Konten, Datenumfang und Verhältnis Lesen/Schreiben ausdrücklich festlegen. | Auftraggeberschaft und Entwicklung | Offen |
| OF-03 | Welche Antwortzeit ist für welche Aktion zulässig und wie wird sie bewertet? | Ladezeit strikt unter 2,0 s gemäss Systemziel 7 und Annahme A3. Anzahl und Maximum je Aktion ausweisen. | Auftraggeberschaft und Entwicklung | Testsoll dokumentiert, Bestätigung offen |
| OF-04 | Welche Fehlerquote, welche Abbrüche und welcher Datenverlust sind zulässig? | Kein Absturz gemäss Systemziel 7. Datenintegrität prüfen und technische Fehler sowie Abbrüche erfassen. | Auftraggeberschaft und Entwicklung | Tolerierte Fehlerquote offen |
| OF-05 | Wie lange dauert der Lastlauf, welche Vorlaufzeit gilt und von wo wird gemessen? | Vorschlag zur Diskussion: 2 Minuten Vorlauf, anschliessend 10 Minuten Messung; Zeitpunkt, Netzwerkweg, Werkzeug, Anzahl Messungen und Serverkonfiguration dokumentieren. | Entwicklung und Testserver-Verantwortliche mit Auftraggeberschaft | Offen |
| OF-06 | Wann und unter welcher Adresse wird der Testserver bereitgestellt? Welche Version, Konfiguration und Zugangswege gelten? | Gemäss Auftrag ist die Woche ab 30.11. vorgesehen; tatsächliche Bereitstellung und Build/Commit vor dem Lauf festhalten. | Testserver-Verantwortliche | Offen |
| OF-07 | Welche Konten, Rollen, Projektzuweisungen und Testdaten stehen bereit? Wie werden Daten isoliert und zurückgesetzt? | Getrennte Konten und reproduzierbarer Ausgangsstand; kein eigenmächtiges Zurücksetzen gemeinsamer Daten. | Testserver-Verantwortliche und Auftraggeberschaft | Offen |
| OF-08 | Welche Browser, Versionen und Geräte sowie welche Zugänge für Büro, Homeoffice und unterwegs sind verbindlich zu prüfen? | Desktop und mobile Ansicht sowie tatsächlich verfügbare externe Zugangswege dokumentieren; Simulationen gesondert kennzeichnen. | Auftraggeberschaft | Offen |
| OF-09 | Wer erhält kritische Fehler, über welchen Kanal und innerhalb welcher Frist? Wer entscheidet über Schweregrad und Priorität? | Kritische Probleme frühzeitig mit reproduzierbaren Schritten und Auswirkungen melden; konkrete Zuständigkeit und Frist festlegen. | Auftraggeberschaft und Entwicklung | Offen |
| OF-10 | Welche Kriterien und welche Person bestimmen Einführung, Abbruch bzw. Freigabe trotz offener Fehler? | Offene kritische Datenschutz-, Datenverlust- oder Abrechnungsfehler sprechen aus Testsicht gegen Einführung. Verbindliche Kriterien und Risikoverantwortung abstimmen. | Auftraggeberschaft | Offen |
| OF-11 | Wie ist die Abgabe einzureichen und welche Nachweise bzw. Formate werden verlangt? | Auftrag nennt Abgabe bis 20.12.2026; Form wird separat bekannt gegeben. | Lehrperson / Auftraggeberschaft | Offen |
| OF-12 | Welches Vollzeit-Wochensoll gilt fachlich? | Für den Test von Tempus 1.1.0 gelten 40 h gemäss Produktpflichtenheft F07. Die im Statusbericht vom 08.12. festgehaltene Abweichung zu 42 h im Projektpflichtenheft bleibt für die Abnahme offen. Die 42 h in Kapitel 8.1 des Projektauftrags sind der geplante Projektaufwand. | Auftraggeberschaft | Fachliche Bestätigung offen, Testsoll für diesen Produktstand dokumentiert |

## 2. Leistungstest: Entscheidungsvorlage

Der Projektauftrag V1.0 nennt unter Systemziel 7 zehn gleichzeitige Benutzer, Ladezeiten unter 2,0 s und keinen Absturz. A2 und A3 führen Nutzerzahl und Zeitgrenze als Projektannahmen. Für die Auswertung wird jeder gemessene Ladevorgang mit der Grenze verglichen. Der frühere Vorschlag, nur das 95. Perzentil zu vergleichen, genügt dafür nicht. Für eine Leistungsabnahme braucht es zusätzlich die dokumentierte Messkonfiguration und eine dafür freigegebene Testumgebung.

Für die Entscheidung festzuhalten:

| Parameter | Vereinbarter Wert |
| --- | --- |
| Gleichzeitige aktive Benutzer / Konten | 10 gleichzeitige Benutzer gemäss Projektauftrag, Konten und Aktionen vor dem Lauf erfassen |
| Aktionen und Verteilung | Offen |
| Vorlauf, Messdauer und Lastprofil | Offen |
| Antwortzeitgrenze und Auswertung je Aktion | Jede gemessene Ladezeit unter 2,0 s, je Aktion mindestens Anzahl und Maximum festhalten |
| Fehlerquote, Timeouts und Abbrüche | Kein Absturz gemäss Projektauftrag. Fehler, Timeouts und Abbrüche einzeln erfassen. Eine tolerierte Fehlerquote ist offen. |
| Datenintegrität und Abgleich nach dem Lauf | Offen |
| Messpunkt, Werkzeug/Version und Umgebung | Offen |
| Entscheidende Personen und Datum | Offen |

Unabhängig von einer Zeitgrenze ist der separate Integritätsfall LAST-01 gemäss Q06 vorgesehen. Messungen ohne bestätigte Kriterien dürfen als Beobachtung berichtet werden, aber nicht als bestandene Leistungsabnahme.

## 3. Entscheidungsprotokoll

Für jede Antwort Frage-ID, Entscheidung und konkrete Werte, entscheidende Person/Rolle, Datum, Quelle bzw. Gespräch und allfällige Auswirkungen auf Testkonzept und Testfälle festhalten. Danach Testfälle und Sollwerte versioniert aktualisieren und offene Widersprüche klären. Ein fehlender Eintrag bedeutet nicht Zustimmung.

| Frage-ID | Entscheidung / Wert | Person / Rolle | Datum und Quelle | Folge für Tests |
| --- | --- | --- | --- | --- |
| OF-01, OF-03, OF-04 | Zehn gleichzeitige Benutzer, Ladezeiten unter 2,0 s, kein Absturz als Testsoll | Projektteam | 16.12.2026, Projektauftrag V1.0, Systemziel 7 und Annahmen A2–A3 | LAST-02 danach auswerten, Freigabe der Umgebung und übrige Messbedingungen offen |
| OF-12 | 40 h als Sollwert für Tempus 1.1.0 | Projektteam | 16.12.2026, Pflichtenheft Tempus 1.1.0 F07 und Statusbericht 08.12. | Abweichung zu 42 h als offene Anforderung festhalten |
| OF-02, OF-05–OF-11 | Weitere Entscheide sind offen | Offen | Offen | Betroffene Fälle vorbereiten und fehlende Voraussetzungen im Laufprotokoll ausweisen |

## 4. Nächster Schritt im Projekt

Fragen OF-01 bis OF-07 vor Testbeginn beziehungsweise vor dem Lastlauf zur Klärung vorlegen; OF-08 bis OF-11 für Testumfang, Fehlerkommunikation und Abgabe rechtzeitig abstimmen. Es wurde mit dieser Datei keine Nachricht versendet und keine Vereinbarung getroffen. Bis Antworten vorliegen, betroffene Testfälle als offen oder blockiert führen und die Auswirkungen im Statusbericht ausweisen.
