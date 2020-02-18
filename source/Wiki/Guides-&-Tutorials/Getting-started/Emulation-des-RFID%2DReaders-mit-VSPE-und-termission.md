# Emulation des RFID-Readers mit VSPE und termission

## Hintergrund
Am Terminal wird für den Ausleih- und Rückgabeprozess die ID des RFID-Chips verwendet welcher im Studentenausweis enthalten ist.
Diese ID wird über den RFID-Reader "RFID-RC522" durch einen Arduino Uno ausgelesen und über die serielle Konsole an den Raspberry Pi geschickt.
Im Raspberry läuft nun unsere App welche über einen "BackgroundWorker" auf Eingaben über die serielle Konsole wartet und diese anschließend an das Front-End weiterleitet und letztendlich den Ausleih- bzw. Rückgabeprozess ermöglicht.

**Problem**: Eine Ausleihe- bzw. Rückgabe ist aktuell NUR durch den "Login" mithilfe eines eingelesenen Werts über die serielle Konsole temporär (aktuell 60 Sekunden) möglich. 
**Lösung 1**: Entweder muss nun ein Entwickler welcher lokal (z.B. auf dem Laptop) an neuen Funktionalitäten arbeiten will ebenfalls einen Arduino Uno mit dem oben erwähnten RFID-Reader an seinen Computer anstecken oder ...

**Lösung 2**: Die Eingabe über die serielle Schnittstelle mit einem geeigneten Programm simulieren.

_==> In diesem Tutorial wird gezeigt wie man **Lösung 2** anwendet_

# benötigte Programme
Wie bereits im "Applikation lokal ausführen" - Guide beschrieben werden folgende Programme zu Simulation benötigt:
1. VSPE (32bit) [[Download](http://www.eterlogic.com/downloads/SetupVSPE_32.zip)]
2. termission [[Download](https://github.com/junian/termission/releases/download/v0.1.7/Termission-v0.1.7.msi)]

Mit "VSPE" wird zunächst ein virtueller COM-Port simuliert und über "termission" können nun Nachrichten über diesem simulierten COM-Port Nachrichten verschickt und von der lokal Laufenden Applikation empfangen werden.