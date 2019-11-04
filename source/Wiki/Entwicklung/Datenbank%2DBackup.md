# **Realisierung von automatisierten Backups vom Raspberry**
<span style="text-decoration: underline;">Bash Skript (zum Starten des Python Skripts verwendet): </span>

`nano rfidread.sh`

<span style="text-decoration: underline;">Inhalt des Skripts</span>: 

`#!/bin/sh`
python3 flashbackup.py ~/InventoryOfThings/database/ /media/pi/pistick

Erklärung: nutzt flashbackup.py um das Verzeichnis "database" auf den Stick zu backuppen

Bemerkung: Der Stick muss Fat32 formatiert sein und als Volume Bezeichnung "PISTICK" erhalten

Bash Skript ausführbar machen:
chmod u+x rfidread.py

Python Skript erstellen:
nano flashbackup.py
-> siehe .py Datei mit Quellcode im Ordner

Python Skript ausführbar machen:
chmod u+x flashbackup.py

(Erweiterung der Autostart - Datei)
sudo nano /etc/rc.local

(Ergänzung der Autostart - Datei)
/home/pi/InventoryOfThings/source/Code/Bash/rfidread.sh

Alternativ: 
crontab -e
@reboot /home/pi/MeinScript.sh
"Das vorangestellte @reboot definiert das dieser Befehl nach jedem (neu)start einmal automatisch ausgeführt wird."

Cronjob erstellen (Als pi user einstellen):
crontab -e 
Erklärung: erzeugt für den aktuellen Nutzer einen neuen Cronjob (wichtig ist, dass z.b. der Nutzer pi Ausführungsberechtigungen für die entsprechen Skripte besitzt)

Aufbau der Job-Einträge:
Minute | Stunde | Tag des Monats | Monat | Tag der Woche | Benutzer | Befehl


*/15 * * * * cd /home/pi/InventoryOfThings/InventoryOfThings/source/Code/Bash/ && ./ rfidread.sh
-> Ausführung alle 15 min
