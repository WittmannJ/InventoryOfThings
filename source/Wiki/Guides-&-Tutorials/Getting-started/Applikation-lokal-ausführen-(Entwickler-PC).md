# 7 Applikation lokal ausführen (Entwickler PC)

Dieses Dokument soll dem Entwickler dabei helfen:  
1. alle notwendigen Abhängigkeiten und Tools auf seinem Computer zu installieren *(technische Voraussetzungen)*
2. den Quellcode herunterzuladen
3. den Quellcode lokal auszuführen



## 1. Technische Voraussetzungen
folgende minimale Abhängigkeiten müssen installiert sein:
* Git for Windows (64-bit) [[Download](https://github.com/git-for-windows/git/releases/download/v2.25.0.windows.1/Git-2.25.0-64-bit.exe)]
* .Net Core 3.1.101 (64-bit) [[Download](https://dotnet.microsoft.com/download/dotnet-core/thank-you/sdk-3.1.101-windows-x64-installer)]
* Visual Studio Community (64-bit) [[Download](https://visualstudio.microsoft.com/thank-you-downloading-visual-studio/?sku=Community&rel=16)] mit dem "Workload" "ASP.NET und Webentwicklung" *(siehe Grafik)* installieren

![image.png](/.attachments/image-2b62dbe1-6df6-4c11-a171-744611c4ddc4.png =500x) 

Für ein umfangreiches Testen wird darüber hinaus noch folgende Programme zur Simulation des "RFID-card readers" benötigt:
1. VSPE (32bit) [[Download](http://www.eterlogic.com/downloads/SetupVSPE_32.zip)]
2. termission [[Download](https://github.com/junian/termission/releases/download/v0.1.7/Termission-v0.1.7.msi)]


  
*Der genaue Umgang mit diesen Programmen wird an späterer Stelle beschrieben*

## Quellcode herunterladen
1. Gehe auf Azure DevOps Repos -> Files [[Link](https://dev.azure.com/master-if/_git/Studienprojekt%20Master%20WIF)]

![image.png](/.attachments/image-75b7a02a-38de-48a1-a18d-63e830a04de4.png =300x)

2. Klicke rechts oben auf den Button "Clone"

![image.png](/.attachments/image-0c1b6871-a995-4fa7-9377-78c9d7dc3770.png =300x)

3. Im sich öffnenden Pop-up beim Dropdown "IDE" den Eintrag "Visual Studio" auswählen

![image.png](/.attachments/image-26a36686-3f36-4b72-a078-1ace9be936f9.png =300x)

4. *Es sollte nun automatisch ein neues Tab mit einem Pop-up aufgehen (siehe Grafik)"*
  
![image.png](/.attachments/image-0f5a8f68-31b4-4129-a038-2242875f460f.png =500x)

5. Auf "Microsoft [...] Selector öffnen" klicken
6. *Es sollte sich nun Visual Studio starten*
7. Mit Microsoft-Account bzw. dem gleichen Account wie für Azure DevOps anmelden
8. *Anschließend sollte (nach kurzer Wartezeit) folgendes Pop-up in Visual Studio erscheinen:*

![image.png](/.attachments/image-adb708d0-e50d-4280-83d8-27c4ca2add28.png =500x)

9. Sicherstellen das in der Angabe des "Lokalen Pfad" keine Leerzeichen enthalten sind also statt "\Studienprojekt Master WIF" lieber "\StudienprojektMasterWIF" angeben
10. Auf "Klonen" klicken und ggf. nochmal mit Microsoft-Account anmelden, falls danach gefragt wird
11. Nachdem der Klon-Prozess fertig ist findet sich alle Dateien im "Projektmappen-Explorer". Um nun das ".NET Core Projekt" zu laden die Datei "InventoryOfThings.sln" (im Pfad StudienprojektMasterWif/source/Code/InventoryOfThings) doppelklicken (siehe Grafik)

![image.png](/.attachments/image-ff252619-a081-4c04-8cb3-7f98a1f5ecfb.png =500x)
  
*Anmerkung: In diesem Fall heißt der Root-Ordner "DigitalInventory" sollte jedoch bei Ihnen "StudienprojektMasterWIF" heißen*

12. Nun sollte sich im Projektmappen-Explorer die Teilprojekte der Applikation laden und folgendermaßen aussehen:

![image.png](/.attachments/image-f4038ca7-54e7-4b67-a141-571f78a864b9.png =500x)

13. Nun kann die Applikation durch Drücken auf die Taste F5 oder mithilfe von folgendem Button (siehe Grafik) gestartet werden:

![image.png](/.attachments/image-453200b7-fa7c-4b4a-8609-4ea89c1bdda9.png =500x)

14. Der Browser sollte nun automatisch starten und auf "localhost:4435" die Applikation anzeigen (siehe Grafik)

![image.png](/.attachments/image-f94e3005-b059-4d7f-b6b1-d2c8367a8e17.png =500x)

15. Sollte es beim Starten der Applikation per "IIS Express" Probleme geben, dann im Dropdown-Menü des Startknopfs auf "InventoryOfThings" wechseln

![image.png](/.attachments/image-ad0d4f4c-8208-403e-a2e0-e30260ed5675.png =500x)

# [<<< Zurück zu Getting Started](https://dev.azure.com/master-if/Studienprojekt%20Master%20WIF/_wiki/wikis/Wiki%20von%20Digital%20Inventory/136/Getting-started)

