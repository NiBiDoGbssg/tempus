# Abschlussbericht Softwaretest Tempus

**Projekt 001 · Ina3a / g04 · Version 1.0 · Stand 16. Dezember 2026**

Projektteam: Nicola Bianchini (Projektleitung), Aaron Hellmüller und Nico Reisacher (Tests). Auftraggeber: Riccardo Russo. Testobjekt: Tempus 1.1.0. M450-Abgabe: 20. Dezember 2026, 23:59 Uhr. Projektendtermin gemäss Auftrag: 14. Januar 2027.

## Einführungsempfehlung

**Nein, Einführung zum Berichtsstand zurückstellen.** Die Kernabläufe zur Zeiterfassung und Monatsabrechnung sind in den dokumentierten Varianten auf `g04` belegt. Für eine Einführung fehlen insbesondere die vollständigen Rechteprüfungen in der bereitgestellten Umgebung, der schreibende HR-Ablauf mit Lohnblatt und Monatsabschluss sowie der Lastnachweis und die drei vorgesehenen Nutzungssituationen. Das Team konnte die vorgeschriebenen Abdeckungs- und Freigabeschwellen anhand der vorliegenden Nachweise nicht bestätigen.

Die Empfehlung beruht auf fehlenden Abnahmenachweisen. In den vorliegenden Protokollen ist kein offener kritischer oder hoher Produktfehler bestätigt. Die Protokolle belegen ausgewählte Prüfungen. Eine vollständige Einstufung aller möglichen Produktfehler lässt sich daraus nicht ableiten. Der Entscheid über die Einführung liegt bei der Geschäftsleitung.

## Umfang und Abdeckung

| Kennzahl | Nachgewiesener Stand |
| --- | --- |
| Produktanforderungen | 31 Anforderungen in der Matrix, davon 23 funktionale und 8 Qualitätsanforderungen. |
| Benannte Testfälle | 14 Fall-IDs im Testfallkatalog. Varianten und automatisierte Einzeltests zählen hier nicht als zusätzliche Fall-ID. |
| Nachweise auf `g04` | 4 Fall-IDs mit dokumentierten Prüfergebnissen: ZEIT-01, ABR-01, ABR-02 und RECHT-02. Bei RECHT-02 betrifft der Servernachweis Projektberichte und Lesezugriffe. Die ABR-03-Vorprüfung ohne schreibenden Ablauf ist nicht mitgezählt. |
| Lokale Regression | 4 Berechnungs- und 12 Integrationstests bestanden. Der zusätzliche lokale HTTP-Lauf umfasst Fehleingaben, konkurrierende Buchungen, Mehrbenutzerbetrieb und die Wiederherstellung der Testdaten. |

Der Projektauftrag verlangt alle geplanten Muss-Fälle ausgeführt und protokolliert sowie mindestens 90 % der Muss-/Hoch-Anforderungen durch ausgeführte Tests abgedeckt. Für eine Freigabe verlangt er mindestens 95 % bestandene Muss-Fälle ohne offene kritische oder hohe Fehler. Für eine Freigabe unter Auflagen verlangt er mindestens 80 % bestandene Muss-Fälle, keinen offenen kritischen Fehler und für jeden offenen hohen Fehler einen vereinbarten Behebungstermin.

Die vorliegende Anforderungsmatrix weist F01–F23 und Q01–Q08 aus. Eine vollständige, verbindliche Zuordnung der einzelnen Anforderungen und Fälle zu Muss/Hoch bzw. Muss ist in den verfügbaren Unterlagen nicht ausgewiesen. Die Prioritäten P0–P2 steuern die Testreihenfolge. Damit ist die 90-%-Anforderungsabdeckung ebenso wenig belegbar wie die 80-%- oder 95-%-Bestehensquote. Die vier Fall-IDs mit Servernachweisen und die 16 lokalen Einzeltests sind keine Muss-Quote.

