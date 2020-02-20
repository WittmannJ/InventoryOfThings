# Systemarchitektur (Grob)

![grafik.png](/.attachments/grafik-adf170e5-c392-4029-aca8-4b785905effc.png =1000x)

### Erklärung

Auf dem Raspberry Pi läuft die Webapplikation welche CRUD-Operationen auf die Datenbank durchführt. An den Raspberry Pi ist sowohl ein QR-Code Scanner als auch ein RFID-Reader angeschlossen. Mit dem QR-Code Scanner können die Guid der Produkte bzw. Container ausgelesen und an den Raspberry geschickt werden, welcher diesen Input für einige Operationen benötigt. Der RFID-Reader wird verwendet um die ID des jeweils verbauten RFID-Chips in einem Studentenausweis auszulesen und ebenfalls an den Raspberry zu schicken. Durch diese gesendete ID werden Rückgabe- und Entleihprozesse ermöglicht.




## Systemarchitektur (Detailliert)

![image.png](/.attachments/image-6b60e6ee-1531-4500-a8b6-5daac9db674e.png)

### Erklärung

Diese Grafik zeigt den oben beschriebenen Aufbau nochmal detaillierter im Hinblick auf Schnittstellen bzw. inwiefern die jeweiligen Komponenten zusammenhängen und wo sich diese befinden. Grob lassen sich diese in folgende Kategorien einteilen:
1. Externe Komponenten (QR-Scanner, RFID-RC522, Arduino Uno)
2. intern - UI (Browser)
3. intern - Dateisystem (SQLite)
4. intern - Docker (Kapselung der gesamten dotnet-Runtime und der ASP.NET Core App)

Im Zentrum steht natürlich die App "Digital Inventory bzw. Inventory of Things" welche im Docker ausgeführt wird un durch einige Schnittstellen mit der Umwelt kommuniziert.
<br></br>
###Zu beachten ist, dass die Applikation:

1. über Docker-Volume Mapping die Datenbank in Form einer ".db"-Datei auf dem Dateisystem des Rasperry Pi speichert (/home/pi/InventoryOfThings/database)
2. über USB-Schnittstelle die Eingabe des Scanners bekommt und mit der Javascript-Library "jquery.scannerdetection.js" [[Link zu Github-Repo](https://github.com/kabachello/jQuery-Scanner-Detection)] und der "Javascript-Interoperability"-Funktionalität des Blazor Frameworks [[Link zur offiziellen Doku](https://docs.microsoft.com/de-de/aspnet/core/blazor/hosting-models?view=aspnetcore-3.1)] diese dynamisch verarbeitet.
3. Über den per USB angeschlossenen Arduino Uno wird der Wert der ID des RFID-Tags eines Studentenausweises zunächst an den Raspberry geschickt. Dieser kann den Wert durch ein explizites USB-Port Mapping in den Docker Container mit der App "Digital Inventory" reinschicken. Die hat nun einen "Background Worker" welcher mithilfe eines "ScopedRfidProcessingService" Input dieser Art entgegennimmt. Im letzten Schritt wird nun dieser Wert an Blazor (Server-Side) geschickt und das UI dementsprechend aktualisiert.

Der Autostart bzw. das automatische Datenbank-Backup wurden in dieser Grafik noch nicht berücksichtigt.

