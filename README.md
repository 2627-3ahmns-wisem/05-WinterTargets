# Frosty Targets – 3AHMNS

Unity-Version: **6000.3.24f1**. Projekt: Frosty Targets.

## Projekt öffnen
1. Unity Hub öffnen, **Add project from disk** wählen und diesen Ordner auswählen.
2. Unity **6000.3.24f1** verwenden und den ersten Paketimport abwarten.
3. Szene `Assets/MyGame/Scenes/ShootingScene.unity` öffnen, **Play** drücken.
4. `Assets/MyGame/Scripts/GameManager.cs` und `Target.cs` untersuchen.

## Hinweis bei `UnityEngine.UI` / `Text`-Fehlern
Das Paket **Unity UI (uGUI)** ist unter `Packages/manifest.json` als `com.unity.ugui` eingetragen. Falls trotzdem CS0234 oder CS0246 erscheint: `Window > Package Management > Package Manager` öffnen und unter **In Project** prüfen, ob Unity UI geladen ist. Im Paketmanager **Refresh/Resolve** ausführen; gegebenenfalls Unity schließen und den Ordner `Library` löschen, dann erneut öffnen. Nicht die `using UnityEngine.UI`-Zeile entfernen: sie wird für die vorhandene Punkteanzeige gebraucht.

## Unterricht
Das vorhandene Spawning, der Score und der Sieg bei zehn Treffern sind **Ausgangscode**. Schüler:innen erweitern diese Mechaniken anhand der GitHub-Issues. Der Erstimport ist eine Ausgangsversion; keine Aufgaben sind vorweg implementiert.



## E00-Projekt untersuchen und Ausgangsversion dokumentieren:

Ablauf:
1. Das Spiel wir gestartet -> es werden an Zufalls Positionen Zielscheiben angezeigt und die Punktezahl liegt bei 0.
2. Der Spieler muss die Zielscheiben treffen (anklicken) -> nach dem Anklicken verschwinden die Zielscheiben und die Punkteanzahl steigt um 1. 
3. Wenn der Spieler 10 Zielscheiben getroffen hat stoppt das Spiel und der Text "Gewonnen" erscheint. Der Spieler kann jedoch (falls vorhanden) eine Zielscheibe die vor dem Spielende erschienen ist noch anklicken und damit 11 Punkte erreichen.

Bereits implementierte Funktionen: 
- Jede Sekunde erscheint eine neue Zielscheibe an einer zufälligen Position im Spielfeld.
- Eine Zielscheibe verschwindet nach 2 Sekunden von selbst, wenn sie nicht getroffen wurde. 
- Klickt man eine Zielscheibe an, verschwindet sie und der Punktestand steigt um 1. 
- Der Punktestand wird oben als Text angezeigt. 
- Bei jedem Mausklick wird ein Schuss Sound abgespielt. 
- Ab 10 Punkten erscheint der "Gewonnen" Text und es spawnen keine neuen Zielscheiben mehr. 

--> **Start() (GameManager): **Startet beim Spielbeginn des Spawnen, ´Spawn()` wird jede Sekunde aufgerufen.
--> **Start() (Target): **Sucht den GameManager und zerstört die Zielscheibe nach 2 Sekunden automatisch. 
--> **Update() (GameManager): **Läuft jeden Frame. Spielt bei jedem Linksklick den Schuss Sound und stoppt das Spawnen, wenn    				gewonnen wurde.
--> **Spawn() (GameManager): **Erzeugt eine neune Zielscheibe (Kopie von Prefab) an einer zufälligen Position im Spielfeld.
--> **OnMouseDown() (Target): ** Wird aufgerufen, wenn man die Zielscheibe anklickt. Erhöht den Punktestand und löscht die 				Zielscheibe.
- Zufallsposition: x zwischen -365 und 365, y zwischen -202 und 202 (Random.Range in Spawn()).
- Punkteanzeige: IncrementScore() erhöht score um 1 und zeigt den Wert in scoreText an.
- Siegbedingung: Ab score >= 10 wird win = true, das "Gewonnen" erscheint und das Spawnen stoppt.

Geplante Änderungen: 
- Zieltypen mit unterschiedlichen Punktewerten.
- Zieltypen mit festgelegten Wahrscheinlichkeiten erzeugen.
- Ziele bewegen sich während ihrer Lebensdauer
- Countdown und neue Spielende-Regeln
- Winterliches Design mit Sound und Trefferanimation
- Spiel testen, Fehler beheben und dokumentieren

Asset-Quellen und Lizenzen:

- Grafiken
1. Hintergrund (Winterlandschaft)- KI-generiertes Bild, gefunden auf Pinterest: **https://at.pinterest.com/pin/431149364343376776/**; hochskaliert mit upscale.media
2. Schneemann, Pinguin, Eisblock- selbst erstellt (mit KI-Unterstützung per Code gezeichnet

- Sounds
1. Treffer Schneemann (Schritt im Schnee)- Pixabay
2. Treffer Pinguin (Bonus)- Pixabay (gekürzt) 
3. Treffer Eisblock (Glas zerbricht)- Pixabay
4. Hintergrundmusik- Pixabay 
