using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public GameObject[] targets;        // mehrere Zieltypen (Prefabs)
    public GameObject parentOfTargets;
    public GameObject winSprite;        // "Gewonnen"-Bild
    public Text scoreText;
    public Text timeText;               // Anzeige Countdown
    public Text resultText;             // Ergebnis am Rundenende
    public GameObject restartButton;    // Neustart-Button
    public GameObject startMenu;        // Startmenue (Musik einstellen, dann Start)
    public Text comboText;              // Combo-Popup, das kurz in der Mitte erscheint

    public float roundTime = 60f;       // Dauer einer Runde in Sekunden
    public int scoreToWin = 350;        // ab so vielen Punkten ist die Runde gewonnen
    public int comboStart = 3;          // ab so vielen Treffern in Folge gibt es Bonus
    public int comboBonus = 5;          // Bonuspunkte pro Treffer waehrend der Combo
    public float comboTime = 2f;        // so viele Sekunden hat man Zeit fuer den naechsten Treffer

    [Header("Dynamischer Schwierigkeitsgrad")]
    public float startSpawnInterval = 1f;    // am Rundenbeginn: alle 1 s ein neues Ziel
    public float minSpawnInterval = 0.4f;    // Untergrenze: nie schneller als alle 0.4 s
    public float maxSpeedMultiplier = 2f;    // Obergrenze: Ziele hoechstens doppelt so schnell

    [Header("Nur zur Anzeige waehrend dem Spielen")]
    public float currentSpawnInterval;       // aktuelles Spawnintervall
    public float currentSpeedMultiplier;     // aktueller Geschwindigkeits-Faktor

    private int score = 0;
    private float timeLeft;             // verbleibende Zeit
    private bool gameRunning = false;   // Spielzustand: laeuft die Runde gerade?
    private int combo = 0;              // Treffer in Folge
    private bool hitThisFrame = false;  // wurde in diesem Frame ein Ziel getroffen?
    private Coroutine comboPopup;       // laufende Popup-Animation
    private float comboTimer;           // Restzeit bis die Combo verfaellt
    private float spawnTimer;           // Restzeit bis zum naechsten Spawn

    private void Start()
    {
        ShowStartMenu();
    }

    // Startmenue anzeigen: die Runde laeuft noch nicht, die Zeit steht
    private void ShowStartMenu()
    {
        gameRunning = false;

        score = 0;
        scoreText.text = score.ToString();
        timeLeft = roundTime;
        timeText.text = Mathf.CeilToInt(timeLeft).ToString();

        winSprite.SetActive(false);
        resultText.gameObject.SetActive(false);
        restartButton.SetActive(false);
        HideComboPopup();

        startMenu.SetActive(true);
    }

    // wird vom Start-Button im Startmenue aufgerufen
    public void StartGame()
    {
        startMenu.SetActive(false);
        StartRound();
    }

    private void Update()
    {
        if (!gameRunning)
        {
            return;
        }

        // Countdown runterzaehlen (unabhaengig von der Bildrate)
        timeLeft -= Time.deltaTime;

        // aufrunden, damit erst bei wirklich 0 Sekunden "0" angezeigt wird
        timeText.text = Mathf.CeilToInt(Mathf.Max(timeLeft, 0f)).ToString();

        if (timeLeft <= 0f)
        {
            timeLeft = 0f;
            EndRound();
            return;   // Runde vorbei -> nichts mehr spawnen
        }

        UpdateDifficulty();

        // Spawnen per Timer (statt InvokeRepeating), damit sich das Intervall aendern kann
        spawnTimer -= Time.deltaTime;

        if (spawnTimer <= 0f)
        {
            Spawn();
            spawnTimer = currentSpawnInterval;
        }

        // Combo-Zeitfenster: kein Treffer innerhalb von comboTime Sekunden -> Combo verfaellt
        if (combo > 0)
        {
            comboTimer -= Time.deltaTime;

            if (comboTimer <= 0f)
            {
                ResetCombo();
            }
        }
    }

    // Fehlschuss-Erkennung: LateUpdate laeuft NACH OnMouseDown der Ziele.
    // Wurde geklickt, aber kein Ziel hat sich als getroffen gemeldet -> Fehlschuss.
    private void LateUpdate()
    {
        // Klicks auf Buttons/Slider (z. B. Musik-Regler) zaehlen nicht als Fehlschuss
        if (gameRunning && Input.GetMouseButtonDown(0) && !hitThisFrame && !IsPointerOverUIControl())
        {
            ResetCombo();
        }

        hitThisFrame = false;
    }

    // Schwierigkeit steigt mit der Spieldauer:
    // progress = 0 am Rundenbeginn, 1 am Rundenende
    private void UpdateDifficulty()
    {
        float progress = 1f - timeLeft / roundTime;
        progress = Mathf.Clamp01(progress);

        // Spawnintervall wird kleiner (mehr Ziele), Geschwindigkeit wird groesser
        currentSpawnInterval = Mathf.Lerp(startSpawnInterval, minSpawnInterval, progress);
        currentSpeedMultiplier = Mathf.Lerp(1f, maxSpeedMultiplier, progress);

        // Ober- und Untergrenze, damit das Spiel spielbar bleibt
        currentSpawnInterval = Mathf.Clamp(currentSpawnInterval, minSpawnInterval, startSpawnInterval);
        currentSpeedMultiplier = Mathf.Clamp(currentSpeedMultiplier, 1f, maxSpeedMultiplier);
    }

    // prueft, ob die Maus gerade ueber einem Button oder Slider liegt
    private bool IsPointerOverUIControl()
    {
        if (EventSystem.current == null)
        {
            return false;
        }

        PointerEventData pointer = new PointerEventData(EventSystem.current);
        pointer.position = Input.mousePosition;

        List<RaycastResult> results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(pointer, results);

        foreach (RaycastResult result in results)
        {
            if (result.gameObject.GetComponentInParent<Selectable>() != null)
            {
                return true;
            }
        }

        return false;
    }

    // Combo auf 0 setzen (Fehlschuss oder Eisblock getroffen)
    private void ResetCombo()
    {
        combo = 0;
        HideComboPopup();
    }

    // Combo-Popup starten (ab dem 3. Treffer in Folge)
    private void ShowComboPopup(int bonus)
    {
        // eine eventuell noch laufende Animation abbrechen und neu starten
        if (comboPopup != null)
        {
            StopCoroutine(comboPopup);
        }

        comboText.text = "COMBO x" + combo + "!  +" + bonus;
        comboPopup = StartCoroutine(ComboPopupAnimation());
    }

    // Combo-Popup sofort ausblenden
    private void HideComboPopup()
    {
        if (comboPopup != null)
        {
            StopCoroutine(comboPopup);
            comboPopup = null;
        }

        SetComboAlpha(0f);
    }

    // Animation: Text ploppt gross auf, wird kurz kleiner, bleibt stehen und blendet dann aus
    private IEnumerator ComboPopupAnimation()
    {
        float t = 0f;
        float duration = 1f;

        while (t < duration)
        {
            t += Time.deltaTime;

            float scale;
            float alpha;

            if (t < 0.15f)                       // aufploppen: 0.5 -> 1.3
            {
                scale = Mathf.Lerp(0.5f, 1.3f, t / 0.15f);
                alpha = 1f;
            }
            else if (t < 0.3f)                   // zurueckfedern: 1.3 -> 1.0
            {
                scale = Mathf.Lerp(1.3f, 1f, (t - 0.15f) / 0.15f);
                alpha = 1f;
            }
            else if (t < 0.7f)                   // kurz stehen bleiben
            {
                scale = 1f;
                alpha = 1f;
            }
            else                                 // ausblenden und leicht nach oben schweben
            {
                scale = 1f;
                alpha = 1f - (t - 0.7f) / 0.3f;
            }

            comboText.transform.localScale = Vector3.one * scale;
            SetComboAlpha(alpha);

            yield return null;    // auf den naechsten Frame warten
        }

        SetComboAlpha(0f);
        comboPopup = null;
    }

    // Durchsichtigkeit des Combo-Textes setzen (Outline blendet automatisch mit)
    private void SetComboAlpha(float alpha)
    {
        Color c = comboText.color;
        c.a = alpha;
        comboText.color = c;
    }

    // neue Runde starten: Zeit und Punkte zuruecksetzen
    public void StartRound()
    {
        RemoveAllTargets();

        score = 0;
        scoreText.text = score.ToString();

        ResetCombo();

        timeLeft = roundTime;
        timeText.text = Mathf.CeilToInt(timeLeft).ToString();

        winSprite.SetActive(false);
        resultText.gameObject.SetActive(false);
        restartButton.SetActive(false);

        gameRunning = true;
        UpdateDifficulty();
        spawnTimer = 1f;    // erstes Ziel nach 1 Sekunde
    }

    // wird vom Neustart-Button aufgerufen
    public void RestartRound()
    {
        StartRound();
    }

    // Runde beenden: kein Spawn mehr, Ergebnis anzeigen
    private void EndRound()
    {
        gameRunning = false;
        HideComboPopup();
        RemoveAllTargets();

        // alte Siegbedingung: wird jetzt erst am Rundenende geprueft
        if (score >= scoreToWin)
        {
            winSprite.SetActive(true);
            resultText.text = "Zeit abgelaufen! " + score + " Punkte - gewonnen!";
        }
        else
        {
            resultText.text = "Zeit abgelaufen! " + score + " Punkte (Ziel: " + scoreToWin + ")";
        }

        resultText.gameObject.SetActive(true);
        restartButton.SetActive(true);
    }

    // alle noch vorhandenen Ziele loeschen
    private void RemoveAllTargets()
    {
        foreach (Transform child in parentOfTargets.transform)
        {
            Destroy(child.gameObject);
        }
    }

    private void Spawn()
    {
        float randomX = Random.Range(-365f, 365f);
        float randomY = Random.Range(-202f, 202f);

        Vector2 random2DPosition = new Vector2(randomX, randomY);

        // Zieltyp nach Wahrscheinlichkeit auswaehlen (60 % / 30 % / 10 % = 100 %)
        // Reihenfolge im Inspector: targets[0] = Snowman, targets[1] = Pinguin, targets[2] = IceCube
        int chance = Random.Range(0, 100);   // Zufallszahl von 0 bis 99
        GameObject prefab;

        if (chance < 60)            // 0-59  -> 60 %
        {
            prefab = targets[0];    // Snowman (normal)
        }
        else if (chance < 90)       // 60-89 -> 30 %
        {
            prefab = targets[2];    // IceCube
        }
        else                        // 90-99 -> 10 %
        {
            prefab = targets[1];    // Pinguin (selten)
        }

        GameObject newTarget = Instantiate(prefab, parentOfTargets.transform);
        newTarget.transform.localPosition = random2DPosition;

        // je laenger die Runde dauert, desto schneller fliegen die neuen Ziele
        newTarget.GetComponent<Target>().speed *= currentSpeedMultiplier;
    }

    // wird von Target aufgerufen, points kann auch negativ sein
    public void AddScore(int points)
    {
        // nach Rundenende zaehlen keine Treffer mehr
        if (!gameRunning)
        {
            return;
        }

        hitThisFrame = true;   // dieser Klick war kein Fehlschuss

        int bonus = 0;

        if (points < 0)
        {
            // Variante B: Eisblock (negative Punkte) setzt die Combo zurueck
            combo = 0;
        }
        else
        {
            combo++;
            comboTimer = comboTime;   // Zeitfenster fuer den naechsten Treffer neu starten

            // ab dem 3. Treffer in Folge gibt es Bonuspunkte
            if (combo >= comboStart)
            {
                bonus = comboBonus;
            }
        }

        score += points + bonus;
        scoreText.text = score.ToString();

        if (bonus > 0)
        {
            ShowComboPopup(bonus);
        }
        else if (combo == 0)
        {
            HideComboPopup();
        }
    }

    // wird von Target beim Treffer aufgerufen und spielt den Treffer-Sound
    public void PlayHitSound(AudioClip clip)
    {
        if (!gameRunning || clip == null)
        {
            return;
        }

        // PlayOneShot: mehrere Sounds koennen gleichzeitig laufen
        gameObject.GetComponent<AudioSource>().PlayOneShot(clip);
    }
}
