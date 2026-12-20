# Offene Fragen und Entscheidungen – Tempus

Stand: 20.12.2026. Der Projektauftrag V1.0, Systemziel 7, gibt den Arbeitsmassstab für den Lasttest vor. Die gemessenen Kurzprofile auf dem bereitgestellten Server sind im [Serverlauf](Testlaeufe/Testlauf-2026-12-16-02.md) dokumentiert. Grundlage sind ausserdem die Aufgabenstellung, das Pflichtenheft Tempus 1.1.0 sowie [Testkonzept](Testkonzept.md) und [Testfälle](Testfaelle.md).

## 1. Priorisierte Fragen

| ID | Frage und benötigte Entscheidung | Vorschlag / Grund | Zuständig für Entscheidung | Status |
| --- | --- | --- | --- | --- |
| OF-01 | Wie viele Personen sollen gleichzeitig angemeldet sein und wie viele davon führen gleichzeitig Aktionen aus? Welches typische und welches Spitzenlast-Szenario ist relevant? | Zehn gleichzeitige Benutzer gemäss Systemziel 7 und Annahme A2. Das konkrete Aktionsprofil bleibt offen. | Auftraggeberschaft und Entwicklung | Testsoll dokumentiert, Bestätigung offen |
| OF-02 | Welche konkreten Aktionen und welcher Anteil je Aktion bilden die Nutzung ab? | Login, persönliche Monatsübersicht, Buchung speichern sowie Projektbericht; Konten, Datenumfang und Verhältnis Lesen/Schreiben ausdrücklich festlegen. | Auftraggeberschaft und Entwicklung | Offen |
| OF-03 | Welche Antwortzeit ist für welche Aktion zulässig und wie wird sie bewertet? | Ladezeit strikt unter 2,0 s gemäss Systemziel 7 und Annahme A3. Anzahl und Maximum je Aktion ausweisen. | Auftraggeberschaft und Entwicklung | Testsoll dokumentiert, Bestätigung offen |
| OF-04 | Welche Fehlerquote, welche Abbrüche und welcher Datenverlust sind zulässig? | Kein Absturz gemäss Systemziel 7. Datenintegrität prüfen und technische Fehler sowie Abbrüche erfassen. | Auftraggeberschaft und Entwicklung | Tolerierte Fehlerquote offen |
| OF-05 | Wie lange dauert der Lastlauf, welche Vorlaufzeit gilt und von wo wird gemessen? | Vorschlag zur Diskussion: 2 Minuten Vorlauf, anschliessend 10 Minuten Messung; Zeitpunkt, Netzwerkweg, Werkzeug, Anzahl Messungen und Serverkonfiguration dokumentieren. | Entwicklung und Testserver-Verantwortliche mit Auftraggeberschaft | Offen |
| OF-06 | Welche Version, Konfiguration und Zugangswege gelten auf dem bereitgestellten Server? | `g04` ist per HTTPS und zweistufiger Anmeldung erreichbar. Die geprüften Frontenddateien stimmen mit dem Repository überein. | Testserver-Verantwortliche | Zugang bestätigt, Backend-Build und Betriebskonfiguration offen |
| OF-07 | Welche Konten, Rollen, Projektzuweisungen und Testdaten stehen bereit? Wie werden Daten isoliert und zurückgesetzt? | Die bereitgestellten Rollen sind erreichbar. Die HR- und Lastprüfungen vom 16.12. nutzten separate synthetische Mitarbeit-Konten. Buchungen wurden nach dem Test entfernt und der Entwurf neutralisiert. | Testserver-Verantwortliche und Auftraggeberschaft | Isolation für den Lauf belegt, Wiederherstellung des gesamten Servers offen |
| OF-08 | Welche Browser, Versionen und Geräte sowie welche Zugänge für Büro, Homeoffice und unterwegs sind verbindlich zu prüfen? | Desktop und mobile Ansicht sowie tatsächlich verfügbare externe Zugangswege dokumentieren; Simulationen gesondert kennzeichnen. | Auftraggeberschaft | Offen |
| OF-09 | Wer erhält kritische Fehler, über welchen Kanal und innerhalb welcher Frist? Wer entscheidet über Schweregrad und Priorität? | Kritische Probleme frühzeitig mit reproduzierbaren Schritten und Auswirkungen melden; konkrete Zuständigkeit und Frist festlegen. | Auftraggeberschaft und Entwicklung | Offen |
| OF-10 | Welche Kriterien und welche Person bestimmen Einführung, Abbruch bzw. Freigabe trotz offener Fehler? | Offene kritische Datenschutz-, Datenverlust- oder Abrechnungsfehler sprechen aus Testsicht gegen Einführung. Verbindliche Kriterien und Risikoverantwortung abstimmen. | Auftraggeberschaft | Offen |
| OF-11 | Wie wird die M450-Abgabe eingereicht? | ZIP-Datei und Link zum [GitHub-Repository](https://github.com/NiBiDoGbssg/tempus) in Microsoft Teams. | Projektleitung | Abgabeweg dokumentiert |
| OF-12 | Welches Vollzeit-Wochensoll gilt fachlich? | Für den Test von Tempus 1.1.0 gelten 40 h gemäss Produktpflichtenheft F07. Die im Statusbericht vom 08.12. festgehaltene Abweichung zu 42 h im Projektpflichtenheft bleibt für die Abnahme offen. Die 42 h in Kapitel 8.1 des Projektauftrags sind der geplante Projektaufwand. | Auftraggeberschaft | Fachliche Bestätigung offen, Testsoll für diesen Produktstand dokumentiert |
| OF-13 | Welche Last- und Freigabekriterien gelten bei widersprüchlichen Vorgaben? | Der Projektauftrag verlangt zehn gleichzeitige Nutzer, jede Ladezeit unter 2,0 s und keinen Absturz. Das Projektpflichtenheft M306 verlangt 50 parallele Nutzer, 95 % unter 2,0 s und keine Deadlocks oder Timeouts. Auch die Regeln für Muss-/Soll-Abdeckung und Freigabe unterscheiden sich. | Auftraggeberschaft und Entwicklung | Entscheidung und verbindliche Bezugsgrösse offen |
| OF-14 | Welche Projektberichte darf HR lesen und welcher Statuscode gilt bei verweigerten Zugriffen? | Die M306-Rollenmatrix erlaubt HR Projektstunden und das Gesamtdashboard. Die Tempus-Prüfungen verwenden die Sollrechte des Produktpflichtenhefts. M306 nennt HTTP 403 für Manipulationsversuche. Schutzwirkung und protokollierten Status getrennt bewerten. | Auftraggeberschaft und Entwicklung | Bestätigung offen |
| OF-15 | Welche Pflichtenheft-Anforderungen und Testfälle zählen als Muss, Hoch oder Soll? | Den [Abgleich](Anforderungsabdeckung.md#abgleich-mit-dem-projektpflichtenheft-m306) vervollständigen und für jeden Fall Priorität sowie Teststatus festlegen. Damit lassen sich ausgeführte und bestandene Fälle getrennt auswerten. | Auftraggeberschaft und Projektteam | Zuordnung und Nenner der Quoten offen |

## 2. Leistungstest: Entscheidungsvorlage

Der Projektauftrag V1.0 nennt unter Systemziel 7 zehn gleichzeitige Benutzer, Ladezeiten unter 2,0 s und keinen Absturz. A2 und A3 führen Nutzerzahl und Zeitgrenze als Projektannahmen. Für die Auswertung wird jeder gemessene Ladevorgang mit der Grenze verglichen. Der frühere Vorschlag, nur das 95. Perzentil zu vergleichen, genügt dafür nicht. Für eine Leistungsabnahme braucht es zusätzlich die dokumentierte Messkonfiguration und eine dafür freigegebene Testumgebung.

Für die Entscheidung festzuhalten:

| Parameter | Vereinbarter Wert |
| --- | --- |
| Gleichzeitige aktive Benutzer / Konten | 10 gleichzeitige Benutzer gemäss Projektauftrag, Konten und Aktionen vor dem Lauf erfassen |
| Aktionen und Verteilung | Eine Testbuchung, fünf Monatsübersichten und vier Projektberichte je Runde im abgabebezogenen Kurzprofil |
| Vorlauf, Messdauer und Lastprofil | Aufwärmrunde und fünf Messrunden. Verbindliches Dauerprofil und Grenzwerte für technische Fehler bleiben offen. |
| Antwortzeitgrenze und Auswertung je Aktion | Jede gemessene Ladezeit unter 2,0 s, je Aktion mindestens Anzahl und Maximum festhalten |
| Fehlerquote, Timeouts und Abbrüche | Kein Absturz gemäss Projektauftrag. Fehler, Timeouts und Abbrüche einzeln erfassen. Eine tolerierte Fehlerquote ist offen. |
| Datenintegrität und Abgleich nach dem Lauf | Anzahl und Minuten der neuen Buchungen mit den Sollwerten vergleichen. |
| Messpunkt, Werkzeug/Version und Umgebung | Windows, Python 3.12, vom Aufruf bis zur vollständigen HTTPS-Antwort auf g04. |
| Entscheidende Personen und Datum | Offen |

Unabhängig von einer Zeitgrenze ist der separate Integritätsfall LAST-01 gemäss Q06 vorgesehen. Messungen ohne bestätigte Kriterien dürfen als Beobachtung berichtet werden, aber nicht als bestandene Leistungsabnahme.

## 3. Entscheidungsprotokoll

Für jede Antwort Frage-ID, Entscheidung und konkrete Werte, entscheidende Person/Rolle, Datum, Quelle bzw. Gespräch und allfällige Auswirkungen auf Testkonzept und Testfälle festhalten. Danach Testfälle und Sollwerte versioniert aktualisieren und offene Widersprüche klären. Ein fehlender Eintrag bedeutet nicht Zustimmung.

| Frage-ID | Entscheidung / Wert | Person / Rolle | Datum und Quelle | Folge für Tests |
| --- | --- | --- | --- | --- |
| OF-01, OF-03, OF-04 | Zehn gleichzeitige Benutzer, Ladezeiten unter 2,0 s, kein Absturz als Testsoll | Projektteam | 16.12.2026, Projektauftrag V1.0, Systemziel 7 und Annahmen A2–A3 | LAST-02 danach auswerten, Freigabe der Umgebung und übrige Messbedingungen offen |
| OF-12 | 40 h als Sollwert für Tempus 1.1.0 | Projektteam | 16.12.2026, Pflichtenheft Tempus 1.1.0 F07 und Statusbericht 08.12. | Abweichung zu 42 h als offene Anforderung festhalten |
| OF-02, OF-05–OF-07 | Kurzprofil, Zugang und Isolation für den Lauf auf `g04` protokolliert | Projektteam | 16.12.2026, [Serverlauf](Testlaeufe/Testlauf-2026-12-16-02.md) | Ein Dauerprofil und ein bestätigter Server-Build bleiben offen. |
| OF-08–OF-10 | Weitere Entscheide sind offen | Offen | Offen | Betroffene Fälle und fehlende Nachweise im Abschlussbericht ausweisen. |
| OF-11 | ZIP-Datei und GitHub-Repository-Link in Microsoft Teams abgeben. | Nicola Bianchini, Projektleitung | 20.12.2026, Rückmeldung zur Abgabe | Abgabeweg in der [Abgabeübersicht](M450-Abgabe.md) festhalten. |

## 4. Verbleibende Entscheidungen

Priorität haben die Entscheide zu Wochensoll, Lastprofil, Rollenrechten und Muss-/Hoch-Zuordnung (OF-12 bis OF-15). Für PERF-01 fehlen die bestätigte Zuständigkeit, der Meldungsnachweis und ein vereinbarter Behebungstermin. Die Backend-Kennung je Lauf ist in der [Versionsübersicht](Testumgebung-und-Softwarestand.md) nachzuführen. Der [Abschlussbericht](Abschlussbericht.md) zeigt die Auswirkungen auf die Empfehlung.
