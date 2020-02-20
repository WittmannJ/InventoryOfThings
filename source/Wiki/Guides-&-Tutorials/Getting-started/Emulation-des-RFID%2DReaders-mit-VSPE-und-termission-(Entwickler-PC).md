# 8 Emulation des RFID-Readers mit VSPE und termission

## Hintergrund
Am Terminal wird für den Ausleih- und Rückgabeprozess die ID des RFID-Chips verwendet welcher im Studentenausweis enthalten ist.
Diese ID wird über den RFID-Reader "RFID-RC522" durch einen Arduino Uno ausgelesen und über die serielle Konsole an den Raspberry Pi geschickt.
Im Raspberry läuft nun unsere App welche über einen "BackgroundWorker" auf Eingaben über die serielle Konsole wartet und diese anschließend an das Front-End weiterleitet und letztendlich den Ausleih- bzw. Rückgabeprozess ermöglicht.

**Problem**: Eine Ausleihe- bzw. Rückgabe ist aktuell NUR durch den "Login" mithilfe eines eingelesenen Werts über die serielle Konsole temporär (aktuell 60 Sekunden) möglich. 

**Lösung 1**: Entweder muss nun ein Entwickler welcher lokal (z.B. auf dem Laptop) an neuen Funktionalitäten arbeiten will ebenfalls einen Arduino Uno mit dem oben erwähnten RFID-Reader an seinen Computer anstecken oder ...

**Lösung 2**: Die Eingabe über die serielle Schnittstelle mit einem geeigneten Programm simulieren.

_==> In diesem Tutorial wird gezeigt wie man **Lösung 2** anwendet_

