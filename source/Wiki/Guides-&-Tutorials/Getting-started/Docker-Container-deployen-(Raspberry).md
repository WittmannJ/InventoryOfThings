# 6 Docker Container deployen (Raspberry)
##Applikation auf dem Raspberry in "Produktion" setzen bzw. "deployen"


## Voraussetzung an den Raspberry pi => folgende Programme müssen installiert sein:
1. GIT
2. Docker

## Initiale Auslieferung auf einen Raspberry pi

1. aktuellen Code per git auschecken (entweder development oder master branch)
2. zum Order mit dem "Dockerfile" navigieren
3. Neues Image mit folgendem Befehl bauen: _(Hinweis: kann ca. bis zu einer halben Stunde dauern!)_
```bash
sudo docker build -t inventoryofthings .
```
4. Navigiere zum Ordner "/home/pi/InventoryOfthings (hier sollte ein Ordner namens "database" enthalten sein)
5. folgenden Befehl ausführen:
```bash
sudo docker run --restart=always -p 8080:80 -v "$PWD/database:/app/database" -i --device=/dev/ttyUSB0 inventoryofthings
```
6. Nun kann durch starten eines Internet-Browsers die Applikation unter der Adresse "http://localhost:8080" erreicht werden. Der in 5. erstellte Docker-Container wird nun ebenfalls jedesmal starten wenn der Raspberry Pi bootet



## Auslieferung einer aktualisierten Version der App _(neuer Container mit neuem Image)_

1. Mit folgendem Befehl die ID des aktuellen und zu ersetzenden Docker-Containers herausfinden:
```bash 
sudo docker ps
``` 
   
-> Die ersten vier Stellen der ID merken z.B. "808f"

2. aktuell laufenden Container stoppen mit:
```bash
sudo docker stop <die ersten vier Stellen der Docker-id>
```
also z.B.
```bash
sudo docker stop 808f
```

3. Bisherigen Docker-Container entfernen mit:
```bash
sudo docker rm <die ersten vier Stellen der Docker-id>
```
also z.B.

```bash
sudo docker rm 808f
```

4. Nun einfach die gleichen Schritte durchführen wie im obigen Abschnitt **"Initiale Auslieferung auf einen Raspberry pi"** beschrieben

<br>
<br>

## Autostart des UIs in Chromium im Kiosk-Mode

**Ziel:** beim Neustart des Raspberries wird nach 20 Sekunden Chromium mit der URL der Applikation im Vollbild d.h. Kiosk-Mode gestartet

<div style="font-size: 200px; color: red">Fehlt...</div>

## Automatisches Datenbank-Backup einrichten

Siehe folgenden Guide [[Link](https://dev.azure.com/master-if/Studienprojekt%20Master%20WIF/_wiki/wikis/Wiki%20von%20Digital%20Inventory/79/Datenbank-Backup)]
