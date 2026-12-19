# FEHLER-01 selbstständig wiederholen

**Für Aaron oder Nico · M450 · Ina3a / g04 · ca. 10–15 Minuten**

Eine Person führt den Test auf ihrem eigenen Rechner durch. Du prüfst, ob Tempus zwei ungültige Eingaben verständlich erklärt und eine vorhandene Buchung dabei erhalten bleibt. Zum Schluss stellst du den ursprünglichen Datenstand wieder her.

**Vor dem Start** kopierst du die Protokollvorlage am Ende in eine neue Datei oder Nachricht. Trage deine Beobachtungen direkt während des Tests ein. Nicola braucht danach nur das ausgefüllte Protokoll.

## 1. Tempus lokal starten

Du brauchst Windows, PowerShell, das .NET 10 SDK, einen Browser und die Projektdateien. Beim ersten Start kann der Download der NuGet-Pakete etwas dauern.

1. Öffne im Explorer den Projektordner mit `Tempus.sln`, `Tempus.Web` und `Demodaten`. Bei einer ZIP-Datei zuerst alles entpacken.
2. Klicke in die Adresszeile, tippe `powershell` und drücke **Enter**.
3. Kopiere den ganzen Block ins Fenster und drücke **Enter**. Er erstellt bei jedem Start eine neue lokale Datenkopie, prüft sie und öffnet Tempus.

```powershell
& {
    $ErrorActionPreference = 'Stop'
    $original = Resolve-Path '.\Demodaten\tempus.sqlite3'
    $ordner = New-Item -ItemType Directory -Path ".\Testdaten\Lauf-$([guid]::NewGuid())" -Force
    $kopie = Join-Path $ordner.FullName 'tempus.sqlite3'
    Copy-Item -LiteralPath $original -Destination $kopie
    $quelle = (Get-FileHash -LiteralPath $original -Algorithm SHA256).Hash
    $start = (Get-FileHash -LiteralPath $kopie -Algorithm SHA256).Hash
    Write-Output "Original  $quelle"
    Write-Output "Kopie     $start"
    if ($start -ne $quelle) { throw 'Kopie weicht vom Original ab.' }
    if ($quelle -ne '02102128CBAA8FF66C06A6CCB0C6441907B4FBCB725721C9085C9F34C70415E0') {
        throw 'Anderer Demo-Datenstand. Bitte Nicola den Wert Original melden.'
    }
    Get-Date -Format 'yyyy-MM-dd HH:mm zzz'
    dotnet --version
    if ((Test-Path '.git') -and (Get-Command git -ErrorAction SilentlyContinue)) {
        git rev-parse --short HEAD
    }
    dotnet run --project .\Tempus.Web --configuration Release -- --DataDir $ordner.FullName --Port 0
}
```

Lass PowerShell offen. Übernimm die beiden Prüfsummen, Zeitpunkt, SDK-Version und ggf. Commit ins Protokoll. Der Block prüft automatisch, ob die Demo-Datei dem vereinbarten Stand entspricht.

Öffnet sich kein Browser, kopiere die im Fenster ausgegebene Adresse `http://127.0.0.1:…` in den Browser. Verwende für diesen Test ausschliesslich diese lokale Adresse.

## 2. Testkonto anlegen

Melde dich als `admin` an. Das lokale Anfangspasswort findest du direkt auf der Anmeldeseite unter **Demozugänge**. Wähle **Verwaltung → Konto anlegen**.

| Feld | Eingabe |
| --- | --- |
| Name | Test Vollzeit |
| Benutzername | `test.vollzeit` |
| Anfangspasswort | Eigenes temporäres Testpasswort mit mindestens 10 Zeichen |
| Rolle | Mitarbeit |
| Eintritt | **23.11.2026** |
| Anfangssaldo | 0 Minuten |
| Sollzeit | Mo–Fr je 480 Minuten, Sa und So je 0 Minuten |

Speichere das Konto. Melde dich ab und mit `test.vollzeit` wieder an. Wähle oben **November 2026 → Arbeitszeiten**. Das Journal soll offen und leer sein. Falls das Konto bereits existiert oder Buchungen vorhanden sind, prüfe, ob du die neue lokale Kopie geöffnet hast.

## 3. Eine korrekte und zwei ungültige Buchungen testen

