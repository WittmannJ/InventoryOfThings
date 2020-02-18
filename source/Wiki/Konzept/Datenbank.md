# Datenbank für Digital Inventory

## Auswahlkriterien

* Datenbank kompatibel mit der Ausführung auf Raspberry Pi 3
* Datenbank ist relational
* Datenbank funktioniert mit Entity Framework Core
* Datenbank ist kostenlos
* Datenbank sollte einfach zu bedienen sein
* Datenbank benötigt wenig Ressourcen

## Kandidaten während des Projekts

1. PostgreSQL
2. MariaDB
3. SQLite

Die Entscheidung ist im Rahmen des Projekts auf die SQLLite Datenbank gefallen. Diese kann problemlos auf dem Raspberry Pi 3 lokal ausgeführt werden, ist kompatibel mit Entity Framework Core, benötigt wenig Ressourcen und kann kostenlos verwendet werden.


## Ausblick
Zukünftig wäre es wünschenswert auf eine stabilere Datenbank-Lösung (z.B. SQL Server) zurückzugreifen, jedoch setzt dies voraus, dass die Datenbank nicht mehr lokal auf dem Raspberry betrieben werden soll, sondern entweder in einer Cloud oder auf einem IoT Labor eigenen Server.

