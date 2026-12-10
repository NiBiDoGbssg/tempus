# Testlauf-Protokoll – Vorlage

Für jeden tatsächlichen Lauf eine Kopie dieser Vorlage mit eindeutiger Lauf-ID erstellen, z. B. `Testlauf-2026-12-01-01.md`. Die Vorlage selbst unverändert lassen. Ein Lauf kann mehrere Fälle umfassen; pro Ausführung eines Falls eine eigene Zeile verwenden. Keine Passwörter, Sitzungscookies oder echten Personendaten eintragen.

## Lauf und Umgebung

| Feld | Eintrag |
| --- | --- |
| Lauf-ID | Auszufüllen |
| Datum/Uhrzeit und Zeitzone | Auszufüllen |
| Ausführende Person | Auszufüllen |
| Umgebung und Zugangsweg | Lokal / Testserver; Adresse bzw. Beschreibung ausfüllen |
| Tempus-Version und Commit/Build bzw. Paketprüfsumme | Auszufüllen; unbekannte Angaben kennzeichnen |
| Betriebssystem und Laufzeit | Auszufüllen |
| Browser, Version, Gerät/Bildschirmbreite | Auszufüllen oder bei reinem API-Test als nicht zutreffend kennzeichnen |
| Datenstand, Ausgangskopie/Prüfsumme und Reset-Verfahren | Auszufüllen |
| Testkonten/Rollen und Projektzuweisungen | Kontonamen/Rollen angeben; keine Zugangsdaten |
| Abweichungen, Einschränkungen und vereinbarte Voraussetzungen | Auszufüllen bzw. keine |

## Ergebnisse je Fall

Verweise auf Fall- und Risiko-IDs sowie die ursprünglichen Schritte und Sollwerte in [Testfaelle.md](../Testfaelle.md). Ist-Ergebnisse konkret angeben; bei komplexen Werten auf einen nachvollziehbaren Beleg verweisen. Alle Zeitwerte und bei Lastmessungen Einheiten und Messzeitraum angeben.

| Fall-ID / Risiko | Rolle / konkrete Daten | Soll | Ist und Beleg | Status | Fehler-ID / Bemerkung |
| --- | --- | --- | --- | --- | --- |
| Auszufüllen | Auszufüllen | Auszufüllen | Auszufüllen | Nicht ausgeführt | Auszufüllen |

**Status:** `Nicht ausgeführt` = noch nicht gestartet; `Bestanden` = alle Sollwerte belegt erfüllt; `Fehlgeschlagen` = mindestens ein Sollwert nicht erfüllt; `Blockiert` = Voraussetzung für aussagekräftige Ausführung fehlt, Grund angeben. Eine unvollständige Prüfung ist nicht bestanden. Ein Retest erhält eine eigene Zeile bzw. einen neuen Lauf mit Verweis auf Fehler-ID und getestete korrigierte Version.

## Zusammenfassung

| Angabe | Ergebnis |
| --- | --- |
| Anzahl geplant / bestanden / fehlgeschlagen / blockiert / nicht ausgeführt | Auszufüllen |
| Offene Fehler und Schweregrade | Auszufüllen bzw. keine |
| Nicht getestete Bereiche und Grund | Auszufüllen bzw. keine |
| Abweichungen und verbleibende Risiken | Auszufüllen bzw. keine |
| Nächste Schritte / zuständige Person | Auszufüllen |

## Für Last- und Parallelitätstests zusätzlich

Vereinbarte Kriterien und Quelle, Anzahl aktiver Benutzer, Aktionen und Verteilung, Lastprofil, Vorlauf und Messdauer, Werkzeug/Version, Messpunkt, Anzahl Messungen, Antwortzeiten einschliesslich vereinbarter Perzentile, Fehler/Timeouts/Abbrüche sowie Datenzustand vor/nach dem Lauf dokumentieren. Fehlende Zustimmung zu Grenzwerten als offen ausweisen; keine Leistungsabnahme daraus ableiten.
