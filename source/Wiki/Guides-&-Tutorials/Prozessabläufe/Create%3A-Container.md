Im Bereich _Containers_ kann über den Button _Neuer Container_ ein Container erstellt werden.
![image.png](/.attachments/image-9c793203-8301-4ee1-8c61-e9d59e4c0fc0.png)

Nach dem der Button _Neuer Container_ angeklickt wurde, erscheint folgendes Fenster:
![image.png](/.attachments/image-4e6a06b4-c61b-43be-923f-ea88b205f7ed.png)

Hier müssen die Felder _Name_ und _QR Code_ ausgefüllt werden. _Beschreibung_, _Kurzbeschreibung_ und _QR Code (parent container)_ sind keine Pflichtfelder.

Der _QR Code_ (und der _QR Code (parent container)_) muss als GUID eingefügt werden.

Der _QR Code (parent container)_ beinhaltet die GUID als QR Code des "höheren" Containers.

Beispiel: Ein Schrank beinhaltet keinen _QR Code (parent container)_

Beispiel 2: Ein Regal beinhaltet die GUID von Schrank als _QR Code (parent container)_

Beispiel 3: Ein Container beinhaltet die GUID von Regal als _QR Code(parent container_)