**Alternativlösungen für Druck von QR Codes (Task 50)**

_Erster Ansatz:_

Drucken von QR Codes mit Hilfe eines speziellen Etikettendruckers
Betreiben einer Analyse welche Drucker dafür in Frage kommen würden
Grundsätzlich gibt es zwar Drucker, die für kleine Etikettengrößen mit einer Breite von ca. 1,5 bis 2 cm geeignet wären (aufgrund variabel einstellbarer Breite), jedoch müsste man die Etiketten dann auch in der Breite zuschneiden
Andere Drucker haben auch feste Größen in diesem Bereich, jedoch war nicht klar ob diese auch für QR Codes geeignet wären

Grundsätzlich würde ein extra Etikettendrucker mit guter Qualität und Features wie z. B. Bluetooth und WLAN Anbindung auch viel Geld kosten (100 bis 200 €), daher wurden während des Sprints Alternativen zur Anschaffung eines extra Druckers analysiert

_Alternative 1:_

Erstellen von QR Codes und Vergabe des Druckauftrags an dafür spezialisierte Unternehmen
Problem: Kostentechnisch nicht sinnvoll (Kosten würden bei einer großen Menge an QR Codes schon bis zu 500 € betragen)

_Alternative 2:_

Drucken der QR Codes mit einem gewöhnlichem Laserdrucker auf dafür geeigneten, sich auf einer Größe von DIN A4 befindenden Etiketten
Für die Erstellung des zu verwendenden Dokuments werden Features von Word verwendet, wodurch mit einer einfachen Vorlage und der Verwendung von Excel die einzelnen QR Codes in ein Word Dokument eingefügt und anschließend gedruckt werden können
Dieses Vorgehen muss jedoch noch getestet werden

_Fazit:_

Alternative 1 ist nicht sinnvoll
Alternative 2 wäre vermutlich die beste Lösung, da keine zusätzlichen HW Kosten für den Drucker anfallen 

---
Als Lösung wurde vorerst beschlossen, die QR Codes manuell zu erstellen, in Word o.Ä. einzufügen und von dort aus zu drucken. Funktionierende Alternativlösungen können in einem späteren Verlauf definiert werden.
