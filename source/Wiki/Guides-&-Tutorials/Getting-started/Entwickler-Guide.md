# Lokale Entwicklung (klassisch)
Dieses Dokument soll dem Entwickler dabei helfen:  
1. alle notwendigen Abhängigkeiten und Tools auf seinem Computer zu installieren *(technische Vorraussetzungen)*
2. den Quellcode herunterzuladen
3. den Quellcode lokal auszuführen
4. Rfid-Funktionalität der App mittels Emulator testen


## 1. Technische Voraussetzungen
folgende minimale Abhängigkeiten müssen installiert sein:
* .Net Core 3.1.101 (64-bit) [Link](https://dotnet.microsoft.com/download/dotnet-core/thank-you/sdk-3.1.101-windows-x64-installer)
* Visual Studio Community (64-bit) [Link](https://visualstudio.microsoft.com/thank-you-downloading-visual-studio/?sku=Community&rel=16) mit dem "Workload" "ASP.NET und Webentwicklung" (siehe Grafik)
![image.png](/.attachments/image-2b62dbe1-6df6-4c11-a171-744611c4ddc4.png)

für ein umfangreiches Testen wird darüberhinaus noch folgendes benötigt:
1. VSPE (32bit)
2. termission (Einfach die ".msi"-Datei herunterladen und ausführen)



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