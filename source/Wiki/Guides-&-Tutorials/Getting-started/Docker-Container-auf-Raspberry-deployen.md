## Grobe Schritte

### Voraussetzung an den Raspberry pi => folgende Programme müssen installiert sein:
1. GIT
2. Docker

### Initiale Auslieferung auf einen Raspberry pi

1. aktuellen Code per git auschecken (entweder development oder master branch)
2. zum Order mit dem "Dockerfile" navigieren
3. Neues Image mit folgendem Befehl bauen: _(Hinweis: kann ca. bis zu einer halben Stunde dauern!)_
```bash
sudo docker build -t inventoryofthings .
```
4. Navigiere zum Ordner "pi/home/InventoryOfthings (hier sollte ein Ordner namens "database" enthalten sein)
5. folgenden Befehl ausführen:
```bash
sudo docker run --restart=always -p 8080:80 -v "$PWD/database:/app/database" -i --device=/dev/ttyUSB0 inventoryofthings
```