# Docker
## Arbeiten mit Docker und .Net Core - Sammlung von Tricks

**Wichtig:** Bevor man irgendeinen Befehl aus der Tabelle eingibt, erst einmal das Program "Docker Desktop" starten..

|Befehl|Erklärung|
|---|---|
|docker login | hiermit loggt man sich über die CLI auf docker.com ein => wird benötigt um sämtliche Befehle auszuführen..kp warum|
|docker build -t inventoryofthings . | mit diesem Befehl wird ein neues image anhand dem Docker-File (_"source/Code/InventoryOfThings/Dockerfile"_) erstellt. **Wichtig:** man muss sich im gleichen Verzeichnis wie das Docker-File befinden |
| docker run -p 8080:80 --name myapp5 inventoryofthings | Mit diesem Befehl wird das vorher erstellte Image verwendet um einen neuen Docker-Container zu starten. Dieser Docker-Container bzw. die WebApp in diesem kann über `localhost:80` erreicht werden |
| docker container prune | löscht alle gestoppten Container -> sollte man regelmäßig machen |
| docker image prune | Remove unused images |
| dokcer image prune -a | Remove all unused images, not just dangling ones **Anmerkung:** Besonders dieser Befehl sollte man an einem Entwicklungs-PC des Öfteren durchführen... es sammeln sich so schnell viele und vor allem große Images|
|docker system prune -a| Löscht ALLE Images und Container auf dem jeweiligen Gerät kann z.B. verwendet werden damit die aktuellsten Images gezogen werden falls eine eindeutige Identifizierung der Image-Version über den Namen nicht möglich ist|
| sudo docker run --name inventoryofthingscontainer -d -p 8080:80 --restart unless-stopped inventoryofthings:latest | runs an image inside a container and automatically restarts the container at os runtime e.g. after a restart|
| docker start <container_name> | started einen gestoppten aber bereits mit einem Image versehenen Container. Macht sinn, sobald mal ein container z.B. mit `sudo docker run ...` erstellt wurde ==> damit wird verhindert, dass immer wieder ein neuer container erstellt wird  |
| docker stop <container_name> | stoppt einen laufenden container. Kann verwendet werden wenn z.B. ein Container mit dem `--restart unless-stopped`flag gestartet wurde |
| ```sudo docker exec -it <containerID> bash``` | führt die Kommandozeile in dem jeweiligen Docker-Container aus um z.B. das Dateiverzeichnis anschauen zu können |
| ```docker rm <containerID > ```| Löscht den Docker-Container mit der jeweiligen ID  |
| ```docker run --name docker-data-science-lite -p 127.0.0.1:8888:8888 -v "$PWD/notebooks:/opt/notebooks" -d docker-data-science-lite``` | Beispiel wie man eine Volumenfreigabe vom Host-System zu einem Docker-Container vornehmen kann, d.h. der Docker-Container kann auf einen festgelegten Bereich des Host-Betriebssystems (hier; Windows) zugreifen. Auswirkung hier: Dateien welche im Docker-Container auf dem Pfad "/opt/notebooks/" gespeichert werden, werden in Wirklichkeit in dem Verzeichnis "$PWD/notebooks" des Host-OS gespeichert |
| docker run -d -p 8080:80 -v "$PWD/database:/app/database" inventoryofthings | Durch diesen Befehl wird ein Docker-Container mit dem inventoryofthings-image gestartet und dessen Datenbank wird von außen erreichbar |
| docker run --restart=always -d -p 8080:80 -v "$PWD/database:/app/database" inventoryofthings | Durch diesen Befehl wird ein Docker-Container mit dem inventoryofthings-image gestartet und dessen Datenbank wird von außen erreichbar. Durch "--restart=always" wird der Docker Container bei Systemstart oder bei Stoppen des Containers neu gestartet |
|sudo docker run --restart=always -p 8080:80 -v "$PWD/database:/app/database" -i --device=/dev/ttyUSB0 inventoryofthings | **Achtung:** Dieser Befehl funktioniert nur auf Linux-Hosts z.B. Raspbian OS. Dieser Code wird aktuell zum starten eines Containers mit dem zuletzt gebauten Image der Applikation "Digital Inventory" auf dem Raspberry Pi verwendet. Zu beachten ist hier, dass neben dem Volume-Mapping für die Datenbankdatei zusätzlich noch COM-Ports d.h. USB-Ports vom Host-Betriebssystem in den Docker-Container ermöglicht wird (siehe -i --device=/dev/ttyUSB0). Dies wird benötigt damit die Applikation im Container Daten vom angeschlossenen RFID-Reader bekommt.|
| docker cp gifted_poitras:/app/database/InventoryOfThingsDbTest.db ./ | Extract db file from the running container |
| docker cp ./InvOfThings.db diginv:/app/database/InventoryOfThingsDbTest.db | upload db to docker