using UnityEngine;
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

    public float roundTime = 60f;       // Dauer einer Runde in Sekunden
    public int scoreToWin = 350;        // ab so vielen Punkten ist die Runde gewonnen

    private int score = 0;
    private float timeLeft;             // verbleibende Zeit
    private bool gameRunning = false;   // Spielzustand: laeuft die Runde gerade?

    private void Start()
    {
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

        if (timeLeft <= 0f)
        {
            timeLeft = 0f;
            EndRound();
        }

        // aufrunden, damit erst bei wirklich 0 Sekunden "0" angezeigt wird
        timeText.text = Mathf.CeilToInt(timeLeft).ToString();
    }

    // neue Runde starten: Zeit und Punkte zuruecksetzen
    public void StartRound()
    {
        RemoveAllTargets();

        score = 0;
        scoreText.text = score.ToString();

        timeLeft = roundTime;
        timeText.text = Mathf.CeilToInt(timeLeft).ToString();

        winSprite.SetActive(false);
        resultText.gameObject.SetActive(false);
        restartButton.SetActive(false);

        gameRunning = true;
        InvokeRepeating("Spawn", 1f, 1f);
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
        CancelInvoke("Spawn");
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
    }

    // wird von Target aufgerufen, points kann auch negativ sein
    public void AddScore(int points)
    {
        // nach Rundenende zaehlen keine Treffer mehr
        if (!gameRunning)
        {
            return;
        }

        score += points;
        scoreText.text = score.ToString();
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
