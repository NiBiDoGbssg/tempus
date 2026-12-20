# PERF-01 · Antwortzeit unter gleichzeitiger Nutzung überschreitet 2 Sekunden

**Status:** offen · **Schweregrad:** hoch als Abnahmeabweichung · **Behebungspriorität:** hoch. Zuständige Entwicklungs- oder Serverstelle, Meldungsdatum und vereinbarter Behebungstermin sind in den verfügbaren Unterlagen nicht belegt. Der technische Verursacher ist nicht bestätigt.

**Bezug:** Projektauftrag V1.0, Systemziel 7, Risiko R07, Test LAST-02. Beobachtet am 16.12.2026 auf Tempus `g04` über HTTPS. Schreibdaten lagen auf einem separaten, synthetischen Mitarbeit-Konto.

## Reproduktion und Ergebnis

1. Zehn getrennte Tempus-Sitzungen auf dem Testserver bereitstellen. Ein Konto mit leerem Buchungsintervall gezielt für die Schreibprüfung verwenden. Lesen und Schreiben jeweils vorwärmen.
2. Pro Runde gleichzeitig eine Arbeitszeitbuchung speichern, fünf Monatsübersichten und vier Projektberichte abrufen. Fünf Runden mit kurzem Abstand ausführen. Die HTTP-Zeit bis zur vollständigen Antwort, technische Fehler und den neuen gespeicherten Zustand festhalten.
3. Jede gemessene Antwortzeit mit dem Soll unter 2’000 ms vergleichen. Gespeicherte Buchungen und Zeiten vor und nach dem Lauf abgleichen.

**Soll:** Jede erfasste Ladezeit liegt unter 2’000 ms. Der Dienst bleibt erreichbar und alle fünf gültigen Buchungen werden vollständig gespeichert.

**Ist:** Im ersten Lauf lagen alle 50 Anfragen über der Grenze, der Höchstwert war 4’958,4 ms. Im gemischten Kontrolllauf mit wiederverwendeten HTTPS-Verbindungen lagen 10 von 50 Anfragen über der Grenze, der Höchstwert war 5’019,4 ms. Die Anfragen hatten die erwarteten Statuscodes. Beim ersten Lauf blieben alle fünf Buchungen mit zusammen 300 Minuten vollständig gespeichert. Ein Absturz wurde nicht beobachtet. [Serverprotokoll und Messwerte](../Testlaeufe/Testlauf-2026-12-16-02.md)

## Nächste Prüfung

Die Zeitmessung umfasst die Strecke vom Testclient bis zur vollständigen HTTP-Antwort. Die langsamste Komponente ist unbekannt. Die Entwicklungs- oder Serververantwortlichen können Clientmessung, vorgeschaltete Anmeldung, Proxy und Anwendungsprotokolle für denselben Zeitraum vergleichen. Nach einer Korrektur dasselbe gemischte Profil mit zehn aktiven Sitzungen erneut ausführen. Jede vollständige Antwort mit der Grenze unter 2’000 ms vergleichen. Unerwartete technische Fehler, Abbrüche und Datenabweichungen separat erfassen und die Ergebnisse den Einzel- und Lesemessungen gegenüberstellen. Zusätzlich die fünf Buchungen und die Monatssummen auf Datenintegrität prüfen.
