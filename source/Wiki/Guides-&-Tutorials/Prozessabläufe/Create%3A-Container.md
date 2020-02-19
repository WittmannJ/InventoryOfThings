Im Bereich **Containers** kann über den Button **Neuer Container** ein Container erstellt werden (nur als Admin möglich).
![image.png](/.attachments/image-9c793203-8301-4ee1-8c61-e9d59e4c0fc0.png)

Nachdem der Button **Neuer Container** angeklickt wurde, erscheint folgendes Fenster:
![image.png](/.attachments/image-4e6a06b4-c61b-43be-923f-ea88b205f7ed.png)

Hier müssen die Felder **Name** und **QR Code** ausgefüllt werden. **Beschreibung**, **Kurzbeschreibung** und **QR Code (parent container)** sind keine Pflichtfelder.

Der **QR Code** (und der **QR Code (parent container)**) muss als GUID eingefügt werden.

Der **QR Code (parent container)** beinhaltet die GUID des "höheren" Containers:

Beispiel: Ein Schrank beinhaltet keinen **QR Code (parent container)**

Beispiel 2: Ein Regal beinhaltet die GUID von Schrank als **QR Code (parent container)**

Beispiel 3: Ein Container beinhaltet die GUID von Regal als **QR Code (parent container**)