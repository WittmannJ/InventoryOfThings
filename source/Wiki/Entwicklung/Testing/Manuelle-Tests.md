Neben den automatisierten Tests wurden auch die Funktionen der Anwendung manuell getestet.

Die aufgetretenen Bugs wurden anschließend als Bug im aktuellen Sprint festgehalten und behoben. Jeder in Azure angelegte Bug enthält auch eine kurze Beschreibung, wie der Bug aufgetreten ist; und was bei dem Bug passiert (Systemabsturz, falsches Fehlerhandling etc.).



#Durchgeführte Tests:

Gesetzte Ausgangsinformationen:

Definition/Verständnis:

* Parent: Eine Ebene höher (Schrank (höchste Ebene) -> Regal -> Container -> Produkt)

* Container: Aufbewahrungsbox für Produkte

* Product: Hardware im IoT Lab

## Container Tests:
<table>
  <tr>
    <td>Operationstyp</td>
    <td>Testbeschreibung</td>
    <td>Funktioniert / Funktioniert nicht</td>
    <td>Kommentar</td>
  </tr>
  <tr>
    <td>Create</td>
    <td>ParentQR darf kein QR von einem Product sein</td>
    <td>Funktioniert</td>
    <td></td>
  </tr>
  <tr>
    <td>Create</td>
    <td>ParentQR darf kein "nicht vorhandener" Container sein</td>
    <td>Funktioniert</td>
    <td></td>
  </tr>
  <tr>
    <td>Create</td>
    <td>ContainerQR und ParentQR dürfen nicht gleich sein</td>
    <td>Funktioniert</td>
    <td></td>
  </tr>
  <tr>
    <td>Create</td>
    <td>ContainerQR darf kein QR von einem Product sein</td>
    <td>Funktioniert</td>
    <td></td>
  </tr>
  <tr>
    <td>Create</td>
    <td>ContainerQR darf nicht im falschen Format sein</td>
    <td>Funktioniert</td>
    <td></td>
  </tr>
  <tr>
    <td>Create</td>
    <td>ParentQR darf nicht im falschen Format sein</td>
    <td>Funktioniert</td>
    <td></td>
  </tr>
  <tr>
    <td>Create</td>
    <td>ContainerQR darf keine empty GUID sein</td>
    <td>Funktioniert</td>
    <td></td>
  </tr>
  <tr>
    <td>Create</td>
    <td>ParentQR darf keine empty GUID sein</td>
    <td>Funktioniert</td>
    <td></td>
  </tr>
  <tr>
    <td>Edit</td>
    <td>ParentQR darf kein QR von einem Product sein</td>
    <td>Funktioniert</td>
    <td></td>
  </tr>
  <tr>
    <td>Edit</td>
    <td>ContainerQR darf kein QR von einem Product sein</td>
    <td>Funktioniert</td>
    <td></td>
  </tr>
  <tr>
    <td>Edit</td>
    <td>ParentQR darf kein "nicht vorhandener" Container sein</td>
    <td>Funktioniert</td>
    <td></td>
  </tr>
  <tr>
    <td>Edit</td>
    <td>ContainerQR darf nicht im falschen Format sein</td>
    <td>Funktioniert</td>
    <td></td>
  </tr>
  <tr>
    <td>Edit</td>
    <td>ParentQR darf nicht im falschen Format sein</td>
    <td>Funktioniert</td>
    <td></td>
  </tr>
  <tr>
    <td>Edit</td>
    <td>ParentQR kann geändert werden</td>
    <td>Funktioniert</td>
    <td></td>
  </tr>
  <tr>
    <td>Edit</td>
    <td>ContainerQR kann geändert werden</td>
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
    <td>ContainerQR darf keine empty GUID sein</td>
    <td>Funktioniert</td>
    <td></td>
  </tr>
  <tr>
    <td>Edit</td>
    <td>ParentQR darf keine empty GUID sein</td>
    <td>Funktioniert</td>
    <td></td>
  </tr>
  <tr>
    <td>Edit</td>
    <td>ContainerQR und ParentQR dürfen nicht gleich sein</td>
    <td>Funktioniert</td>
    <td></td>
  </tr>
  <tr>
    <td>Edit</td>
    <td>Zwei unterschiedliche Container dürfen nicht den jeweils anderen als Parent referenzieren (dependency loop)</td>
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
</table>

