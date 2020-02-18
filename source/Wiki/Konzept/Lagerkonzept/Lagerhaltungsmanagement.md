Das zugrundeliegende Lagerhaltungsmanagement beruht im Kern auf der Einteilung der Ausstattung des IoT Labors in zwei Kategorien:
* ***Product***: Bei Produkten handelt es sich um Gegenstände, die vom Endnutzer auch wirklich ausgeliehen werden können, wie z. B. Raspberry Pi's.
* ***Container***: Bei Containern handelt es sich um Konstrukte, die als "Behältnis" für Produkte dienen. Ein Container kann wiederum mehrere Container enthalten. So handelt es sich bei  Containern auf oberster Ebene um Schränke. Auf den Ebenen darunter befinden sich Regale und darunter Boxen für kleinere Geräte.

An allen diesen Produkten und Containern sind wiederum QR Codes befestigt. So kann jedes Produkt und jeder Container durch seinen QR Code identifiziert werden.

*Derzeit ist noch nicht allzu klar welche Datenbank letztendlich verwendet werden soll.*  
*Bisherige Diskussionen im Team haben ergeben, dass eine relationale Datenbank zu bevorzugen ist.*

## Auswahlkriterien

* Datenbank funktioniert auf Raspberry Pi 3
* Datenbank ist relational
* Datenbank funktioniert mit Dapper oder Entity Framework Core
* Datenbank ist kostenlos
* Datenbank sollte einfach zu bedienen sein
* Datenbank benötigt wenig Ressourcen

## Kandidaten

1. PostgreSQL
2. MariaDB
3. SQLite

Später im Projekt kann auch zu Lösungen wie SQL Server gegriffen werden, jedoch setzt dies vorraus, dass die Datenbank nicht mehr auf dem Raspberry selbst, sondern in der "Cloud" läuft.

