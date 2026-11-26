# Fehlerbericht – Vorlage

Für jede reproduzierbare Abweichung eine Kopie mit eindeutiger Fehler-ID erstellen, z. B. `BUG-001.md`. Die Vorlage selbst unverändert lassen. Keine Passwörter, Sitzungscookies oder echten Personendaten in Text oder Belege aufnehmen.

## Identifikation und Auswirkung

| Feld | Eintrag |
| --- | --- |
| Fehler-ID / kurzer Titel | Auszufüllen |
| Entdeckt am / durch | Datum, Uhrzeit, Zeitzone und Person |
| Zugehöriger Testlauf / Fall / Risiko / Anforderung | Auszufüllen |
| Status | Offen / in Bearbeitung / bereit zum Retest / bestätigt behoben / weiterhin offen |
| Schweregrad und Begründung | Auszufüllen; Einteilung gemäss vereinbartem Verfahren |
| Auswirkung und betroffene Daten/Personen | Auszufüllen, ausschliesslich geeignete Testdaten benennen |
| Häufigkeit / Reproduzierbarkeit | Anzahl erfolgreicher Reproduktionen und Versuche bzw. unbekannt |
| Meldeweg, gemeldet an und Zeitpunkt | Nur tatsächlich erfolgte Meldungen eintragen; andernfalls offen |

## Umgebung und Ausgangslage

| Feld | Eintrag |
| --- | --- |
| Version / Commit oder Build | Auszufüllen |
| Lokal oder Testserver, URL/Zugangsweg | Auszufüllen |
| Betriebssystem, Browser/Version bzw. Werkzeug/Version | Auszufüllen |
| Konto/Rolle, Projekt und Monat | Auszufüllen, keine Zugangsdaten |
| Datenstand, Voraussetzungen und Reset | Auszufüllen |

## Reproduktion

1. Ausgangszustand: auszufüllen.
2. Handlung mit konkreten Eingaben: auszufüllen.
3. Weitere Handlung und Ergebnisstelle: auszufüllen.

**Soll-Ergebnis:** Auszufüllen; bei Berechnungen Einheiten und nachvollziehbaren Rechenweg angeben.

**Ist-Ergebnis:** Auszufüllen; konkrete Werte, Meldungen und Datenzustand angeben.

**Belege:** Auszufüllen; Dateiname/Ort und Zeitpunkt von Screenshot, Log oder Vorher-/Nachher-Vergleich. Zugangsdaten und nicht benötigte Personendaten entfernen.

## Retest und Regression

| Datum / Person | Korrigierte Version / Build | Lauf / Fall | Ist-Ergebnis und Beleg | Ergebnis / Fehlerstatus |
| --- | --- | --- | --- | --- |
| Auszufüllen | Auszufüllen | Auszufüllen | Auszufüllen | Nicht ausgeführt |

Den ursprünglichen Fehlerfall auf der angegebenen Version erneut ausführen und relevante Nachbarfälle prüfen. Nur bei nachgewiesener Behebung als bestätigt behoben markieren; andernfalls Ergebnis und verbleibende Abweichung festhalten.
