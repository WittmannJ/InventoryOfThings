# 4 Konfiguration des Autostarts der Webapplikation (Raspberry)

##Editieren des autostart-files auf dem Raspberry:
```
nano ~/.config/lxsession/LXDE-pi/autostart
```
![1_autostart.png](/.attachments/1_autostart-10a9f7b9-3903-4d8a-abf3-70c9fa1618e1.png =700x)<br>

Zusätzlichen Code am Ende einfügen (letzte Zeile): 
```
@sh /home/pi/InventoryOfThings/InventoryOfThings/source/code/Bash/frontend_start.sh
```
![2_autostart_shell_script.png](/.attachments/2_autostart_shell_script-7a48eaad-391e-4007-b7e4-c9401ccb17e7.png =700x)<br>

Nun in das Projektverzeichnis navigieren und das frontend_start.sh Skript editieren (nano editor):<br>

```
nano /home/pi/InventoryOfThings/InventoryOfThings/source/Code/Bash/frontend_start.sh
```

Inhalt: <br>

```bash
#!/usr/bin/sh
sleep 20
chromium-browser --kiosk http://localhost:8080
```

![frontend_start_inhalt.png](/.attachments/frontend_start_inhalt-a5e0e2c8-3d59-4e0e-8294-f6a9f0d3c862.png =700x)

# [<<< Zurück zu Getting Started](https://dev.azure.com/master-if/Studienprojekt%20Master%20WIF/_wiki/wikis/Wiki%20von%20Digital%20Inventory/136/Getting-started)