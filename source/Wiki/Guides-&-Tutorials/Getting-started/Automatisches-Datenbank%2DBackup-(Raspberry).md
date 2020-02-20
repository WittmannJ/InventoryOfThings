# **5 Automatisches Datenbank-Backup (Raspberry)**

Notwendigkeit: Backup des/der Datenbankfiles das Informationen Inventarsystem enthält.
## <span style="text-decoration: underline;">Bash Skript (zum Starten des Python Skripts verwendet): </span>

-> hierfür in den Ordner /home/pi/InventoryOfThings/InventoryOfThings/source/Code/Bash/ navigieren<br><br>
`nano dbbackup.sh`

<span style="text-decoration: underline;">Inhalt des Skripts</span>: 

![image.png](/.attachments/image-5232b195-f835-44bf-9630-2c5708bd2c54.png)
```
#!/bin/sh
python3 ../Python/flashbackup.py ~/InventoryOfThings/database/ /media/pi/PISTICK
```


<span style="text-decoration: underline;">Erklärung</span>: Greift auf flashbackup.py zu, um den Inhalt des Verzeichnisses "database" auf den Stick "PISTICK" zu 'backuppen'

<span style="text-decoration: underline;">Bemerkung</span>: Der Stick muss Fat32 formatiert sein und als Volume Bezeichnung "PISTICK" erhalten

## <span style="text-decoration: underline;">Bash Skript ausführbar machen:
`chmod u+x dbbackup.sh`

## <span style="text-decoration: underline;">Python Skript erstellen</span>:
-> hierfür in den Ordner /home/pi/InventoryOfThings/InventoryOfThings/source/Code/Python/ navigieren <br><br>
`nano flashbackup.py`

-> [flashbackup.py](https://dev.azure.com/master-if/_git/Studienprojekt%20Master%20WIF?path=%2Fsource%2FCode%2FPython%2Fflashbackup.py&version=GBdevelopment&_a=contents)

## <span style="text-decoration: underline;">Python Skript ausführbar machen</span>:

`chmod u+x flashbackup.py`

## <span style="text-decoration: underline;"> Cronjob erstellen (Als pi user einstellen)</span>:
`crontab -e` 

<span style="text-decoration: underline;">Erklärung</span>: Erzeugt für den aktuellen Nutzer einen neuen Cronjob (wichtig ist, dass z.b. der Nutzer pi Ausführungsberechtigungen für die entsprechen Skripte besitzt)

<span style="text-decoration: underline;">Aufbau der Cronjob-Einträge</span>:
_Minute | Stunde | Tag des Monats | Monat | Tag der Woche | Benutzer | Befehl_

<span style="text-decoration: underline;">Inhalt des Cronjobs:</span>

`*/15 * * * * cd /home/pi/InventoryOfThings/InventoryOfThings/source/Code/Bash/ && ./dbbackup.sh`

<span style="text-decoration: underline;">Erklärung:</span>
Cronjob führt alle 15 min das Bash-Skript aus das wiederum, das Python File nutzt um das .db File auf den USB-Stick zu 'backuppen'. 

<span style="text-decoration: underline;">Wichtig:</span>
Für einen reibungslosen Ablauf der Backup-Funktionalität müssen die Pfadangaben identisch sein, bzw. falls notwendig angepasst werden.<br>
Optimalerweise: Bash Skript unter `/home/pi/InventoryOfThings/InventoryOfThings/source/Code/Bash/`<br>
Python Script unter  `/home/pi/InventoryOfThings/InventoryOfThings/source/Code/Python/`

# [<<< Zurück zu Getting Started](https://dev.azure.com/master-if/Studienprojekt%20Master%20WIF/_wiki/wikis/Wiki%20von%20Digital%20Inventory/136/Getting-started)
