# Liste und Beschreibung der verwendeten 3rd Party Komponenten

## Einleitung

Im folgenden werden die wichtigsten "3rd Party Componenten" d.h. externe Code-Libraries genannt welche dieses Projekt verwendet. 

Eine ausführlichere Liste findet sich im Ordner "Sicherheitsreports" im Git-Repo [[Link](https://dev.azure.com/master-if/_git/Studienprojekt%20Master%20WIF?path=%2Fsource%2FSicherheitsreports&version=GBmaster)] in Form von Reports der Tools "Whitesource Bolt" [[Link zu Homepage](https://bolt.whitesourcesoftware.com/)] und "OWASP dependency Check" [[Link zu Homepage](https://owasp.org/www-project-dependency-check/)]

Folgende 3rd Party Components befinden sich in diesem Projekt (_Fokus erstmal auf außergewöhnliche Komponenten - also nicht sowas wie Entity Framework Core_)


1. [jQuery-Scanner-Detection](https://github.com/kabachello/jQuery-Scanner-Detection)
2. [PWA.Essentials](https://github.com/madskristensen/WebEssentials.AspNetCore.ServiceWorker)
3. [Swagger](https://docs.microsoft.com/de-de/aspnet/core/tutorials/getting-started-with-swashbuckle?view=aspnetcore-2.2&tabs=visual-studio)

## Hinweise für Entwicklung

|Name | Beschreibung|
|---|---|
|jQuery-Scanner-Detection|Wenn man folgenden Befehl in die Konsole der Entwicklertools vom jeweiligen Webbrowser eingibt, dann kann man die Eingabe(input) eines "echten" Scanners simulieren `$(document).scannerDetection('ac7da594-fa8e-4770-9a62-4d08bbeb7304');`|
