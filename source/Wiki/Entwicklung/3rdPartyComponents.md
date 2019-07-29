# 3rd Party components

folgende 3rd Party Components befinden sich in diesem Projekt (_Fokus erstmal auf außergewöhnliche Komponenten..also nicht sowas wie Entity Framework_)


1. [jQuery-Scanner-Detection](https://github.com/kabachello/jQuery-Scanner-Detection)
2. [PWA.Essentials](https://github.com/madskristensen/WebEssentials.AspNetCore.ServiceWorker)
3. [Swagger](https://docs.microsoft.com/de-de/aspnet/core/tutorials/getting-started-with-swashbuckle?view=aspnetcore-2.2&tabs=visual-studio)

Hinweise für Entwicklung

|Name | Beschreibung|
|---|---|
|jQuery-Scanner-Detection|Wenn man folgenden Befehl in die Konsole der Entwicklertools vom jeweiligen Webbrowser eingibt, dann kann man die Eingabe(input) eines "echten" Scanners simulieren `$(document).scannerDetection('ac7da594-fa8e-4770-9a62-4d08bbeb7304');`|
| Swagger | Nachdem die App gestartet ist, findet man die API-Dokumentation unter folgendem Link (_ausgehend von Root-URL_): `/swagger` also zum Beispiel `https://localhost:5001/swagger`