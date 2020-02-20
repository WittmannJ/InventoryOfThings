Für den Umgang mit dem verwendeten TEEMI Scanner ist das zugehörige Nutzerhandbuch grundsätzlich in den Schränken des IoT Labors in der zugehörigen Verpackung hinterlegt. Dort sind verschiedene Anweisungen zur Konfiguration des Scanners im Falle eines Resets enthalten.

Falls der Scanner jedoch aus unerfindlichen Gründen die QR Codes nicht richtig erfassen kann, soll bei der Einstellung des Scanners wie folgt forgegangen werden:
* Scanner via Cradle mit dem Raspberry Pitop verbinden
* Folgenden QR-Code einscannen:

![grafik.png](/.attachments/grafik-503108f7-57a2-4486-b693-e230d9a6f4fb.png =500x)

Falls es weiterhin zu irgendwelchen Problemen kommt, steht der TEEMI Support mit einer Reaktionszeit innerhalb von 24 Stunden zur Verfügung:
* support@teemistore.com

## Hinweise für Entwicklung

Wenn man folgenden Befehl in die Konsole der Entwicklertools vom jeweiligen Webbrowser eingibt, dann kann man die Eingabe(input) eines "echten" Scanners simulieren: 

`$(document).scannerDetection('ac7da594-fa8e-4770-9a62-4d08bbeb7304');`
