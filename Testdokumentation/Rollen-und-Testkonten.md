# Rollen und Testkonten – Tempus

Stand: 26.11.2026 · Status: Testvorbereitung, noch nicht ausgeführt. Grundlage sind das Pflichtenheft Tempus 1.1.0, insbesondere F01, F09–F10, F13–F17, F18–F23 und Q01–Q02, sowie die mitgelieferte Bedienungsanleitung. Diese Übersicht beschreibt Sollrechte und geplante Prüfungen, keine festgestellten Testergebnisse.

## 1. Vorgesehene Konten

| Konto | Geschäftsrolle | Verwendung im Test |
| --- | --- | --- |
| `nora` | Mitarbeit, 100 % | Eigene Buchungen und Zeitkonto; Zugriff auf fremde Daten abweisen |
| `luca` | Mitarbeit, 60 % | Zweite Person für Trennung eigener/fremder Daten und Teilzeitfälle |
| `samira` | Projektleitung | Zugriff auf zugewiesenes Projekt Kundenportal; fremdes Projekt und Personalangaben abgrenzen |
| `mara` | Projektleitung | Zweite Projektleitung für Betrieb & Support und Interne Weiterbildung; Abgrenzung zu Samira prüfen |
| `jonas` | Entwicklungsleitung | Gesamte Projektübersicht, aber keine fremden Personaljournale oder Löhne |
| `hr` | Personalbüro | Fremde Journale, Anträge, Zeitmonate, Stundenlisten und Lohnblätter |
| `admin` | Administration | Konten, Pensen und Projekte verwalten; Projekt- und HR-Funktionen; eigene HR-Vorgänge bearbeiten |

Die Zuordnung entspricht der Bedienungsanleitung für die mitgelieferte Demoausgangsdatenbank. Vor jedem Lauf Konten, Rollen und Projektzuweisungen anhand des tatsächlichen Datenstands überprüfen. Für lokale Demo-Zugänge siehe `Verteilung/LIESMICH.md`; Passwörter und Sitzungscookies nicht in Testprotokollen ablegen. Für den Testserver sind Konten und Zugangsweg noch zu bestätigen. Bekannte Demopasswörter sind laut Anleitung für die HTTPS-Anmeldung gesperrt; benötigte persönliche Zugangsdaten vorab über den vorgesehenen Weg klären.

## 2. Sollrechte nach Geschäftsrolle

Legende: **Ja** = vorgesehen, unter fachlichen Bedingungen; **Nein** = kein Zugriff; **eigene** = nur eigene Daten; **zugewiesen** = nur zugewiesene Projekte. Eine Projektauswahl für eigene Buchungen ist nicht gleichbedeutend mit dem Recht, Projektstunden anderer Personen einzusehen.

| Aktion / Daten | Mitarbeit | Projektleitung | Entwicklungsleitung | HR | Administration |
| --- | --- | --- | --- | --- | --- |
| Eigene Arbeitszeiten erfassen, ändern, löschen und Stempeluhr bedienen | Ja | Ja | Ja | Ja | Ja |
| Eigenes Journal und Zeitkonto lesen; Abwesenheit beantragen und offenen eigenen Antrag zurückziehen | Ja | Ja | Ja | Ja | Ja |
| Fremdes persönliches Journal einschliesslich Abwesenheiten lesen | Nein | Nein | Nein | Ja | Ja |
| Projektstunden mit Beiträgen anderer Personen lesen | Nein | Zugewiesen | Alle Projekte | Nein | Alle Projekte |
| Fremde Abwesenheitsanträge entscheiden / Bewilligung widerrufen | Nein | Nein | Nein | Ja | Ja |
| Eigenen HR-Antrag selbst bewilligen oder ablehnen | Nein | Nein | Nein | Nein; Administration entscheidet | Ja, im Rahmen der administrativen HR-Funktionen |
| Fremde Zeitmonate abschliessen und wieder öffnen | Nein | Nein | Nein | Ja | Ja |
| Eigenen Zeitmonat selbst verwalten | Nein | Nein | Nein | Nein; Administration übernimmt | Ja |
| HR-Stundenliste und Lohnblätter lesen und bearbeiten | Nein | Nein | Nein | Ja | Ja |
| Konten, Pensen, Projekte und Projektleitungen verwalten | Nein | Nein | Nein | Nein | Ja |

Für alle Schreibaktionen gelten zusätzlich die fachlichen Voraussetzungen, beispielsweise offene Monate, gültige Eingaben und zulässige Statuswechsel. Ein fehlgeschlagener Vorgang wegen ungültiger Daten allein beweist nicht, dass eine Rolle keine Berechtigung hat. Die Tabelle begründet sich auf den Geschäftsanforderungen; konkrete Rückgabecodes werden im Testfall gemäss Schnittstellenverhalten erfasst, sofern nicht verbindlich vorgegeben.

