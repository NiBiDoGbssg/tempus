# Abschlussbericht Softwaretest Tempus

**Projekt 001 · Ina3a / g04 · Version 1.0 · Stand 20. Dezember 2026**

Projektteam: Nicola Bianchini (Projektleitung), Aaron Hellmüller und Nico Reisacher (Tests). Auftraggeber: Riccardo Russo. Testobjekt: Tempus 1.1.0. M450-Abgabe: 20. Dezember 2026, 23:59 Uhr. Projektendtermin gemäss Auftrag: 14. Januar 2027.

## Einführungsempfehlung

**Einführung zurückstellen.** Auf `g04` sind Kernabläufe zur Zeiterfassung und Abrechnung belegt, darunter Rollenrechte, Lohnentwurf und Monatsabschluss in den geprüften Varianten. Der gemischte Lasttest mit zehn Sitzungen verfehlte die Zwei-Sekunden-Grenze auch bei wiederverwendeten Verbindungen. [PERF-01](Fehlerberichte/PERF-01.md) ist als hohe offene Abnahmeabweichung dokumentiert. Ursache und Behebungstermin sind offen.

Gemäss Systemziel 6 schliesst ein hoher offener Fehler ohne Termin auch eine Freigabe unter Auflagen aus. Zeiterfassung und Wiederabruf sind im Büro, im Homeoffice und direkt auf einem Smartphone über Mobilfunk belegt. Die für diese Auswertung hergeleitete Muss-Zuordnung ergibt 9 von 14 vollständig auf g04 bestandene Muss-Fälle (64,3 %). Damit ist auch die Schwelle von 80 % für eine Freigabe unter Auflagen unterschritten. Der Entscheid über die Einführung liegt bei der Geschäftsleitung.

## Umfang und Abdeckung

| Kennzahl | Nachgewiesener Stand |
| --- | --- |
| Produktanforderungen | 29 von 31 Anforderungen haben mindestens einen ausgeführten Teilnachweis (93,5 %). Für Q01 und Q08 fehlt ein gezielter Ergebnisnachweis. Zu Q05 ist der Zugriff auf mehreren Geräten belegt. Der gemeinsame Datenstand über mehrere Geräte bleibt zu prüfen. |
| Benannte Testfälle | 15 Fall-IDs im Testfallkatalog. Varianten und automatisierte Einzeltests zählen hier nicht als zusätzliche Fall-ID. |
| Nachweise auf `g04` | 13 Fall-IDs mit protokollierten Varianten: ZEIT-01/02, ABR-01–03, ABSCHLUSS-01, RECHT-01–03, FEHLER-01, LAST-01/02 und ZUGANG-01. ZUGANG-01 wurde im Büro, im Homeoffice und auf dem Smartphone geprüft. LAST-02 verfehlte das Antwortzeitsoll. |
| Lokale Regression | 4 Berechnungs- und 19 Integrationstests bestanden. Der HTTP-Lauf prüfte zusätzlich Fehleingaben, konkurrierende Buchungen, Last und Wiederherstellung. |

Der Projektauftrag verlangt alle geplanten Muss-Fälle ausgeführt und protokolliert sowie mindestens 90 % der Muss-/Hoch-Anforderungen durch ausgeführte Tests abgedeckt. Für eine Freigabe verlangt er mindestens 95 % bestandene Muss-Fälle ohne offene kritische oder hohe Fehler. Für eine Freigabe unter Auflagen verlangt er mindestens 80 % bestandene Muss-Fälle, keinen offenen kritischen Fehler und für jeden offenen hohen Fehler einen vereinbarten Behebungstermin.

