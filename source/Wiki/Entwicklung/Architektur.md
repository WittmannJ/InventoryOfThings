# Übersicht über die Architektur

**WICHTIG: Der Inhalt dieses Dokuments ist noch in keinster Weise endg�ltig und wird sich im Laufe des Projekts noch des �fteren �ndern!**

## Systemarchitektur (Grob)

### Bild

![Systemarchitecture(rough)](../../Images/systemarchitecture_rough.png)

### Erkl�rung


**Physischer Aufbau**

Das Ziel ist eine sog. "Inventar Mgmt Station" im IoT-Lab zu implementieren d.h. ein zentraler Platz an welchem neuer Bestand eingetragen und ausgeliehen werden kann.
Diese Station besteht aus folgenden Komponenten:
* Raspberry Pi (hier l�uft das Programm)
* tragbarer QR-Code Scanner
* Bildschirm
* Tastatur
* Maus
* QR-Code Drucker

Zählt nicht direkt zu den Komponenten, ist jedoch trotzdem ein wichtiger Bestandteil:
* sechs Aufbewahrungsschränke f�r die "Items"
* sinnvolle Unterteilung dieser Schr�nke mittels Beschriftungen z.B. f�r die verschiedenen Etagen eines Schranks
* ggf. normierte Boxen zur Aufbewahrung der "Items" innerhalb der Schr�nke z.B. Gro�e, mittlere und kleine Boxen

**Ablauf**
Der geplante Ablauf unterscheidet mehrere Use-Cases
* Neues "Item" ins System einpflegen
* Item ausleihen
* Item zur�ckbringen
* Item bearbeiten z.B. Status von "Working" auf "Defective" setzen oder Menge �ndern bei gleichartigen Sensoren, etc.

1. Neues "Item" ins System einpflegen

	In diesem Fall wird die dementsprechende Funktion im UI der App aufgerufen und es �ffnet sich ein Eingabeformular.
	Hier werden alle relevanten Informationen zu dem jeweiligen Item erfasst und ein neuer QR-Code generiert.
	Beim Abspeichern der Daten wird das jeweilige Item automatisch mit dem generierten QR-Code verkn�pft und dieser wird mittels dem QR-Code Drucker ausgedruckt.
	Anschlie�end kann dieser direkt auf das Item "geklebt" werden. Wichtig hierbei ist, dass das jeweilige Item gro� genug f�r den QR-Code sein sollte.
	Ist dies nicht der Fall, dann sollte eine "Karte" zu dem Ger�t erstellt werden, welche f�r die sp�tere Ausleihe als "Proxy" fungiert.
	Ist dieser Prozess beendet, dann wurde das Item erfolgreich ins System eingepflegt und sollte an den, im Formular spezifizierten Platz, abgelegt werden.
2. Item ausleihen

	F�r diesen Fall w�hlt man im UI der App wieder die korrespondierende Funktion um in das "Ausleih"-Formular zu kommen.
	Um dieses mit den richtigen Daten zu f�llen, muss lediglich der QR-Code am zu entleihenden Item oder dessen "Proxy" mittels dem QR-Code Scanner gescannt werden.
	Daraufhin sollte alle zugeh�rigen Informationen im UI erscheinen. Durck dr�cken auf "Entleihen" wird das Item im System als "entliehen" markiert.

3. Item zur�ckbringen

	Dieser Prozess ist sehr �hnlich zu "Item ausleihen", jedoch dr�ckt man hier nach dem Scannen des QR-Codes auf "Zur�ckbringen" und legt anschlie�end das Ger�t wieder an seinen urspr�nglichen Platz im IoT-Lab.

4. Item bearbeiten
	*Coming soon...*

## Systemarchitektur (Detailliert)

### Bild

![Systemarchitecture(detail)](../../Images/systemarchitecture_detail.png)

### Erkl�rung

*Comming soon...*