## 3. Geplante Rechteprüfungen

Alle Prüfungen verwenden fiktive Daten in einem isolierten bzw. abgestimmten Datenbestand. Fremde Datensätze und IDs vor dem Test eindeutig identifizieren; Soll und Ausgangszustand festhalten. Für negative Schreibtests nachher prüfen, dass der Zielzustand unverändert ist.

| Prüf-ID | Rolle und Aktion | Erwartetes Ergebnis |
| --- | --- | --- |
| ROLE-01 | `nora` liest und bearbeitet eine eigene gültige Buchung im offenen Monat. | Eigener Zugriff ist erlaubt; nach erneutem Abruf stimmt der gespeicherte Wert. |
| ROLE-02 | `nora` versucht, Lucas Journal und Buchung zu lesen bzw. eine fremde Buchung zu ändern oder zu löschen. | Kein fremder Journalinhalt; Änderung und Löschung werden abgewiesen, Lucas Buchung bleibt unverändert. |
| ROLE-03 | `samira` und `mara` rufen unabhängig voneinander Projektberichte ab. | Jede sieht die Stunden und Beiträge ihrer zugewiesenen Projekte, aber keine Berichtsdetails der nicht zugewiesenen Projekte. |
| ROLE-04 | `samira` und `jonas` versuchen, Noras Journal, Absenzgründe und Lohnblatt abzurufen oder zu ändern. | Fremde personenbezogene HR-Daten werden nicht offengelegt; Änderungen bleiben aus. Leitungsrechte allein reichen nicht aus. |
| ROLE-05 | `jonas` ruft den Projektbericht ab. | Alle Projekte und Beteiligten sowie Gesamtsumme sind gemäss F15 sichtbar, einschliesslich Projekten ohne Buchungen. |
| ROLE-06 | `hr` liest Noras Journal, bearbeitet einen geeigneten fremden Antrag und verwaltet einen dafür vorbereiteten fremden Zeitmonat. | Aktionen sind bei erfüllten fachlichen Voraussetzungen erlaubt; Status und Änderung sind nachvollziehbar. |
| ROLE-07 | `hr` versucht, einen eigenen Antrag zu bewilligen und einen eigenen Zeitmonat selbst abzuschliessen. Danach führt `admin` die geeignete Aktion aus. | Eigene Entscheidung und eigener Abschluss durch HR werden abgewiesen und ändern den Zustand nicht; Administration kann die Vorgänge unter fachlichen Voraussetzungen übernehmen. |
| ROLE-08 | `hr` und `admin` lesen bzw. bearbeiten ein vorbereitetes Lohnblatt; `nora` versucht denselben fremden Zugriff. | HR und Administration sind berechtigt; Mitarbeit erhält keine fremden Lohndaten und kann sie nicht ändern. |
| ROLE-09 | `admin` legt ein Testprojekt an bzw. ändert eine Leitungszuordnung; andere Rollen versuchen dieselbe administrative Aktion. | Administration darf die gültige Aktion ausführen; andere Rollen werden abgewiesen, die Zuordnung bleibt bei deren Versuchen unverändert. |
| ROLE-10 | Nicht angemeldeter Zugriff auf geschützte Daten; getrennte Sitzungen der Testrollen. | Geschützte Daten werden ohne gültige Sitzung nicht geliefert; eine Rolle erhält keine Rechte aus einer anderen Sitzung. |

Die Fälle sind Prüfansätze. Vor Ausführung müssen konkrete Voraussetzungen, Testdaten, einzelne Schritte und Nachweise in den Testfällen ergänzt werden. Erlaubte und unzulässige Zugriffe sowohl über die Benutzeroberfläche als auch – soweit technisch möglich – direkt über geschützte API-Aufrufe prüfen: Eine ausgeblendete Schaltfläche allein beweist keinen serverseitigen Schutz. Für die Projektabgrenzung zusätzlich Berichtsinhalt und Summen prüfen; eine erfolgreiche Anfrage an sich ist kein Nachweis dafür, dass nur erlaubte Projekte enthalten sind.

## 4. Offene Punkte

- Testserverkonten, Rollen, tatsächlich zugewiesene Projekte und Reset-Verfahren nach Bereitstellung bestätigen.
- Gewünschte Browser/Geräte und Vorgehen für getrennte Sitzungen festlegen; für jeden Lauf Version und Zugang dokumentieren.
- Für eigene HR-Vorgänge und Lohnblattfälle konkrete, fachlich gültige Ausgangszustände vorbereiten. Offene Fragen zu individuellen Rechten mit der Auftraggeberschaft klären und als Annahme dokumentieren.
- Ergebnisse, Fehlermeldungen und Befunde erst nach dem jeweiligen Testlauf mit Version, Ist-Ergebnis, Status und Belegen protokollieren.
