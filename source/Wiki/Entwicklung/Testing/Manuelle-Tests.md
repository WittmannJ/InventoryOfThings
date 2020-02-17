Nachdem softwareseitig getestet wurde, wurden auch die Funktionen in der Anwendung getestet.

Die praktischen Tests wurden in einem Dokument in Google Drive festgehalten:

https://docs.google.com/document/d/1F6AhwBb3b9z8oMI8D_XPz_k4PKL_Zbe-R9o3yriNNf4/edit#heading=h.gks64hx2exoo

Die aufgetretenen Bugs wurden anschließend als Bug im aktuellen Sprint festgehalten und behoben. Jeder in Azure angelegte Bug enthält auch eine kurze Beschreibung, wie der Bug aufgetreten ist; und was bei dem Bug passiert (Systemabsturz, falsches Fehlerhandling etc.).

Nach dem Testen der CRUD Operatoren wurde auch der Ausleihprozess über den RFID Reader getestet. Dort aufgetretene Bugs wurden direkt als Bug in Azure angelegt und behoben.

**Inhalt des Google Docs:**

Gesetzte Ausgangsinformationen:

Definition/Verständnis:

* Parent: Eine Ebene höher (Schrank (höchste Ebene) -> Regal -> Container -> Produkt)

* Container: Aufbewahrungsbox für Produkte

* Product: Produkte

<table>
  <tr>
    <td>CRUD</td>
    <td>Testbeschreibung</td>
    <td>Funktioniert / Funktioniert nicht</td>
    <td>Kommentar</td>
  </tr>
  <tr>
    <td>Create</td>
    <td>ParentQR ist ein Product</td>
    <td>Funktioniert</td>
    <td></td>
  </tr>
  <tr>
    <td>Create</td>
    <td>ParentQR von einem nicht vorhandenem Container</td>
    <td>Funktioniert</td>
    <td></td>
  </tr>
  <tr>
    <td>Create</td>
    <td>Container QR und Parent QR dürfen nicht gleich sein!</td>
    <td>Funktioniert</td>
    <td></td>
  </tr>
  <tr>
    <td>Create</td>
    <td>ParentQR ist ein Product</td>
    <td>Funktioniert</td>
    <td></td>
  </tr>
  <tr>
    <td>Create</td>
    <td>QR of container ist ein Product</td>
    <td>Funktioniert</td>
    <td></td>
  </tr>
  <tr>
    <td>Create</td>
    <td>ParentQR von einem nicht vorhandenem Container</td>
    <td>Funktioniert</td>
    <td></td>
  </tr>
  <tr>
    <td>Create</td>
    <td>Falsches QR Format für Container QR</td>
    <td>Funktioniert</td>
    <td></td>
  </tr>
  <tr>
    <td>Create</td>
    <td>Falsches QR Format für ParentContainer QR</td>
    <td>Funktioniert</td>
    <td></td>
  </tr>
  <tr>
    <td>Create</td>
    <td>ParentContainer wird richtig zugeordnet</td>
    <td>Funktioniert</td>
    <td></td>
  </tr>
  <tr>
    <td>Create</td>
    <td>QR für container ist empty</td>
    <td>Funktioniert</td>
    <td></td>
  </tr>
  <tr>
    <td>Create</td>
    <td>QR für Parent of container is empty</td>
    <td>Funktioniert</td>
    <td></td>
  </tr>
  <tr>
    <td>Create</td>
    <td>QRs enthalten Sonderzeichen</td>
    <td>Funktioniert</td>
    <td></td>
  </tr>
  <tr>
    <td>Edit</td>
    <td>ParentQR ist ein Product</td>
    <td>Funktioniert</td>
    <td></td>
  </tr>
  <tr>
    <td>Edit</td>
    <td>QR of container ist ein Product</td>
    <td>Funktioniert</td>
    <td></td>
  </tr>
  <tr>
    <td>Edit</td>
    <td>ParentQR von einem nicht vorhandenem Container</td>
    <td>Funktioniert</td>
    <td></td>
  </tr>
  <tr>
    <td>Edit</td>
    <td>Falsches QR Format für Container QR</td>
    <td>Funktioniert</td>
    <td></td>
  </tr>
  <tr>
    <td>Edit</td>
    <td>Falsches QR Format für ParentContainer QR</td>
    <td>Funktioniert</td>
    <td></td>
  </tr>
  <tr>
    <td>Edit</td>
    <td>Neuer ParentContainer wird richtig zugeordnet</td>
    <td>Funktioniert</td>
    <td></td>
  </tr>
  <tr>
    <td>Edit</td>
    <td>Neue QR für den Container wird richtig zugeordnet</td>
    <td>Funktioniert</td>
    <td></td>
  </tr>
  <tr>
    <td>Edit</td>
    <td>Container in einen anderen Container umhängen</td>
    <td>Funktioniert</td>
    <td></td>
  </tr>
  <tr>
    <td>Edit</td>
    <td>QR für container ist empty</td>
    <td>Funktioniert</td>
    <td></td>
  </tr>
  <tr>
    <td>Edit</td>
    <td>QR für Parent of container is empty</td>
    <td>Funktioniert</td>
    <td></td>
  </tr>
  <tr>
    <td>Edit</td>
    <td>Container QR und Parent QR dürfen nicht gleich sein! (beide Richtungen)</td>
    <td>Funktioniert</td>
    <td></td>
  </tr>
  <tr>
    <td>Edit</td>
    <td>Sonderzeichen in Container QR hinzufügen funktioniert nicht</td>
    <td>Funktioniert</td>
    <td></td>
  </tr>
  <tr>
    <td>Edit</td>
    <td>Container bereits direkt oder indirekt in einem anderen container enthalten ist dann kann dieser container nicht für jenen als parent fungieren</td>
    <td>Funktioniert</td>
    <td></td>
  </tr>
  <tr>
    <td>Delete</td>
    <td>Container mit Produkten kann nicht gelöscht werden</td>
    <td>Funktioniert</td>
    <td></td>
  </tr>
  <tr>
    <td>Delete</td>
    <td>Container der Parent von anderen Container ist, kann nicht gelöscht werden</td>
    <td>Funktioniert</td>
    <td></td>
  </tr>
  <tr>
    <td>Delete</td>
    <td>Container ohne Inhalt kann gelöscht werden</td>
    <td>Funktioniert</td>
    <td></td>
  </tr>
  <tr>
    <td></td>
    <td></td>
    <td></td>
    <td></td>
  </tr>
  <tr>
    <td></td>
    <td></td>
    <td></td>
    <td></td>
  </tr>
  <tr>
    <td></td>
    <td></td>
    <td></td>
    <td></td>
  </tr>
