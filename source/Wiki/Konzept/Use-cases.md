**Ablauf**
Der geplante Ablauf unterscheidet mehrere Use-Cases
* Neues "Item" ins System einpflegen
* Item ausleihen
* Item zurückbringen
* Item bearbeiten z.B. Status von "Working" auf "Defective" setzen oder Menge ändern bei gleichartigen Sensoren, etc.

1. Neues "Item" ins System einpflegen

	In diesem Fall wird die dementsprechende Funktion im UI der App aufgerufen und es öffnet sich ein Eingabeformular.
	Hier werden alle relevanten Informationen zu dem jeweiligen Item erfasst und ein neuer QR-Code generiert.
	Beim Abspeichern der Daten wird das jeweilige Item automatisch mit dem generierten QR-Code verknüpft und dieser wird mittels dem QR-Code Drucker ausgedruckt.
	Anschließend kann dieser direkt auf das Item "geklebt" werden. Wichtig hierbei ist, dass das jeweilige Item groß genug für den QR-Code sein sollte.
	Ist dies nicht der Fall, dann sollte eine "Karte" zu dem Gerät erstellt werden, welche für die spätere Ausleihe als "Proxy" fungiert.
	Ist dieser Prozess beendet, dann wurde das Item erfolgreich ins System eingepflegt und sollte an den, im Formular spezifizierten Platz, abgelegt werden.
2. Item ausleihen

	Für diesen Fall wählt man im UI der App wieder die korrespondierende Funktion um in das "Ausleih"-Formular zu kommen.
	Um dieses mit den richtigen Daten zu füllen, muss lediglich der QR-Code am zu entleihenden Item oder dessen "Proxy" mittels dem QR-Code Scanner gescannt werden.
	Daraufhin sollte alle zugehörigen Informationen im UI erscheinen. Durch drücken auf "Entleihen" wird das Item im System als "entliehen" markiert.

3. Item zurückbringen

	Dieser Prozess ist sehr ähnlich zu "Item ausleihen", jedoch drückt man hier nach dem Scannen des QR-Codes auf "Zurückbringen" und legt anschließend das Gerät wieder an seinen ursprünglichen Platz im IoT-Lab.

4. Item bearbeiten
	*Coming soon...*