## benötigte Programme
Wie bereits im "Applikation lokal ausführen" - Guide beschrieben werden folgende Programme zu Simulation benötigt:
1. VSPE (32bit) [[Download](http://www.eterlogic.com/downloads/SetupVSPE_32.zip)]
2. termission [[Download](https://github.com/junian/termission/releases/download/v0.1.7/Termission-v0.1.7.msi)]

Mit "VSPE" wird zunächst ein virtueller COM-Port simuliert und über "termission" können nun Nachrichten über diesem simulierten COM-Port Nachrichten verschickt und von der lokal laufenden Applikation empfangen werden.

## Einstellungsmöglichkeiten auf Seiten der App

Bei der Kommunikation zwischen dem RFID-Reader in physischer (hier; Arduino Uno) oder virtueller Form (hier; VSPE + termission) ist es von großer Bedeutung den Inhalt der Dateien "appsettings.json" [[Link](https://dev.azure.com/master-if/_git/Studienprojekt%20Master%20WIF?path=%2Fsource%2FCode%2FInventoryOfThings%2FInventoryOfThings%2Fappsettings.json&version=GBdevelopment&_a=contents)] und "appsettings.Development.json" [[Link](https://dev.azure.com/master-if/_git/Studienprojekt%20Master%20WIF?path=%2Fsource%2FCode%2FInventoryOfThings%2FInventoryOfThings%2Fappsettings.Development.json&version=GBdevelopment&_a=contents)] im Projekt "InventoryOfThings" zu werfen.
  
Hier ein Beispiel wie die "appsettings.Development.json" - Datei des "development"-Branch am 18.02.2020 ausgesehen hat:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Debug",
      "System": "Information",
      "Microsoft":  "Information"
    }
  },
  "AllowedHosts": "*",
  "ConnectionString": {
    "InventoryOfThings": "..."
  },
  "SwaggerOptions": {
    "JsonRoute": "swagger/{documentName}/swagger.json",
    "Description": "Our API",
    "UIEndpoint": "v1/swagger.json"
  },
  "Rfid": {
    "Port": "COM5",
    "Baudrate": "9600"
  }
}
```
_Diese Datei enthält u.a. die verfügbaren Kommunikations-Einstellungen für die serielle Schnittstelle der .NET Core App._

**Anmerkung:** Bei der lokalen Entwicklung wird die "appsettings.Development.json"- und auf dem Raspberry Pi im Docker-Container die "appsettings.json" - Datei als Konfigurationsdatei verwendet. Bedeutet nur Änderungen welche in der "appsettings.Development.json"-Datei gemacht werden treten bei der lokalen Entwicklung (z.B. auf dem Laptop) in Kraft.

**Wichtig:** Von diesen beiden Dateien ist für die Kommunikation mit der seriellen Schnittstelle nur die Sektion **"Rfid"** und die Werte von **"Port"** und **"Baudrate"** relevant.


|Name|Erklärung  |
|--|--|
|Port|hier wird der COM-Port angeben an welchen entweder der Arduino Uno angesteckt ist oder der Name des COM-Ports welcher simuliert wird  |
|Baudrate| Angabe der verwendeten Baudrate: muss **9600** sein, falls mit dem Emulator gearbeitet wird wohingegen es beim Arduino Uno egal ist solange die gleiche Baudrate wie im Code vom Arduino verwendet wird (**Empfohlen:** 115200) |

## Einrichtung und Verwendung von VSPE und termission

**WICHTIG!:** alle folgenden Schritte müssen durchgeführt werden, **BEVOR** die .NET Core Applikation gestartet wird, da beim Start der Applikation geprüft wird ob der in der "appsettings.Development.json" angegebene COM-Port auch tatsächlich auf dem Computer vorhanden ist.

### Schritt 1: Erstellung eines virtuellen COM-Ports mit VSPE
1. **VSPE starten** _(Warnmeldungen wegen 64-Bit Version ignorieren, da wir die 32-Bit Version von VSPE verwenden welche nach Angaben des Herstellers komplett kostenlos verwendet werden kann [[Kann hier nachgelesen werden](http://www.eterlogic.com/Products.VSPE.html)])_
2. Im Reiter "Device" auf "Create" klicken.

![image.png](/.attachments/image-5a820cd4-c934-42c7-840e-a10701e5fc8b.png =500x)

3. Im folgenden Pop-Up beim Dropdown "Device type" den Wert **"Connector"** auswählen und auf "Weiter klicken"

![image.png](/.attachments/image-92779cb8-fce6-43c8-a937-33f153554f13.png =500x)

4. Im nächsten Fenster beim Dropdown "Virtual serial port" den gewünschten COM-Port einstellen _(muss übereinstimmen mit dem Wert für "Port" in der appsettings.Development.json)_ der Standard- bzw. empfohlene Wert ist **"COM5"**. Außerdem muss die Checkbox **"Emulate baud rate (optional)**" angekreuzt sein. Anschließend einfach auf **"Fertig stellen"** klicken.

![image.png](/.attachments/image-724f4714-2d66-437a-924a-0eed22f4d190.png =500x)

5. Nun sind die erforderlichen Einstellungen in VSPE abgeschlossen. Jetzt kann der simulierte COM-Port verwendet werden um mit termission Nachrichten über diesen zu versenden. 

**Nun kann die .NET Core App gestartet werden!**

### Schritt 2: Nachrichten über den virtuellen COM-Port mit Termission verschicken

1. Termission starten
2. Auf "Refresh" klicken und im Dropdown den zuvor mit **VSPE** erstellen COM-Port auswählen (hier; **COM5**)

![image.png](/.attachments/image-3e8a91c6-a489-44ef-86f6-955b6e67d820.png =500x)

3. Den "Radio-Button" namens **"String"** auswählen und die Checkbox **"LF | 0x0A"** ankreuzen und auf **"Run"** klicken

![image.png](/.attachments/image-2e4f189d-4cbb-4829-a961-36cbe5fa0a7c.png =500x)

4. Anschließend kann im Eingabefeld Werte eingegeben werden (müssen vom **Typ uint32** und zwischen **1** und **4294967295** sein

   _Anmerkung: Je höher der gesendete Wert, desto Wahrscheinlicher dass die Applikation diesen auch empfängt_

5. Beispiel: "Applikation welche bis jetzt keinen Wert über den COM-Port COM5 erhalten hat

![image.png](/.attachments/image-7d0804e2-92c5-4a0e-865d-4c6d9fae1d3e.png)

6. Beispiel: "Applikation welche den Wert 4294967295 über den COM-Port COM5 erhalten hat

![image.png](/.attachments/image-2d9677da-8d0b-4a7c-a262-106f89fc3877.png)

**Hinweis:** Die Verwendung eines simulierten COM-Ports ist nicht so stabil wie das Verwenden eines pyhsischen RFID-Readers. Das kann in seltenen Fällen dazu führen, dass hin und wieder mit Termission gesendete Nachrichten nicht ankommen. In diesem Fall einfach die Nachricht nochmal senden.

7. Fertig! Weitere Punkte gibt es zur Simulation des RFID-Scanners gibt es nicht zu beachten.


# [<<< Zurück zu Getting Started](https://dev.azure.com/master-if/Studienprojekt%20Master%20WIF/_wiki/wikis/Wiki%20von%20Digital%20Inventory/136/Getting-started)














