TESTS – Frosty Targets

P06-Spiel testen, Fehler beheben und dokumentieren:

Getestet im Play Mode (Unity 6000.3.24f1) am: 02.12.2026
Getestet von: Graus Anna

Testfälle:
1. Punktewerte: Snowman, Pinguin und IceCube treffen.
--> **Erwartet: Snowman +10, Pinguin +20, IceCube -10. Jedes Ziel spielt seinen eigenen Sound und wird beim Treffer größer und verschwindet.
--> **Tatsächlich: Snowman +10, Pinguin +20, IceCube -10. Jedes Ziel spielt seinen eigenen Sound und wird beim Treffer größer und verschwindet.
--> **Ergebnis: Keine Fehler!

2. Spawn-Verteilung: Eine ganze Runde spielen und schauen, welche Ziele wie oft kommen.
--> **Erwartet: Snowman kommt am öftesten (ca. 60%), IceCube öfter (ca. 30%), Pinguin nur selten (ca. 10%).
--> **Tatsächlich: Snowman kommt am öftesten (ca. 60%), IceCube öfter (ca. 30%), Pinguin nur selten (ca. 10%).
--> **Ergebnis: Keine Fehler!

3. Bewegung: Die Ziele beobachten und während der Bewegung anklicken.
--> **Erwartet: Die Ziele fliegen in eine zufällige Richtung, prallen am Rand ab und bleiben im Spielfeld. Man kann sie auch in Bewegung treffen. Pinguin ist am schnellsten, Snowman am 		langsamsten.
--> **Tatsächlich: Die Ziele fliegen in eine zufällige Richtung, prallen am Rand ab und bleiben im Spielfeld. Man kann sie auch in Bewegung treffen. Pinguin ist am schnellsten, Snowman 		am langsamsten.
--> **Ergebnis: Keine Fehler!

4. Countdown: Die Zeit bis 0 ablaufen lassen.
--> **Erwartet: Der Countdown zählt von 60 runter. Bei 0 kommen keine neuen Ziele mehr, die alten verschwinden und der Ergebnistext und der Neustart Button erscheinen.
--> **Tatsächlich: Der Countdown zählt von 60 runter. Bei 0 kommen keine neuen Ziele mehr, die alten verschwinden und der Ergebnistext und der Neustart Button erscheinen.
--> **Ergebnis: Keine Fehler!

5. Neustart: Nach dem Spielende auf "Neustart" klicken.
--> **Erwartet: Die Zeit ist wieder auf 60, die Punkte auf 0, der Button und das "Gewonnen" verschwinden und es kommen wieder Ziele.
--> **Tatsächlich: Die Zeit ist wieder auf 60, die Punkte auf 0, der Button und das "Gewonnen" verschwinden und es kommen wieder Ziele.
--> **Ergebnis: Keine Fehler!

6. Grenzfall - Treffer genau beim Zeitablauf: In der letzten Sekunde und genau bei 0 auf ein Ziel klicken.
--> **Erwartet: Treffer vor 0 zählen noch. Sobald die Zeit auf 0 ist zählt kein Klick mehr (keine Punkte, kein Sound) und es kommt kein Fehler in der Console.
--> **Tatsächlich: Treffer vor 0 zählen noch. Sobald die Zeit auf 0 ist zählt kein Klick mehr (keine Punkte, kein Sound) und es kommt kein Fehler in der Console.
--> **Ergebnis: Keine Fehler!

7. Grenzfall - Siegbedingung: Eine Runde mit mindestens 350 Punkten beenden (zum Testen kann man "Score To Win" im Inspector kurz runtersetzen).
--> **Erwartet: Ab 350 Punkten steht beim Ergebnis "gewonnen!" und das "Gewonnen" Bild erscheint. Unter 350 steht "(Ziel: 350)" und es kommt kein "Gewonnen".
--> **Tatsächlich: Ab 350 Punkten steht beim Ergebnis "gewonnen!" und das "Gewonnen" Bild erscheint. Unter 350 steht "(Ziel: 350)" und es kommt kein "Gewonnen".
--> **Ergebnis: Keine Fehler!

8. Frische Projektöffnung: Unity schließen, das Projekt über den Unity Hub neu öffnen, die ShootingScene öffnen und Play drücken.
--> **Erwartet: Das Spiel startet ohne rote Fehler in der Console.
--> **Tatsächlich: Das Spiel startet ohne rote Fehler in der Console.
--> **Ergebnis: Keine Fehler!

Gefundene Fehler:
- Bei den Testfällen wurde kein Fehler gefunden.