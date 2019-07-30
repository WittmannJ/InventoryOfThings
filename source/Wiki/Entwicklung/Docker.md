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
| sudo docker run --name inventoryofthingscontainer -d -p 8080:80 --restart unless-stopped inventoryofthings:latest