# Systemarchitektur (Grob)

![grafik.png](/.attachments/grafik-adf170e5-c392-4029-aca8-4b785905effc.png =1000x)

### Erklärung

Auf dem Raspberry Pi läuft die Webapplikation welche CRUD-Operationen auf die Datenbank durchführt. An den Raspberry Pi ist sowohl ein QR-Code Scanner als auch ein RFID-Reader angeschlossen. Mit dem QR-Code Scanner können die Guid der Produkte bzw. Container ausgelesen und an den Raspberry geschickt werden, welcher diesen Input für einige Operationen benötigt. Der RFID-Reader wird verwendet um die ID des jeweils verbauten RFID-Chips in einem Studentenausweis auszulesen und ebenfalls an den Raspberry zu schicken. Durch diese gesendete ID werden Rückgabe- und Entleihprozesse ermöglicht.




## Systemarchitektur (Detailliert)

![image.png](/.attachments/image-6b60e6ee-1531-4500-a8b6-5daac9db674e.png)

### Erklärung

Diese Grafik zeigt den oben beschriebenen Aufbau nochmal detaillierter im Hinblick auf Schnittstellen bzw. inwiefern die jeweiligen Komponenten zusammenhängen und wo sich diese befinden z.B. innerhalb oder außerhalb des Raspberry bzw. Docker.
