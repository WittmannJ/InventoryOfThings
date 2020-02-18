Das zugrundeliegende Lagerhaltungsmanagement beruht im Kern auf der Einteilung der Ausstattung des IoT Labors in zwei Kategorien:
* ***Product***: Bei Produkten handelt es sich um Gegenstände, die vom Endnutzer auch wirklich ausgeliehen werden können, wie z. B. Raspberry Pi's.
* ***Container***: Bei Containern handelt es sich um Konstrukte, die als "Behältnis" für Produkte dienen. Ein Container kann wiederum mehrere Container enthalten. So handelt es sich bei  Containern auf oberster Ebene um Schränke. Auf den Ebenen darunter befinden sich Regale und darunter Boxen für kleinere Geräte.

An all diesen Produkten und Containern sind wiederum QR Codes befestigt. Diese QR Codes enthalten eine Guid, welche den zugehörigen Container bzw. das Produkt eindeutig identifiziert. Die Guid bildet dabei die Grundlage für die Produkt-Container-Zuweisung und für alle Ausleihvorgänge.

Die zentrale Inventarisierungsstation wird momentan durch einen Raspberry Pi-Top realisiert. Durch diesen Pi-Top erfolgt die Ausleihe von Items sowie verschiedene zusätzliche Transaktionen der Systemadministratoren. Der Zugriff auf einzelne Produkte und Container erfolgt dabei durch die Anwendung eines QR Code Scanners.