## Ergebnisse und Restrisiken je Risikobereich

| Risiko | Ausgeführter Nachweis | Offen und Auswirkung |
| --- | --- | --- |
| R01 Abrechnung | ABR-01 und ABR-02 auf `g04`. Gleitzeit bei Teilzeit sowie Monatswerte für Ferien und Gleitzeitabbau stimmen. Lokaler Stundenlohnfall ABR-03 ergibt CHF 225.00. | Schreibender Lohnablauf auf `g04`, zusätzliche Abwesenheitsarten, Wochenplangrenzen und Rundungsvarianten fehlen. Falsche Abrechnung ausserhalb der geprüften Fälle bleibt möglich. |
| R02 Rollenrechte | RECHT-02 auf `g04`: zugewiesene oder übergreifende Projektberichte, verweigerter Zugriff auf fremde Journale und Lohnblätter. RECHT-01 bis RECHT-03 lokal: getrennte Lese- und Schreibprüfungen. | Zusätzliche Rollenvarianten, Schreibprüfungen und Sitzungsschutz auf `g04` fehlen. Der Schutz ist für die geprüften Aktionen belegt. |
| R03 Datenintegrität | ZEIT-01 auf `g04` mit erneutem Abruf und bereinigtem Ausgangsstand. FEHLER-01 und LAST-01 lokal: unveränderte Daten bei Fehleingabe und genau eine vollständige Buchung bei Konflikt. | Gleichzeitige Änderungen auf `g04`, weitere Transaktionsfehler und Wiederherstellung auf dem Server bleiben offen. |
| R04 Erfassung und Zugang | ZEIT-01 auf `g04`: erfassen, korrigieren, erneut lesen und löschen. | Büro, Homeoffice und unterwegs wurden nicht separat belegt. Stempeluhr und Aufteilung über Mitternacht bleiben offen. |
| R05 Projektsummen | ZEIT-01 auf `g04`: Die Buchung stieg von 240 auf 300 Minuten. Projekt- und Monatssumme veränderten sich entsprechend. RECHT-02 belegt die Projektberichte. | Projekt ohne Buchungen und weitere Exportvarianten bleiben offen. |
| R06 Fehleingaben | FEHLER-01 lokal per HTTP: zwei Fehleingaben mit verständlichem Fehlertext. Der vorhandene Eintrag von 240 Minuten und die Summe blieben unverändert. | Browserdarstellung, weitere Erfassungsmasken und Lauf auf `g04` sind offen. |
| R07 Last und Stabilität | LAST-02 lokal: 10 gleichzeitige Konten, 60 Anfragen mit erwarteten HTTP-Status. Höchstwerte je Aktion im protokollierten Lauf 11,9 bis 18,0 ms. Datenabgleich ohne Abweichung, kein Absturz. | Die Messung belegt den lokalen HTTP-Kurzlauf. Für `g04` sind ein freigegebener Datenstand und ein abgestimmtes Profil nötig. Browser- und Netzladezeiten sind offen. |
| R08 Monatsabschluss | ABSCHLUSS-01 lokal: offener Antrag sperrt Abschluss. Zeitmonat und definitives Lohnblatt wurden kontrolliert wieder geöffnet, danach war eine Korrektur möglich. | Schreibende Serverprüfungen, Abschlussreihenfolge und Sperre durch laufende Stempeluhr sind offen. |
| R09 Bedienung | Browser wurde bei mehreren fachlichen Läufen auf `g04` verwendet. Der lokale HTTP-Lauf belegt die Texte zweier Fehlermeldungen. | Schmale Ansicht und systematisches Bedienfeedback der zwei Tester und der Projektleitung sind offen. |
| R10 Betrieb und Datenstand | Lokale Demodatenkopie erfolgreich neu erstellt. Prüfsumme entsprach dem Original, und der Ausgangsstand enthielt keine Lasttestkonten. | Wiederholung durch ein anderes Teammitglied, Server-Reset, Offline-Betrieb, HTTPS auf weiteren Geräten und Migration bleiben offen. |
| R11 Ausgabe und Protokoll | Summen in Browser und Projektbericht geprüft. | CSV, Druck, Stundenliste und Änderungsprotokoll wurden nicht eigenständig nachgewiesen. |

