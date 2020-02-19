# Wiki Studienprojekt Master Informatik - "Digital Inventory"

#
**Team:**
* Fabian Ammer
* Andreas Ott
* Simon Spornraft
* Waldemar Stell
* Jakob Wittmann

**Product Owner:**
* Prof. Dr. Abdelmajid Khelil
* Tobias Piller

##Projektbeschreibung

Aufgrund der unübersichtlichen Situation der vorhandenen Geräte im IoT Labor entstand die Idee, das Labor zu digitalisieren und eine Ausleihfunktionalität für die vorhandenen Geräte, ähnlich wie in Bibliotheken, zu implementieren. Dadurch soll gewährleistet werden, dass die Verantwortlichen des IoT Labors stets über folgende Aspekte im Bilde sind:

* Zusammensetzung des Inventars
* Ort der Einlagerung (Schrank – Regal) der Geräte 
* Funktionsfähigkeit der Geräte
* Status der Geräte („entliehen“ oder „zur Ausleihe verfügbar“)
* Vergangene Transaktionen

So entstand im Rahmen des Projekts "Digital Inventory" ein Inventarisierungssystem, das folgende Funktionalitäten mit sich bringt: 

**Nutzerfunktionen**:
* Einloggen durch Auflegen des Studierendenausweises auf einen RFID Scanner
* Ausleihen von Geräten
* Zurückgeben von Geräten
* Anzeigen von nutzerspezifischen Transaktionen

**Adminfunktionen**:
* Anlegen, Bearbeiten und Löschen von Items
* Anlegen, Bearbeiten und Löschen von „Containern“, die wiederum Items enthalten
* Einsehen aller bisherigen Transaktionen aller Nutzer