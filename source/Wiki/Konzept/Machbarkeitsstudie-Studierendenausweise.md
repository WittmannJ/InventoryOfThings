# Machbarkeitsstudie Studierendenausweise

## Grundlegender Gedanke
Ziel der Untersuchung war es, herauszufinden, ob es möglich ist, die Studierendenausweise der Studierenden als Authentifizierungmittel für die Ausleihe zu verwenden. So wäre es das Ziel, dass bei jedem Ausleihvorgang ein Studierender seinen Ausweis auf einen Scanner legen müsste und die Ausleihe daraufhin mit einer eindeutig identifizierbaren Nummer verknüpft ist. So könnte im Notfall, falls ein ausgeliehenes Gerät nicht zurückgebracht wird, ermittelt werden, welcher Studierende dieses Gerät aktuell hat.

## Hintergründe zu den Studierendenausweisen
Das Prinzip hinter den Studierendenausweisen beruht auf folgenden Aspekten:
* Chipkarten vom Hersteller Legic mit höchster Sicherheitsstufe 
* Arbeiten mit RFID auf einer Frequenz von 13,56 MHz
* Beruht auf dem Master-Token-Prinzip, d. h. eine solche Chipkarte muss mit einer Taufkarte initialisiert werden, bevor sie verwendet werden kann genauso wie der Scanner zum Auslesen der ID
* Von einem speziell für diese Karten getauften Scanner wird die Bibliotheksnummer eines Studierenden ausgelesen
* Der von der Hochschule verwendetet Scanner zum Auslesen der Ausweise kostet laut Frau Foris (Leiterin IT-Service) ca. 350 € (Stand 2012)

## Prozess zur Definition einer geeigneten Vorgehensweise zur Einbindung der Studierndenausweisen in den Ausleihprozess
Grundsätzlich wäre es von Seiten der Hochschule bzw. von Frau Foris genehmigt gewesen, uns das Scannner-Model, das von der Hochschule für das Auslesen der Ausweise verwendet wird, zu bestellen und für den Auslesevorgang taufen zu lassen.

Die Product Owner dieses Projekts haben jedoch eine kostengünstigere Alternative als die Anschaffung des vergleichsweise teuren Scanners verlangt. So wurde untersucht, ob auch ein günstiger RFID Reader für unsere Zwecke zu verwenden wäre. Das Ergebnis dieser Untersuchung war zwar, dass andere RFID Reader auch eine eindeutige Nummer ausgeben, nämlich die Nummer des RFID Tags des Ausweises. Laut Frau Foris ist diese Nummer in keiner Datenbank der Hochschule gespeichert. Einen anderen Scanner als den bereits an der Hochschule für diesen Prozess verwendeten für unsere Zwecke taufen zu lassen, wäre aus rechtlichen Gründen äußerst kompliziert gewesen. 