## Abweichungen und Nacharbeiten

| Befund | Einordnung und Folge |
| --- | --- |
| ZEIT-01 zuerst durch Anmeldeunterbrechung blockiert | Daten bereinigt und Lauf erfolgreich wiederholt. Die Ursache der Unterbrechung ist unbestätigt. Ein reproduzierbarer Produktfehler wurde in diesem Lauf nicht nachgewiesen. |
| ABR-03 sowie Abschluss/Wiederöffnung auf `g04` blockiert | Für schreibende HR-Tests fehlt ein isolierter, wiederherstellbarer Datenstand. Der Lohnfall und der Monatsabschluss bestehen lokal. Risiko für die Abrechnung bleibt bis zum Servernachweis offen. |
| Wochensoll in den Unterlagen weicht ab | Für den getesteten Produktstand wurden 40 Wochenstunden gemäss F07 verwendet. Die Abweichung zu 42 Stunden im Projektpflichtenheft bleibt fachlich offen. Die 42 Stunden Projektaufwand im Projektauftrag sind eine separate Grösse. |

**Reihenfolge bis zum Projektabschluss.** Zuerst die noch offenen Rollen-, Lohn- und Abschlussprüfungen auf einem isolierten Datenstand nachweisen. Danach Last, Browser und die drei Nutzungssituationen auf der vorgesehenen Umgebung prüfen. Eine andere Person soll einen Test samt Wiederherstellung von der Anleitung aus wiederholen. Anschliessend Muss-/Hoch-Zuordnung und Quoten nachführen. Bereitgestellte Korrekturen mit Retest und Regression belegen. Einen bestätigten kritischen Fehler gemäss Projektauftrag innerhalb eines Arbeitstags melden. Zum Stichtag lagen keine dokumentierten Fehlerkorrekturen für einen solchen Retest vor.

**Automatisierung.** Die MSTest-Suiten und den isolierten HTTP-Kurzlauf als Regression bei Änderungen an Berechnung, Rollen oder Buchungen beibehalten. Die Fälle liefern wiederholbare Soll-Ist-Vergleiche mit identischen Ausgangsdaten. Browserbedienung, Nutzung aus unterschiedlichen Netzen und die Leistungsabnahme auf der bereitgestellten Umgebung werden als eigene Prüfungen geführt.

## Nachweise und Grundlagen

- Projektauftrag V1.0 vom 21.10.2026, Kapitel 4 und 10. Aufgabenstellung und Bewertungsraster M450, insbesondere Seiten 3–5. Pflichtenheft Tempus 1.1.0, F01–F23 und Q01–Q08.
- [Testkonzept](Testkonzept.md), [Anforderungsabdeckung](Anforderungsabdeckung.md) und [offene Entscheidungen](Offene-Fragen-und-Entscheidungen.md) mit den fachlichen Sollwerten und verbleibenden Lücken.
- Servernachweise [ZEIT-01](Testlaeufe/Testlauf-2026-12-10-01.md), [ABR-01](Testlaeufe/Testlauf-2026-12-10-02.md), [ABR-02](Testlaeufe/Testlauf-2026-12-10-03.md) und [RECHT-02](Testlaeufe/Testlauf-2026-12-10-04.md).
- [ABR-03](Testlaeufe/Testlauf-2026-12-10-05.md) mit der blockierten Serverprüfung und [lokale Abschlussnachweise](Testlaeufe/Testlauf-2026-12-16-01.md) zu Rollen, Fehleingaben, Last, Wiederherstellung und Monatsabschluss.
