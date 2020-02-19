#Alternativlösungen für Druck von QR Codes (Task 50)

##Erster Ansatz Task 598:

Drucken von QR Codes mit Hilfe eines speziellen Etikettendruckers
Betreiben einer Analyse welche Drucker dafür in Frage kommen würden
Grundsätzlich gibt es zwar Drucker, die für kleine Etikettengrößen mit einer Breite von ca. 1,5 bis 2 cm geeignet wären (aufgrund variabel einstellbarer Breite), jedoch müsste man die Etiketten dann auch in der Breite zuschneiden
Andere Drucker haben auch feste Größen in diesem Bereich, jedoch war nicht klar ob diese auch für QR Codes geeignet wären

Grundsätzlich würde ein extra Etikettendrucker mit guter Qualität und Features wie z. B. Bluetooth und WLAN Anbindung auch viel Geld kosten (100 bis 200 €), daher wurden während des Sprints Alternativen zur Anschaffung eines extra Druckers analysiert

##Alternative 1:

Erstellen von QR Codes und Vergabe des Druckauftrags an dafür spezialisierte Unternehmen
Problem: Kostentechnisch nicht sinnvoll (Kosten würden bei einer großen Menge an QR Codes schon bis zu 500 € betragen)

##Alternative 2:

Drucken der QR Codes mit einem gewöhnlichem Laserdrucker auf dafür geeigneten, sich auf einer Größe von DIN A4 befindenden Etiketten
Für die Erstellung des zu verwendenden Dokuments werden Features von Word verwendet, wodurch mit einer einfachen Vorlage und der Verwendung von Excel die einzelnen QR Codes in ein Word Dokument eingefügt und anschließend gedruckt werden können
Dieses Vorgehen muss jedoch noch getestet werden

##Fazit:

Alternative 1 ist nicht sinnvoll
Alternative 2 wäre vermutlich die beste Lösung, da keine zusätzlichen HW Kosten für den Drucker anfallen 

---
##Task 599: 
Als Lösung wurde vorerst beschlossen, die QR Codes manuell zu erstellen, in Word o.Ä. einzufügen und von dort aus zu drucken. Funktionierende Alternativlösungen können in einem späteren Verlauf definiert werden.

---
##Allgemein: 

Gewöhnliche Etikettendrucker mit einer passenden Auflösung für gute Qualität (min. 200 dpi)
Eignung für kleine Etikettenbreiten (1 - 2 cm)

##Modelle:
Folgende Modelle wurden analysiert:

https://www.amazon.de/Brother-P-touch-Etikettendrucker-schwarz-silber/dp/B001FQL2HI/ref=sr_1_4?hvadid=184623540906&hvdev=c&hvlocphy=9042479&hvnetw=g&hvpos=1o2&hvqmt=e&hvrand=9358614327189755304&hvtargid=kwd-48241281675&keywords=qr+code+drucker&qid=1557090267&s=gateway&sr=8-4
o   https://www.brother.de/alte-geraete/beschriftungsgeraete/ql-570

https://www.amazon.de/Brother-P-Touch-QL-500-BW-Etikettendrucker/dp/B002V4I8TI/ref=sr_1_5?hvadid=184623540906&hvdev=c&hvlocphy=9042479&hvnetw=g&hvpos=1o2&hvqmt=e&hvrand=9358614327189755304&hvtargid=kwd-48241281675&keywords=qr+code+drucker&qid=1557090818&s=gateway&sr=8-5
o   https://www.brother.de/alte-geraete/beschriftungsgeraete/ql-500

https://www.amazon.de/Brother-QL700-Original-Etikettendrucker/dp/B0083WHWGM/ref=sr_1_6?hvadid=184623540906&hvdev=c&hvlocphy=9042479&hvnetw=g&hvpos=1o2&hvqmt=e&hvrand=9358614327189755304&hvtargid=kwd-48241281675&keywords=qr+code+drucker&qid=1557091600&s=gateway&sr=8-6
o   https://www.brother.de/beschriftungsgeraete/ql-700

https://www.amazon.de/Brother-QL-820NWB-Netzwerk-Etikettendrucker-Rot-Schwarz-Druckfunktion-Schnittstellen/dp/B01MSA1JE6/ref=pd_sbs_229_6/262-8150807-1165927?_encoding=UTF8&pd_rd_i=B01MSA1JE6&pd_rd_r=82a0bd0e-6f80-11e9-bd12- 
o   https://www.brother.de/beschriftungsgeraete/ql-820nwb