Wähle für **jede Zeile** erneut **Zeit erfassen**. Setze den Arbeitstag jedes Mal auf **23.11.2026** und das Projekt auf **Kundenportal**. Klicke jeweils auf **Speichern**. Erstelle die Fehlversuche als neue Einträge.

| Versuch | Beginn | Ende | Pause | Erwartetes Ergebnis |
| --- | --- | --- | --- | --- |
| A · gültige Buchung | 08:00 | 12:30 | 30 Min. | Eine Buchung mit 4:00 h netto. Die Arbeitszeit im November beträgt 4:00 h. |
| B · Pause zu lang | 14:00 | 15:00 | 60 Min. | Tempus weist die Eingabe ab und erklärt, dass die Pause kürzer als die erfasste Zeit sein muss. |
| C · Ende vor Beginn | 15:00 | 14:00 | 0 Min. | Tempus weist die Eingabe ab und erklärt, dass das Ende nach dem Beginn liegen muss. |

**Nach jedem Versuch** führst du diese Kontrolle aus, bevor du mit der nächsten Zeile weitermachst.

1. Bei B und C den angezeigten Fehlertext **wörtlich** ins Protokoll übernehmen. Danach das Formular mit **Abbrechen** schliessen, falls es noch offen ist.
2. **F5** drücken und oben erneut **November 2026** wählen. Unter **Arbeitszeiten** die Anzahl Buchungen und die Werte der ursprünglichen Buchung prüfen.
3. Unter **Monatsauswertung → Arbeitszeit** die Monatssumme ablesen. Trage die tatsächlichen Werte ein. Nach B und C soll jeweils nur Buchung A vorhanden sein, mit 4:00 h netto und 4:00 h Monatsarbeitszeit.

## 4. Ausgangszustand wiederherstellen

Melde dich ab. Beende Tempus in PowerShell mit **Strg+C**. Führe im selben Ordner den Block aus Schritt 1 erneut aus. Nutze die neu ausgegebene Adresse. Vergleiche die Prüfsumme der neuen Kopie mit dem ursprünglichen Wert. Melde dich als `admin` an und prüfe, ob **Test Vollzeit** in der Auswahl **Person** fehlt. Trage beides ein. Melde dich ab und beende Tempus mit **Strg+C**.

## 5. Protokoll an Nicola zurückgeben

Ersetze die eckigen Klammern durch deine Ergebnisse. Bei einem Fehler genügen der betroffene Schritt, die tatsächliche Meldung und der letzte prüfbare Stand. Lass Passwörter und Sitzungscookies weg.

```text
M450 / g04 – FEHLER-01 – unabhängige Wiederholung (R03, R06)
Name und Datum, Uhrzeit mit Zeitzone: [...]
Tempus 1.1.0 lokal, Commit oder Bezeichnung des Projektpakets: [...]
Windows-Version, Browser mit Version, .NET SDK: [...]
SHA-256 Original: [...]
SHA-256 erste Kopie vor Start: [...]
Konto test.vollzeit / Mitarbeit – Kundenportal – 23.11.2026

A – 08:00–12:30, Pause 30 Min.
Anzahl Einträge / Netto / Monatsarbeitszeit nach F5: [...]

B – 14:00–15:00, Pause 60 Min.
Sichtbare Meldung: [...]
Anzahl Einträge / Netto / Monatsarbeitszeit nach F5: [...]
Ursprüngliche Buchung unverändert? [...]

C – 15:00–14:00, Pause 0 Min.
Sichtbare Meldung: [...]
Anzahl Einträge / Netto / Monatsarbeitszeit nach F5: [...]
Ursprüngliche Buchung unverändert? [...]

SHA-256 frische Kopie nach Wiederherstellung: [...]
Ist Test Vollzeit nach dem Neustart noch auswählbar? [...]
Gesamtstatus (bestanden / fehlgeschlagen / blockiert): [...]
Abweichungen oder benötigte Hilfe: [...]
```

**Bestanden** gilt, wenn beide Meldungen die Ursache erklären, die ursprüngliche Buchung und die Monatsarbeitszeit erhalten bleiben und die Wiederherstellung gelingt. Bei einer Abweichung wähle **fehlgeschlagen**. Falls eine Voraussetzung fehlt und du den Test deshalb nicht abschliessen kannst, wähle **blockiert** und gib den Grund an.
