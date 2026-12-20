# Offene Fragen und Entscheidungen – Tempus

Stand: 20.12.2026. Der Projektauftrag V1.0, Systemziel 7, gibt den Arbeitsmassstab für den Lasttest vor. Die gemessenen Kurzprofile auf dem bereitgestellten Server sind im [Serverlauf](Testlaeufe/Testlauf-2026-12-16-02.md) dokumentiert. Grundlage sind ausserdem die Aufgabenstellung, das Pflichtenheft Tempus 1.1.0 sowie [Testkonzept](Testkonzept.md) und [Testfälle](Testfaelle.md).

## 1. Priorisierte Fragen

| ID | Frage und benötigte Entscheidung | Vorschlag / Grund | Zuständig für Entscheidung | Status |
| --- | --- | --- | --- | --- |
| OF-01 | Wie viele Personen nutzen Tempus gleichzeitig? | 10 aktive Sitzungen als Testsoll nach Projektauftrag, Systemziel 7 und A2. Das überprüfte Kurzprofil umfasst zehn Aktionen je Runde. | Projektteam | Auswertungsgrundlage festgelegt |
| OF-02 | Welche Aktionen werden gemessen? | Eine Buchung speichern, fünf Monatsübersichten und vier Projektberichte abrufen. Anmeldung liegt vor dem Messfenster. | Projektteam | Gemischtes Kurzprofil dokumentiert |
| OF-03 | Welche Antwortzeit gilt? | Jede gemessene HTTPS-Antwort vom Aufruf bis zum vollständigen Empfang strikt unter 2,0 s gemäss Systemziel 7. | Projektteam | Auswertungsgrundlage festgelegt |
| OF-04 | Welche Fehler, Abbrüche und Datenverluste sind zulässig? | Kein Absturz gemäss Projektauftrag. Für den Nachtest zusätzlich 0 unerwartete technische Fehler, 0 Abbrüche und 0 fehlende, doppelte oder teilweise gespeicherte Buchungen als Prüfsoll ansetzen. | Projektteam | Zusatzgrenzen als Testannahme dokumentiert |
| OF-05 | Wie lange dauert der Lasttest? | Für den vergleichbaren Retest dieselbe Aufwärmrunde und fünf Messrunden. Für eine ergänzende Stabilitätsmessung 2 Minuten Vorlauf und 10 Minuten Messung als Testannahme. | Projektteam und Testserver-Verantwortliche | Kurzprofil belegt, Dauerlauf ausstehend |
| OF-06 | Welche Version, Konfiguration und Zugangswege gelten auf dem bereitgestellten Server? | `g04` ist per HTTPS und zweistufiger Anmeldung erreichbar. Die geprüften Frontenddateien stimmen mit dem Repository überein. | Testserver-Verantwortliche | Zugang bestätigt, Backend-Build und Betriebskonfiguration offen |
| OF-07 | Welche Konten, Rollen, Projektzuweisungen und Testdaten stehen bereit? Wie werden Daten isoliert und zurückgesetzt? | Die bereitgestellten Rollen sind erreichbar. Die HR- und Lastprüfungen vom 16.12. nutzten separate synthetische Mitarbeit-Konten. Buchungen wurden nach dem Test entfernt und der Entwurf neutralisiert. | Testserver-Verantwortliche und Auftraggeberschaft | Isolation für den Lauf belegt, Wiederherstellung des gesamten Servers offen |
| OF-08 | Welche Browser, Versionen und Geräte sowie welche Zugänge für Büro, Homeoffice und unterwegs sind verbindlich zu prüfen? | Desktop und mobile Ansicht sowie tatsächlich verfügbare externe Zugangswege dokumentieren; Simulationen gesondert kennzeichnen. | Auftraggeberschaft | Offen |
| OF-09 | Wie werden Fehler gemeldet? | Kritische Befunde innert eines Arbeitstags an die Entwicklung (Projektauftrag 4.2, Vorgehensziel 5). Das M306-Pflichtenheft nennt für hohe Fehler 48 Stunden. Zustellung von PERF-01 und vereinbarten Behebungstermin separat protokollieren. | Auftraggeberschaft und Entwicklung | Meldeweg und Nachweis für PERF-01 offen |
| OF-10 | Welche Schwellen bestimmen die Einführungsempfehlung? | Projektauftrag Systemziel 6. Freigabe ab 95 % bestandenen Muss-Fällen ohne kritische oder hohe offene Fehler. Freigabe unter Auflagen ab 80 %, ohne kritische offene Fehler und mit vereinbartem Termin je hohem offenem Fehler. Bei einem kritischen offenen Fehler, einem hohen ohne Termin oder unter 80 % die Einführung zurückstellen. | Projektteam empfiehlt, Geschäftsleitung entscheidet | Bewertungsregel festgelegt |
| OF-11 | Wie wird die M450-Abgabe eingereicht? | ZIP-Datei und Link zum [GitHub-Repository](https://github.com/NiBiDoGbssg/tempus) in Microsoft Teams. | Projektleitung | Abgabeweg dokumentiert |
| OF-12 | Welches Vollzeit-Wochensoll gilt für dieses Produkt? | 40 h gemäss Tempus F07, entsprechend 20 h bei 50 % und 24 h bei 60 %. Das ältere Projektpflichtenheft M306 nennt 42 h bzw. 21 h bei 50 % als abweichenden Sollwert. | Projektteam | Tempus-Soll für die Auswertung hergeleitet |
| OF-13 | Welches Lastprofil und welche Freigaberegel gelten für die M450-Auswertung? | Für den Kurztest gelten 10 Nutzer und jede Antwort unter 2,0 s. Der Projektauftrag § 4.5.2 grenzt Lasttests mit mehr als zehn Nutzern ausdrücklich aus. Die abweichende M306-Vorgabe von 50 Nutzern und 95 % unter 2,0 s bleibt ungeprüft. Für die Freigabe gilt Systemziel 6. | Projektteam | Auswertungsgrundlage festgelegt |
| OF-14 | Welche HR-Rechte und Statuscodes gelten als Soll? | Für Tempus gelten die Rollen nach F15, F18–F21 und Q02. HR hat die Personalbüro-Funktionen, die übergreifende Projektübersicht ist der Entwicklungsleitung und Administration vorbehalten. Die Tempus-Prüfung verlangt verweigerte Zugriffe, geschützte Daten und unveränderte Buchungen. Der in M306 geforderte HTTP 403 bleibt bei den mit HTTP 400 abgewiesenen Schreibversuchen eine dokumentierte Abweichung. | Projektteam | Produkt-Soll festgelegt, M306-Abweichung belegt |
| OF-15 | Welche Anforderungen und Testfälle zählen für die Quoten? | Die [Arbeitszuordnung](Anforderungsabdeckung.md#auswertung-für-muss-und-hoch) verwendet die Systemziele, M306-Prioritäten und Risiken. Ausgeführte Anforderungen und vollständig bestandene Muss-Fälle haben eigene Nenner. | Projektteam | Zuordnung für die Abgabeauswertung hergeleitet |

## 2. Leistungstest: Prüfsoll

Der Projektauftrag V1.0 nennt unter Systemziel 7 zehn gleichzeitige Benutzer, Ladezeiten unter 2,0 s und keinen Absturz. A2 und A3 führen Nutzerzahl und Zeitgrenze als Projektannahmen. Der Projektauftrag begrenzt den Testumfang auf zehn Nutzer (§ 4.5.2). Der Soll-Ist-Vergleich für das dokumentierte Kurzprofil verwendet jede einzelne Antwortzeit. Die folgenden Annahmen zum Nachtest gelten als Arbeitswerte für das Team. Vor einem weiteren Lastlauf sind Testumgebung und Messkonfiguration festzuhalten.

Für die Entscheidung festzuhalten:

| Parameter | Wert für die Auswertung |
| --- | --- |
| Gleichzeitige aktive Benutzer / Konten | 10 gleichzeitige Benutzer gemäss Projektauftrag, Konten und Aktionen vor dem Lauf erfassen |
| Aktionen und Verteilung | Eine Testbuchung, fünf Monatsübersichten und vier Projektberichte je Runde im abgabebezogenen Kurzprofil |
| Vorlauf, Messdauer und Lastprofil | Aufwärmrunde und fünf Messrunden für die Vergleichsmessung. Ergänzend 2 Minuten Vorlauf und 10 Minuten Messung als Testannahme für einen noch ausstehenden Dauerlauf. |
| Antwortzeitgrenze und Auswertung je Aktion | Jede gemessene Ladezeit unter 2,0 s, je Aktion mindestens Anzahl und Maximum festhalten |
| Fehlerquote, Timeouts und Abbrüche | Kein Absturz gemäss Projektauftrag. Für den Nachtest 0 unerwartete technische Fehler oder Timeouts und 0 Abbrüche als Testannahme. |
| Datenintegrität und Abgleich nach dem Lauf | Anzahl und Minuten der neuen Buchungen mit den Sollwerten vergleichen. Soll sind 0 fehlende, doppelte oder teilweise gespeicherte Buchungen. |
| Messpunkt, Werkzeug/Version und Umgebung | Windows, Python 3.12, vom Aufruf bis zur vollständigen HTTPS-Antwort auf g04. |
| Grundlage und Datum | Auswertung vom 20.12.2026 nach Projektauftrag § 4.1 und § 4.5.2. Zusatzwerte sind Testannahmen. |

Unabhängig von einer Zeitgrenze ist der separate Integritätsfall LAST-01 gemäss Q06 vorgesehen. Messungen ohne bestätigte Kriterien dürfen als Beobachtung berichtet werden, aber nicht als bestandene Leistungsabnahme.

## 3. Entscheidungsprotokoll

Für jede Antwort Frage-ID, Entscheidung und konkrete Werte, entscheidende Person/Rolle, Datum, Quelle bzw. Gespräch und allfällige Auswirkungen auf Testkonzept und Testfälle festhalten. Danach Testfälle und Sollwerte versioniert aktualisieren und offene Widersprüche klären. Ein fehlender Eintrag bedeutet nicht Zustimmung.

| Frage-ID | Entscheidung / Wert | Person / Rolle | Datum und Quelle | Folge für Tests |
| --- | --- | --- | --- | --- |
| OF-01, OF-03, OF-04 | Zehn gleichzeitige Benutzer, Ladezeiten unter 2,0 s, kein Absturz als Testsoll | Projektteam | 16.12.2026, Projektauftrag V1.0, Systemziel 7 und Annahmen A2–A3 | LAST-02 danach auswerten, Freigabe der Umgebung und übrige Messbedingungen offen |
| OF-12 | 40 h als Sollwert für Tempus 1.1.0 | Projektteam | 16.12.2026, Pflichtenheft Tempus 1.1.0 F07 und Statusbericht 08.12. | Abweichung zu 42 h als offene Anforderung festhalten |
| OF-02, OF-05–OF-07 | Kurzprofil, Zugang und Isolation für den Lauf auf `g04` protokolliert | Projektteam | 16.12.2026, [Serverlauf](Testlaeufe/Testlauf-2026-12-16-02.md) | Ein Dauerprofil und ein bestätigter Server-Build bleiben offen. |
| OF-08–OF-09 | Geräteumfang, Meldeweg und Zustellung von PERF-01 ergänzen. | Auftraggeberschaft und Entwicklung | Offen | Offene Nachweise ausweisen. |
| OF-10, OF-12–OF-15 | Kriterien für die M450-Auswertung aus Projektauftrag, Tempus 1.1.0 und M306-Pflichtenheft hergeleitet. | Projektteam, Arbeitsgrundlage der Abgabe | 20.12.2026, Quellen in der [Anforderungsmatrix](Anforderungsabdeckung.md#auswertung-für-muss-und-hoch) | Abweichende M306-Sollwerte und offene Nachweise im Abschlussbericht ausweisen. |
| OF-11 | ZIP-Datei und GitHub-Repository-Link in Microsoft Teams abgeben. | Nicola Bianchini, Projektleitung | 20.12.2026, Rückmeldung zur Abgabe | Abgabeweg in der [Abgabeübersicht](M450-Abgabe.md) festhalten. |

## 4. Verbleibende Entscheidungen

Die Werte für Wochensoll, Kurzlast, Rollenrechte und Muss-/Hoch-Auswertung sind mit Quellen festgehalten. Eine formelle Bestätigung durch die Auftraggeberschaft ist in den Unterlagen nicht belegt. Für PERF-01 fehlen die bestätigte Zuständigkeit, der Meldungsnachweis und ein vereinbarter Behebungstermin. Die Backend-Kennung je Lauf ist in der [Versionsübersicht](Testumgebung-und-Softwarestand.md) nachzuführen. Der [Abschlussbericht](Abschlussbericht.md) zeigt die Auswirkungen auf die Empfehlung.
