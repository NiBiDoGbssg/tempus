# Ausführung und Wiederherstellung – Tempus

Stand 18.12.2026. Für die unabhängige Wiederholung steht die [Kurzanleitung mit Protokollvorlage](Wiederholung-FEHLER-01.md) bereit.

## 1. Voraussetzungen

- Windows mit .NET 10 SDK, beschreibbarer Ordner und bei erstmaliger Paketwiederherstellung gegebenenfalls NuGet-Zugriff. PowerShell im Projektstamm mit `Tempus.sln` öffnen. Ein geliefertes Archiv vorher vollständig entpacken.
- Ausgangsdatei `Demodaten\tempus.sqlite3` vorhanden; diese Datei bleibt unverändert. Pro unabhängigem Lauf einen **neuen**, noch nicht vorhandenen Datenordner verwenden. Vorhandene Ordner oder Datenbanken nicht überschreiben.
- Einen freien lokalen Port wählen; die Beispiele verwenden 5184. Bei belegtem Port einen anderen wählen und in der URL ersetzen. Datum/Uhrzeit und Zeitzone des Rechners festhalten: Sie beeinflussen tages- und monatsbezogene Werte.
- Für jeden Testfall Voraussetzungen, Rolle, Daten und erwartete Ergebnisse vorab lesen. Für Tests mit zusätzlichen Testpersonen die Konten gemäss [Testdaten](Testdaten.md) über die Administration anlegen. Passwörter und Sitzungscookies nicht protokollieren.

## 2. Neuen Ausgangsstand erstellen

1. Sicherstellen, dass der für diesen Lauf gewählte Ordner **nicht existiert**. Im Beispiel `Testlauf-01`; für jeden weiteren Lauf einen anderen Namen verwenden. Eine noch laufende Anwendung, die den betreffenden Arbeitsordner verwendet, zuerst beenden.
2. Ausgangsdatei prüfen und neuen Ordner erstellen:

```powershell
Get-FileHash -LiteralPath .\Demodaten\tempus.sqlite3 -Algorithm SHA256
if (Test-Path -LiteralPath .\Testlauf-01) { throw 'Testlauf-01 existiert bereits. Einen neuen Ordnernamen wählen.' }
New-Item -ItemType Directory -Path .\Testlauf-01 -ErrorAction Stop
Copy-Item -LiteralPath .\Demodaten\tempus.sqlite3 -Destination .\Testlauf-01\tempus.sqlite3 -ErrorAction Stop
Get-FileHash -LiteralPath .\Testlauf-01\tempus.sqlite3 -Algorithm SHA256
```

3. Vor dem ersten Start müssen die beiden SHA-256-Werte übereinstimmen. Für die am 26.11. geprüfte Ausgangsdatei lautet er `02102128CBAA8FF66C06A6CCB0C6441907B4FBCB725721C9085C9F34C70415E0`. Bei abweichendem Wert nicht blind fortfahren: Datenstand und Quelle klären und dokumentieren. Nach dem Start kann die Arbeitskopie durch die Anwendung verändert werden; dann ist eine Übereinstimmung nicht mehr vorauszusetzen.
4. Ordnername, Prüfsumme, Zeitpunkt und verwendete Softwareversion im Laufprotokoll festhalten. Den Ordner `Testlauf-01` für diesen Lauf beibehalten.

## 3. Anwendung starten und Test ausführen

Im selben Projektordner:

```powershell
$testdatenPfad = (Resolve-Path -LiteralPath .\Testlauf-01).Path
dotnet run --project .\Tempus.Web -- --Port 5184 --DataDir $testdatenPfad --NoBrowser true
```

Das Terminal offen lassen und `http://127.0.0.1:5184` im Browser öffnen. Als vorgesehenes Testkonto anmelden; Zugangsdaten stehen für den lokalen Demoausgangsstand in `Verteilung/LIESMICH.md`. Für HTTPS sind bekannte Demopasswörter laut Anleitung gesperrt.

