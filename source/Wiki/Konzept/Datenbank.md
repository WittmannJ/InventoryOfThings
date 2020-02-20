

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

Die Entscheidung ist im Rahmen des Projekts auf die SQLite Datenbank gefallen. Diese kann problemlos auf dem Raspberry Pi 3 lokal ausgeführt werden, ist kompatibel mit Entity Framework Core, benötigt wenig Ressourcen und kann kostenlos verwendet werden.

## Zugriff auf die Datenbestände (CRUD)
Für die Implementierung der notwendigen CRUD-Operationen, sowie für die Verwaltung des Datenbank-Kontexts mit Entity Framework Core wurde das Repository- und Unit-Of-Work-Pattern verwendet.

Eine genauere Erklärung bezüglich der Bestandteile und Funktionsweisen kann folgender Microsoft Dokumentation entnommen werden: https://docs.microsoft.com/de-de/dotnet/architecture/microservices/microservice-ddd-cqrs-patterns/infrastructure-persistence-layer-implemenation-entity-framework-core , abgerufen am 18.02.2020.


## Ausblick
Zukünftig wäre es wünschenswert, auf eine stabilere Datenbank-Lösung (z.B. SQL Server) zurückzugreifen. Dies setzt jedoch dies voraus, dass die Datenbank nicht mehr lokal auf dem Raspberry betrieben werden soll, sondern entweder in einer Cloud oder auf einem IoT Labor eigenen Server.

