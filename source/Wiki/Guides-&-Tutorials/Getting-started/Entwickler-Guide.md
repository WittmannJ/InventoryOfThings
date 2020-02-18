# Lokale Entwicklung (klassisch)
Dieses Dokument soll dem Entwickler dabei helfen:  
1. alle notwendigen Abhängigkeiten und Tools auf seinem Computer zu installieren *(technische Vorraussetzungen)*
2. den Quellcode herunterzuladen
3. den Quellcode lokal auszuführen
4. Rfid-Funktionalität der App mittels Emulator testen


## 1. Technische Voraussetzungen
folgende minimale Abhängigkeiten müssen installiert sein:
* Git for Windows (64-bit) [[Download](https://github.com/git-for-windows/git/releases/download/v2.25.0.windows.1/Git-2.25.0-64-bit.exe)]
* .Net Core 3.1.101 (64-bit) [[Download](https://dotnet.microsoft.com/download/dotnet-core/thank-you/sdk-3.1.101-windows-x64-installer)]
* Visual Studio Community (64-bit) [[Download](https://visualstudio.microsoft.com/thank-you-downloading-visual-studio/?sku=Community&rel=16)] mit dem "Workload" "ASP.NET und Webentwicklung" *(siehe Grafik)* installieren
![image.png](/.attachments/image-2b62dbe1-6df6-4c11-a171-744611c4ddc4.png =500x) 

Für ein umfangreiches Testen wird darüberhinaus noch folgende Programme zur Simulation des "RFID-card readers" benötigt:
1. VSPE (32bit) [[Download](http://www.eterlogic.com/downloads/SetupVSPE_32.zip)]
2. termission [[Download](https://github.com/junian/termission/releases/download/v0.1.7/Termission-v0.1.7.msi)]


  
*Der genaue Umgang mit diesen Programmen wird an späterer Stelle beschrieben*

## Quellcode herunterladen
1. Gehe auf [Link](https://dev.azure.com/master-if/_git/Studienprojekt%20Master%20WIF)
2. Klicke rechts oben auf den Button "Clone"
3. Im sich öffnenden Pop-Up beim Dropdown "IDE" den Eintrag "Visual Studio" auswählen
4. *Es sollte nun automatisch ein neues Tab mit einem Pop-up aufgehen (siehe Grafik)"*
![image.png](/.attachments/image-0f5a8f68-31b4-4129-a038-2242875f460f.png =500x)
5. Auf "Microsoft [...] Selector öffnen" klicken
6. *Es sollte sich nun Visual Studio starten*
7. Mit Microsoft-Account bzw. dem gleichen Account wie für Azure DevOps anmelden
8. *Anschließend sollte (nach kurzer Wartezeit) folgendes Pop-Up in Visual Studio erscheinen:*
![image.png](/.attachments/image-adb708d0-e50d-4280-83d8-27c4ca2add28.png =500x)
9. Sicherstellen das in der Angabe des "Lokalen Pfad" keine Leerzeichen enthalten sind also statt "\Studienprojekt Master WIF" lieber "\StudienprojektMasterWIF" angeben
10. Auf "Klonen" klicken und ggf. nochmal mit Microsoft-Account anmelden falls danach gefragt wird
11. Nachdem der Klon-Prozess fertig ist findet sich alle Dateien im "Projektmappen-Explorer". Um nun das ".NET Core Projekt" zu laden die Datei "InventoryOfThings.sln" (im Pfad StudienprojektMasterWif/source/Code/InventoryOfThings) doppelklicken (siehe Grafik)
![image.png](/.attachments/image-ff252619-a081-4c04-8cb3-7f98a1f5ecfb.png =500x)
  
*Anmerkung: In diesem Fall heißt der root-Ordner "DigitalInventory" sollte jedoch bei Ihnen "StudienprojektMasterWIF" heißen*

12. Nun sollte sich im Projektmappen-Explorer die Teilprojekte der Applikation laden und folgendermaßen aussehen:
![image.png](/.attachments/image-f4038ca7-54e7-4b67-a141-571f78a864b9.png =500x)

13. Nun kann die Applikation durch drücken auf die Taste F5 oder mithilfe von folgendem Button (siehe Grafik) gestartet werden:
![image.png](/.attachments/image-453200b7-fa7c-4b4a-8609-4ea89c1bdda9.png)
14. Der Browser sollte nun automatisch starten und auf "localhost:4435" die Applikation anzeigen (siehe Grafik)

![image.png](/.attachments/image-f94e3005-b059-4d7f-b6b1-d2c8367a8e17.png =500x)

15. Sollte es beim Starten der Applikation per "IIS Express" Probleme geben, dann im Dropdown-Menü des Startknopfs auf "InventoryOfThings" wechseln
![image.png](/.attachments/image-ad0d4f4c-8208-403e-a2e0-e30260ed5675.png =500x)

  


<div style="margin-top: 500px"></div>

Notwendige Schritte:
1. Installiere .NET Sdk 2.1.701 [Download](https://dotnet.microsoft.com/download/dotnet-core/2.1)
2. Installiere Visual Studio 2019 Community [Download](https://visualstudio.microsoft.com/de/downloads/?utm_medium=microsoft&utm_source=docs.microsoft.com&utm_campaign=button+cta&utm_content=download+vs2019&rr=https%3A%2F%2Fdocs.microsoft.com%2Fde-de%2Fvisualstudio%2Fide%2Fwhats-new-visual-studio-2019%3Fview%3Dvs-2019)
4. Installiere Sql Server
3. Installiere Git (z.B. Git for Windows) [Download](https://git-scm.com/)
4. Starte Programm "Git bash" per Rechtsklick im gewünschten Speicherort für das Projekt
3. Der Quellcode kann mit folgenden Optionen heruntergeladen werden:
  * Falls bereits auf Azure DevOps "Git credentials" erstellt wurden, kann folgender Befehl in "Git bash" eingeben werden:

    `git clone git@ssh.dev.azure.com:v3/master-if/Studienprojekt%20Master%20WIF/Studienprojekt%20Master%20WIF inventoryofthings`
  * Alternativ kann der Quellcode auch mittels folgender Eingabe in die "Git bash" heruntergeladen werden (_Nachteil: bei jedem Push- oder Pull- Vorgang muss erneut Nutzername und Passwort eingegeben werden, außer diese sind mittels dem git-credential-store gespeichert worden_):

      `https://master-if@dev.azure.com/master-if/Studienprojekt%20Master%20WIF/_git/Studienprojekt%20Master%20WIF`
  * Falls Visual Studio 2019 installiert ist, kann der Quellcode über dieses Tool ebenfalls heruntergeladen werden. Dieser Prozess wird über Azure DevOps gestartet und wird anhand dieser Grafiken beschrieben:
  ---
  ![Getting started 1](../../../Images/getting_started_1.PNG)

Gehe auf [Link](https://dev.azure.com/master-if/_git/Studienprojekt%20Master%20WIF)

Klicke auf den Tab "Repos"
Klicke auf den Button rechts oben namens "Clone"

---
Nun sollte sich folgendes Fenster öffnen
![Getting started 2](../../../Images/getting_started_2.PNG)

Klicke auf "Clone in Visual Studio"

  Akzeptiere alle Warnungen

  _Es sollte sich Visual Studio öffnen_

 Im Anschließenden Dialog einfach den gleichen Benutzeraccount wie bei Azure DevOps eingeben mitsamt dem dazugehörigen Passwort

 Im nächsten Dialog nochmal den Speicherort für das Projekt prüfen und auf "verbinden" klicken

 Das Projekt sollte anschließend heruntergeladen werden

---

Diese Schritte nur machen wenn der Quellcode erfolgreich runtergeladen werden konnte!

4. Navigiere zum Speicherort des Projekts (_der Ordner sollte "InventoryOfThings", ist dies nicht der Fall, dann den Ordner in "InventoryOfThings" umbennen!_)
5. Im Ordner "InventoryOfThings/source" sollten sich drei Unterordner befinden

| Ordnername        | Inhalt           |
| ------------- |:-------------:|
| Code     | beinhaltet sämtlichen Programmcode des Projektes und ist von primären Interesse für die Entwickler |
| Images      | Hier werden hauptsächlich alle Bilder gespeichert, welche vom Wiki zur Illustration benötigt werden       |
| Wiki | hier befinden sich die Markdown-Dateien, aus welcher die Dokumentation auf Azure DevOps generiert wird     |

Zur lokalen Ausführung des Quellcodes folgende Schritte beachten:


6. Navigiere zu "InventoryOfThings\source\Code\InventoryOfThings"
7. Im aktuellen Ordner sollte sich folgende Datei befinden: "InventoryOfThings.sln"
8. Doppelklick auf diese Datei um diese mit Visual Studio 2019 auszuführen
9. Visual Studio sollte nun mithilfe dieser Projektdatei (_sln steht für "solution_) die gesamte Projektmappe mit allen Haupt- und Hilfsprojekten laden.
10. Drücke "F5" oder "Strg + F5" um den Quellcode auszuführen
11. Die Ausführung kann eine Weile dauern, da erst alle nötigen Abhängigkeiten (_nuget packages_) runtergeladen werden und der Quellcode kompiliert werden muss
12. Falls alles funktioniert hat sollte der Browser starten und die Startseite von InventoryOfThings anzeigen