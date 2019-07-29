#Lokale Entwicklung
*Dieses Dokument soll dem Entwickler dabei helfen lokal am Code arbeiten zu können*


Verwendete Technologien:
* Dotnet Core 2.1.701
* Sqlite/ SqlServer
* Razor Pages

Notwendige Schritte:
1. Installiere .NET Sdk 2.1.701 [Download](https://dotnet.microsoft.com/download/dotnet-core/2.1)
2. Installiere Visual Studio 2019 Community [Download](https://visualstudio.microsoft.com/de/downloads/?utm_medium=microsoft&utm_source=docs.microsoft.com&utm_campaign=button+cta&utm_content=download+vs2019&rr=https%3A%2F%2Fdocs.microsoft.com%2Fde-de%2Fvisualstudio%2Fide%2Fwhats-new-visual-studio-2019%3Fview%3Dvs-2019)
3. Installiere Git (z.B. Git for Windows) [Download](https://git-scm.com/)
4. Starte Programm "Git bash" per Rechtsklick im gewünschten Speicherort für das Projekt
3. Der Quellcode kann mit folgenden Optionen heruntergeladen werden:
  * Falls bereits auf Azure DevOps "Git credentials" erstellt wurden, kann folgender Befehl in "Git bash" eingeben werden:

    `git clone git@ssh.dev.azure.com:v3/master-if/Studienprojekt%20Master%20WIF/Studienprojekt%20Master%20WIF inventoryofthings`
  * Alternativ kann der Quellcode auch mittels folgender Eingabe in die "Git bash" heruntergeladen werden (_Nachteil: bei jedem Push- oder Pull- Vorgang muss erneut Nutzername und Passwort eingegeben werden, außer diese sind mittels dem git-credential-store gespeichert worden_):

      `https://master-if@dev.azure.com/master-if/Studienprojekt%20Master%20WIF/_git/Studienprojekt%20Master%20WIF`
  * Falls Visual Studio 2019 installiert ist, kann der Quellcode über dieses Tool ebenfalls heruntergeladen werden. Dieser Prozess wird über Azure DevOps gestartet und wird anhand dieser Grafiken beschrieben:
4. cd inventoryofthings
5. cd source
6. cd Code
7. cd inventoryofthings
8. öffne "InventoryOfThings.sln" mit visual studio 2019
9. Drücke Strg+F5 um die App zu starten