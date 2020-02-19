<!--
So wird auf den entsprechenden Seiten auf Folgendes eingegangen:
* Docker Container auf Raspberry deployen
* Emulation des RFID-Readers mit VSPE und termission
* Applikation lokal ausführen
-->
#Bestandteile:
1. Quellcode auschecken (Raspberry)
2. Konfiguration Tastaturlayout
3. Docker Container deployen (Raspberry)
4. Konfiguration des Autostarts der Web-Applikation (Raspberry)
5. Automatisches Datenbank-Backup (Raspberry)
6. Konfiguration RFID-Reader (Arduino)
7. Applikation lokal ausführen (Entwickler PC)
8. Emulation des RFID-Readers mit VSPE und termission (Entwickler PC)

# [1 Quellcode auschecken (Raspberry)](https://dev.azure.com/master-if/Studienprojekt%20Master%20WIF/_wiki/wikis/Wiki%20von%20Digital%20Inventory/125/Quellcode-auschecken-(Raspberry))

# [2 Konfiguration Tastaturlayout (Für richtiges Scanformat notwendig)](https://dev.azure.com/master-if/Studienprojekt%20Master%20WIF/_wiki/wikis/Wiki%20von%20Digital%20Inventory/126/Konfiguration-Tastaturlayout-(Raspberry)):
##Raspberry Konfigurieren:
<code>
sudo raspi-config
</code><br><br>

***4 Localisation Options -> 3 Change Keyboard Layout -> Generische Logitech Tastatur auswählen -> Deutsch - Deutsch (T3) auswählen und anschließend das Keymapping setzen***

![1.png](/.attachments/1-e4b54f6f-b24d-4b1a-870b-fa55c29feca2.png =400x)<br>![2_LocalisationOptions.png](/.attachments/2_LocalisationOptions-5eee1902-2c99-49a4-809d-fc989ba5207d.png =700x)<br>![3_ChangeKeyboardLayout.png](/.attachments/3_ChangeKeyboardLayout-d1c8a88c-bfe2-4ce4-accd-9fee778b2f91.png =700x)<br>![4_GenericLogitechKeyboard.png](/.attachments/4_GenericLogitechKeyboard-290b8a8c-0ffb-425c-a0f1-1bc4c579ba90.png =700x400)<br>![5_DeutschDeutschT3.png](/.attachments/5_DeutschDeutschT3-6de30622-8ffc-4ee9-bce8-dbd6b9323e5a.png =700x)<br>![6_AltGR.png](/.attachments/6_AltGR-64a7fdc7-ee93-4839-b444-a29bf867e43a.png =700x)<br>![7_Compose.png](/.attachments/7_Compose-951bb145-670d-4628-910d-7a1736cb28bc.png =700x)<br>![8_CtrlAltBackspace.png](/.attachments/8_CtrlAltBackspace-f2eda2ba-08b8-41e4-ac90-2276d76d0c23.png =700x)

# [3 Docker Container deployen (Raspberry)](https://dev.azure.com/master-if/Studienprojekt%20Master%20WIF/_wiki/wikis/Wiki%20von%20Digital%20Inventory/119/Docker-Container-deployen-(Raspberry))

# [4 Konfiguration des Autostarts der Web-Applikation](https://dev.azure.com/master-if/Studienprojekt%20Master%20WIF/_wiki/wikis/Wiki%20von%20Digital%20Inventory/128/Konfiguration-des-Autostarts-der-Webapplikation-(Raspberry))
![1_autostart.png](/.attachments/1_autostart-c051ccf9-146f-4638-b984-d042e467e4ba.png =700x)<br>![2_autostart_shell_script.png](/.attachments/2_autostart_shell_script-904b2208-8761-4cdc-bf6a-3fa3ed0dee39.png =700x)<br>

Navigieren zum Projektverzeichnis und öffnen des frontend_start.sh Skripts:<br>
<code>
nano /home/pi/InventoryOfThings/InventoryOfThings/source/Code/Bash/frontend_start.sh</code><br>
<br>![frontend_start_inhalt.png](/.attachments/frontend_start_inhalt-aa84ce62-7db4-4f87-bf82-1d680d8b0a59.png =700x)<br>
-> nach Neustart des Raspberry vergehen 20 Sekunden Sleeptimer
-> Anschließend wird der Chromium Browser im Full-Screen gestartet (kiosk mode) und die lokale Adresse geöffnet
</p>

# [5 Automatisches Datenbackup (Raspberry)](https://dev.azure.com/master-if/Studienprojekt%20Master%20WIF/_wiki/wikis/Wiki%20von%20Digital%20Inventory/79/Automatisches-Datenbank-Backup-(Raspberry))
# [6 Konfiguration RFID-Reader (Arduino)](https://dev.azure.com/master-if/Studienprojekt%20Master%20WIF/_wiki/wikis/Wiki%20von%20Digital%20Inventory?wikiVersion=GBdevelopment&pagePath=%2FGuides%20%26%20Tutorials%2FGetting%20started%2FKonfiguration%20RFID%252DReader%20(Arduino)&pageId=122&_a=edit)
# [7 Applikation lokal ausführen (Entwickler PC)](https://dev.azure.com/master-if/Studienprojekt%20Master%20WIF/_wiki/wikis/Wiki%20von%20Digital%20Inventory/55/Applikation-lokal-ausf%C3%BChren-(Entwickler-PC))
# [8 Emulation des RFID-Readers mit VSPE und termission (Entwickler PC)](https://dev.azure.com/master-if/Studienprojekt%20Master%20WIF/_wiki/wikis/Wiki%20von%20Digital%20Inventory/117/Emulation-des-RFID-Readers-mit-VSPE-und-termission-(Entwickler-PC))