Die [Muss- und Hoch-Auswertung](Anforderungsabdeckung.md#auswertung-für-muss-und-hoch) weist 28 von 29 Anforderungen mit mindestens einem ausgeführten Teilnachweis (96,6 %) aus. Die mindestens 90 % nach Systemziel 4 sind damit auf Basis der dokumentierten Arbeitszuordnung erreicht. Die Quote vollständig auf g04 bestandener Muss-Fälle ist davon getrennt. Die Arbeitszuordnung beruht auf dem Projektauftrag, dem Produktpflichtenheft und der Risikobewertung.

## Ergebnisse und Restrisiken je Risikobereich

| Risiko | Ausgeführter Nachweis | Offen und Auswirkung |
| --- | --- | --- |
| R01 Abrechnung | Teilzeitsaldo und Abwesenheiten auf g04 geprüft. Der Lohnentwurf ergab CHF 225.00 netto. Lokal stimmte die Bilanz bei allen fünf Abwesenheitsarten. | Mehrtägige Abwesenheiten, Wochenplangrenzen und Rundung können weitere Abweichungen zeigen. |
| R02 Rollenrechte | RECHT-01–03 belegen auf `g04` eigene Journale, zugewiesene und übergreifende Projektberichte sowie die Abweisung unerlaubter Lese- und Schreibversuche. | Weitere Rollenvarianten und der Sitzungsschutz bleiben offen. |
| R03 Datenintegrität | ZEIT-01 belegt erneuten Abruf. FEHLER-01 und LAST-01 auf `g04` bestätigen unveränderte Daten bei Fehleingabe und genau eine vollständige Buchung bei zwei konkurrierenden Anfragen. | Weitere Transaktionsfehler und Wiederherstellung des gemeinsamen Serverdatenstands sind offen. |
| R04 Erfassung und Zugang | Im Büro, im Homeoffice und auf dem Smartphone blieben 45 Minuten nach Neuladen gespeichert. Lokal bestanden Doppelstart-Sperre, Verwerfen und Nachtstopp bis zur Tagesgrenze. | Der Testeintrag auf dem Smartphone wurde gelöscht. Folgetag und regulärer Stopp nach einer Minute sind offen. |
| R05 Projektsummen | ZEIT-01 auf `g04`: Die Buchung stieg von 240 auf 300 Minuten. Projekt- und Monatssumme veränderten sich entsprechend. RECHT-02 belegt die Projektberichte. | Projekt ohne Buchungen und weitere Exportvarianten bleiben offen. |
| R06 Fehleingaben | Die Oberfläche erklärte zu lange Pausen und ein Ende vor Beginn. Die Arbeitszeitsumme blieb bei 7:30 h. | Zwei Fehlversuche je weiterer Erfassungsmaske sind noch zu belegen. |
| R07 Last und Stabilität | LAST-02 auf `g04`: 50 von 50 Antworten im ersten gemischten Lauf über zwei Sekunden. Mit wiederverwendeten Verbindungen waren es 10 von 50, maximal 5,02 s. Die gespeicherten Buchungen waren vollständig. | Hohe Abnahmeabweichung [PERF-01](Fehlerberichte/PERF-01.md). Ursache, Behebungstermin und verbindliches Dauerprofil sind offen. |
| R08 Monatsabschluss | ABSCHLUSS-01 auf `g04` belegt die Sperre bei offenem Antrag und falscher Reihenfolge sowie Wiederöffnung und Neuberechnung auf CHF 255.00 netto. | Sperre durch eine laufende Stempeluhr bleibt offen. |
| R09 Bedienung | Formular und Journal funktionierten bei 390 Pixeln Breite. Buchung und Wiederabruf wurden in Chrome auf dem Smartphone über Mobilfunk bestätigt. | Weitere mobile Bedien- und Statusfälle, schmale Ansicht mit Slow 4G und Feedback aller drei Teammitglieder stehen aus. |
| R10 Betrieb und Datenstand | Aaron Hellmüller bestätigte die lokale Wiederherstellung der Demodaten per SHA-256 im [HTTP-Wiederholungslauf](Testlaeufe/Testlauf-2026-12-19-03.md). Das portable Paket startete ohne Administratorrechte und lieferte die Startseite über Loopback. | Server-Reset, Offline-Betrieb, HTTPS auf weiteren Geräten und Migration bleiben offen. |
| R11 Ausgabe und Protokoll | Das lokale Journal zeigte die letzten 50 Aktionen mit Akteur und Zeitpunkt. Die HR-Stundenliste lieferte die nachgerechneten Summen und beachtete die Eintrittsgrenze. | Browseranzeige der HR-Liste, Druck und CSV bleiben offen. |

## Abweichungen und Nacharbeiten

| Befund | Einordnung und Folge |
| --- | --- |
| ZEIT-01 zuerst durch Anmeldeunterbrechung blockiert | Daten bereinigt und Lauf erfolgreich wiederholt. Die Ursache der Unterbrechung ist unbestätigt. Ein reproduzierbarer Produktfehler wurde in diesem Lauf nicht nachgewiesen. |
| LAST-02 verfehlt die Zwei-Sekunden-Grenze | [PERF-01](Fehlerberichte/PERF-01.md) enthält Reproduktion, Auswirkungen und Messwerte. Die zuständige Entwicklungs- oder Serverstelle soll die Ursache eingrenzen und einen Behebungstermin festlegen. |
| Serverstand teilweise bestätigt | Der Serverlauf vom 16.12. verglich die Frontenddateien mit Tempus 1.1.0. Die Browserläufe vom 10.12. bestimmten den Build nicht. Die Bestätigung des Backend-Builds steht aus. |
| Wochensoll in den Unterlagen weicht ab | Für den getesteten Produktstand wurden 40 Wochenstunden gemäss F07 verwendet. Die 42 Stunden im Projektpflichtenheft M306 bleiben als abweichende fachliche Vorgabe dokumentiert. Die 42 Stunden Projektaufwand im Projektauftrag sind eine separate Grösse. |

**Reihenfolge bis zum Projektabschluss.** Die verbleibenden Muss-Varianten auf g04 nach Priorität prüfen und die Quoten mit den neuen Nachweisen aktualisieren. Sobald eine Korrektur für PERF-01 bereitsteht, das gemischte Lastprofil erneut ausführen und die betroffenen Funktionen mit Regressionstests absichern. Ergebnisse in Version 1.1 aufnehmen und die drei Arbeitsjournale bis zum Projektabschluss nachführen.

**Automatisierung.** Die MSTest-Suiten und den isolierten HTTP-Kurzlauf als Regression bei Änderungen an Berechnung, Rollen oder Buchungen beibehalten. Die Fälle liefern wiederholbare Soll-Ist-Vergleiche mit identischen Ausgangsdaten. Browserbedienung, Nutzung aus unterschiedlichen Netzen und die Leistungsabnahme auf der bereitgestellten Umgebung werden als eigene Prüfungen geführt.

## Nachweise und Grundlagen

- Projektauftrag V1.0 vom 21.10.2026, Kapitel 4 und 10. Aufgabenstellung und Bewertungsraster M450, insbesondere Seiten 3–5. Pflichtenheft Tempus 1.1.0, F01–F23 und Q01–Q08.
- [Testkonzept](Testkonzept.md), [Anforderungsabdeckung](Anforderungsabdeckung.md) und [offene Entscheidungen](Offene-Fragen-und-Entscheidungen.md) mit den fachlichen Sollwerten und verbleibenden Lücken.
- Servernachweise [ZEIT-01](Testlaeufe/Testlauf-2026-12-10-01.md), [ABR-01](Testlaeufe/Testlauf-2026-12-10-02.md), [ABR-02](Testlaeufe/Testlauf-2026-12-10-03.md) und [RECHT-02](Testlaeufe/Testlauf-2026-12-10-04.md).
- [Lokale Abschlussnachweise](Testlaeufe/Testlauf-2026-12-16-01.md) und [Serverlauf vom 16.12.](Testlaeufe/Testlauf-2026-12-16-02.md) zu Rollen, Lohnentwurf, Monatsabschluss, Fehleingaben, Datenintegrität und Last.
- [Bürolauf](Testlaeufe/Testlauf-2026-12-18-01.md), [Simulationen](Testlaeufe/Testlauf-2026-12-18-02.md), [Fehleingabe im Browser](Testlaeufe/Testlauf-2026-12-18-03.md) und [Nachweise zum Bewertungsraster](Bewertungsraster-Nachweise.md).
- [Homeoffice-Lauf](Testlaeufe/Testlauf-2026-12-19-01.md) und [Smartphone-Lauf über Mobilfunk](Testlaeufe/Testlauf-2026-12-19-02.md).
- [Regression und Slow-4G-Nachtest vom 18.12.](Testlaeufe/Testlauf-2026-12-18-04.md) auf Stand `b7f9a9b` sowie [Versionsübersicht](Testumgebung-und-Softwarestand.md).
- [Review-Lauf mit HR-Stundenliste und lokalem Paketstart](Testlaeufe/Testlauf-2026-12-18-05.md) und [unabhängige Wiederholung von FEHLER-01 durch Aaron](Testlaeufe/Testlauf-2026-12-19-03.md).