1. Version/Commit, Lauf-ID, Datum/Uhrzeit, URL, Port, Datenordner, Browser/Version, Konto/Rolle und den Ausgangszustand festhalten.
2. Fall aus [Testfaelle.md](Testfaelle.md) auswählen. Voraussetzungen prüfen; fehlen sie, als **blockiert** mit Grund erfassen.
3. Schritte in der beschriebenen Reihenfolge durchführen. Tatsächliche Werte, verständliche Fehlermeldungen und notwendige Vorher-/Nachher-Zustände dokumentieren.
4. Alle Sollwerte vergleichen. Status je Fall: **bestanden**, **fehlgeschlagen**, **blockiert** oder **nicht ausgeführt**. Bei Abweichung reproduzierbare Fehlerbeschreibung und Belege erfassen. Keine Ergebnisse oder Screenshots erfinden.
5. Nach dem Lauf im Terminal Strg+C drücken und warten, bis der Prozess beendet ist. Erst danach Datenordner sichern oder kopieren.

## 4. Ausgangslage wiederherstellen

Für einen neuen unabhängigen Test die Anwendung beenden und Abschnitt 2 mit einem **neuen Ordnernamen**, z. B. `Testlauf-02`, wiederholen. Neue Kopie vor dem Start per SHA-256 mit dem unveränderten Original vergleichen und Abschnitt 3 mit dem neuen Datenpfad ausführen. Zusätzliche Testkonten und Buchungen müssen auf der frischen Kopie gemäss Testdaten neu angelegt werden. Den alten Laufordner als Nachweis/Sicherung aufbewahren; er wird durch die Wiederherstellung nicht überschrieben.

Wenn ein Test mehrere zusammenhängende Schritte benötigt, denselben Arbeitsstand innerhalb dieses Falls beibehalten. Für die nächste unabhängige Prüfung wieder eine frische Kopie verwenden. Das Startskript `Start-Entwicklung.cmd` kann ebenfalls eine Arbeitskopie im Ordner `Daten` anlegen; es verwendet eine bereits vorhandene Datenbank weiter und stellt daher **nicht automatisch vor jedem Lauf** den Ausgangsstand wieder her.

## 5. Testserver und abweichende Umgebungen

Für g04 die [Testumgebung](Testumgebung-und-Softwarestand.md) und die Voraussetzungen des gewählten Falls kontrollieren. Nur eigene Testdaten bereinigen. Simulationen ausdrücklich kennzeichnen. Fehlende Voraussetzungen als Blockierung protokollieren.

## 6. Bisheriger lokaler Kurztest dieser Anleitung

Am 26.11.2026 wurde eine separate Kopie der Demo-Datenbank in einem neuen temporären Ordner angelegt; deren SHA-256 entsprach vor dem Start der oben genannten Ausgangsdatei. Die Anwendung wurde lokal auf Port 5197 mit diesem Datenordner gestartet. Startseite: HTTP 200; Demoanmeldung `nora`: HTTP 204; Zustandsabfrage: `nora`, Anfangssaldo 90 Minuten und 18 November-Buchungen. Danach wurde der Prozess beendet. Diese technische Stichprobe bestätigt Kopie, Start und lesenden Zugriff auf diesen lokalen Stand; sie belegt weder eine vollständige Wiederherstellung nach veränderten Daten noch Browser-, Fach-, Rechte- oder Serverprüfungen. Der komplette Reset-Ablauf und die Testfälle sind weiterhin separat auszuführen und zu protokollieren.

## 7. Unabhängige Wiederholung und reale Einsatzorte

Die [Anleitung für FEHLER-01](Wiederholung-FEHLER-01.md) beschreibt die Durchführung durch ein weiteres Teammitglied mit Prüfsummen, beiden Fehlerfällen und Wiederherstellung.

Für ZUGANG-01 die Zeiterfassung in jeder tatsächlichen Umgebung ausführen: Büro, Homeoffice und unterwegs. Je Durchgang Datum, Situation, Gerät, Browser, Netztyp, Anmeldung, validen Testeintrag und erneuten Abruf mit Soll- und Ist-Minuten notieren. Den eigenen Testeintrag anschliessend entfernen und den Ausgangswert erneut kontrollieren. Auf einem kleinen Bildschirm zusätzlich Navigation und Eingabemaske prüfen. Ein HTTPS-Lauf aus einer einzelnen Umgebung kann als solcher protokolliert werden, liefert aber keinen Nachweis für die beiden übrigen Situationen.
