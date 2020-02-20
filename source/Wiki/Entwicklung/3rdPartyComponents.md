# Liste und Beschreibung der verwendeten 3rd Party Komponenten

## Einleitung

Im folgenden werden die wichtigsten "3rd Party Componenten" d.h. externe Code-Libraries genannt welche dieses Projekt verwendet. 

Eine ausführlichere Liste findet sich im Ordner "Sicherheitsreports" im Git-Repo [[Link](https://dev.azure.com/master-if/_git/Studienprojekt%20Master%20WIF?path=%2Fsource%2FSicherheitsreports&version=GBmaster)] in Form von Reports der Tools "Whitesource Bolt" [[Link zu Homepage](https://bolt.whitesourcesoftware.com/)] und "OWASP dependency Check" [[Link zu Homepage](https://owasp.org/www-project-dependency-check/)]

Die wichtigsten OpenSource Libraries im Überblick:


|Name|Beschreibung|Quelle| 
|--|--|--| 
| jQuery.scannerdetection.js | Javascript-Datei welche erkennt ob Tastatur-Eingaben von einem Menschen oder einem QR-Code Scanner kommen |[Link](https://github.com/kabachello/jQuery-Scanner-Detection)  | 
| MatBlazor | Implementation der Google Material Design Richtlinien für Blazor und Bereitstellung von "out-of-the-box" UI-Elementenwie z.B. Pop-ups  | [Link](https://www.matblazor.com/) |
| Fluxor | Redux-Implementation für Blazor welche das "State-Management" der Applikation zentral steuert/ verwaltet | [Link](https://github.com/mrpmorris/blazor-fluxor) |
| GridBlazor | Wird verwendet um Transaktionen, Items und Container in einer sortier- und filterbaren Liste/ Tabelle anzuzeigen | [Link](https://github.com/gustavnavar/Grid.Blazor) |
| WebEssentials.AspNetCore.PWA | Erweitert Applikationen um die Eigenschaften einer "Progressive Web App" und kann dadurch z.B. auf dem Raspberry Pi "installiert" bzw. im Vollbild ausgeführt werden => Aktuell werden nur die minimalsten Funktionen genutzt | [Link](https://github.com/madskristensen/WebEssentials.AspNetCore.ServiceWorker) |
| Entity Framework Core | Fungiert als Schnittstelle zur Datenbank und ermöglicht durch Autogenerierung und -ausführung von SQL Statements die "Code first"-Vorgehensweise d.h. Datebank wird z.B. mittels Angabe von C#-Klassen passend aufgebaut. | [Link](https://docs.microsoft.com/de-de/ef/core/) |
| System.IO.Ports | Diese Bibliothek wird verwendet um Daten im .Net Core Backend zu empfangen welche mittels serieller Schnittstelle z.B. per Arduino Uno gesendet wurden | [Link](https://docs.microsoft.com/de-de/dotnet/api/system.io.ports.serialport?view=netframework-4.8) |




1. 
2. [PWA.Essentials](https://github.com/madskristensen/WebEssentials.AspNetCore.ServiceWorker)
3. [Swagger](https://docs.microsoft.com/de-de/aspnet/core/tutorials/getting-started-with-swashbuckle?view=aspnetcore-2.2&tabs=visual-studio)

## Hinweise für Entwicklung

|Name | Beschreibung|
|---|---|
|jQuery-Scanner-Detection|Wenn man folgenden Befehl in die Konsole der Entwicklertools vom jeweiligen Webbrowser eingibt, dann kann man die Eingabe(input) eines "echten" Scanners simulieren `$(document).scannerDetection('ac7da594-fa8e-4770-9a62-4d08bbeb7304');`|