</table>


## Product

* Create

* Edit

* Delete

**Product:**

<table>
  <tr>
    <td>CRUD</td>
    <td>Testart</td>
    <td>Funktioniert / Funktioniert nicht</td>
    <td>Kommentar</td>
  </tr>
  <tr>
    <td>Create</td>
    <td>Element mit Menge 0 erstellen</td>
    <td>Funktioniert</td>
    <td></td>
  </tr>
  <tr>
    <td>Create</td>
    <td>QR Code für Produkt doppelt anlegen</td>
    <td>Funktioniert</td>
    <td></td>
  </tr>
  <tr>
    <td>Create</td>
    <td>Hohe Menge wie z.B. 99999 eingeben</td>
    <td>Funktioniert</td>
    <td></td>
  </tr>
  <tr>
    <td>Create</td>
    <td>QR Code für Produkt und Container gleich</td>
    <td>Funktioniert</td>
    <td></td>
  </tr>
  <tr>
    <td>Create</td>
    <td>Nicht vorhandenen Container verwenden</td>
    <td>Funktioniert</td>
    <td></td>
  </tr>
  <tr>
    <td>Create</td>
    <td>Kommazahl als Menge</td>
    <td>Funktioniert</td>
    <td></td>
  </tr>
  <tr>
    <td>Create</td>
    <td>Negative Zahl als Menge</td>
    <td>Funktioniert</td>
    <td></td>
  </tr>
  <tr>
    <td>Edit</td>
    <td>Menge auf 0 ändern</td>
    <td>Funktioniert</td>
    <td></td>
  </tr>
  <tr>
    <td>Edit</td>
    <td>Menge negativ ändern</td>
    <td>Funktioniert</td>
    <td></td>
  </tr>
  <tr>
    <td>Edit </td>
    <td>Menge auf Komma ändern</td>
    <td>Funktioniert</td>
    <td></td>
  </tr>
  <tr>
    <td>Edit</td>
    <td>QR Code des Produkts ändern</td>
    <td>Funktioniert</td>
    <td></td>
  </tr>
  <tr>
    <td>Edit</td>
    <td>QR Code von Container ändern</td>
    <td>Funktioniert</td>
    <td></td>
  </tr>
  <tr>
    <td>Edit</td>
    <td>Große Zahl (99999)</td>
    <td>Funktioniert</td>
    <td></td>
  </tr>
  <tr>
    <td>Delete</td>
    <td>Löschen (1x drücken)</td>
    <td>Funktioniert</td>
    <td></td>
  </tr>
  <tr>
    <td>Delete</td>
    <td>Löschen mehrfach drücken</td>
    <td>Funktioniert</td>
    <td></td>
  </tr>
  <tr>
    <td>Delete</td>
    <td>Alle Buttons mehrfach anklicken</td>
    <td>Funktioniert</td>
    <td></td>
  </tr>
  <tr>
    <td></td>
    <td></td>
    <td></td>
    <td></td>
  </tr>
</table>


**Allgemein:**

<table>
  <tr>
    <td>Filter</td>
    <td>Jeden Filter anklicken</td>
    <td>Funktioniert</td>
    <td></td>
  </tr>
  <tr>
    <td>Suchfunktion</td>
    <td>Viele Zeichen</td>
    <td>Funktioniert</td>
    <td></td>
  </tr>
  <tr>
    <td></td>
    <td></td>
    <td></td>
    <td></td>
  </tr>
</table>

