using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public GameObject[] targets;   // mehrere Zieltypen (Prefabs)
    public GameObject parentOfTargets;
    public GameObject winSprite;
    public Text scoreText;

    private int score = 0;
    private bool win = false;

    private void Start()
    {
        InvokeRepeating("Spawn", 1f, 1f);
    }

    private void Update()
    {
        // wenn gewonnen, keine neuen Ziele mehr spawnen
        if (win)
        {
            CancelInvoke("Spawn");
        }

        // bei jedem Klick Schuss-Sound abspielen
        if (Input.GetMouseButtonDown(0))
        {
            gameObject.GetComponent<AudioSource>().Play();
        }
    }

    private void Spawn()
    {
        float randomX = Random.Range(-365f, 365f);
        float randomY = Random.Range(-202f, 202f);

        Vector2 random2DPosition = new Vector2(randomX, randomY);

        // zufaelligen Zieltyp auswaehlen
        GameObject prefab = targets[Random.Range(0, targets.Length)];

        GameObject newTarget = Instantiate(prefab, parentOfTargets.transform);
        newTarget.transform.localPosition = random2DPosition;
    }

    // wird von Target aufgerufen, points kann auch negativ sein
    public void AddScore(int points)
    {
        score += points;
        scoreText.text = score.ToString();

        if (score >= 100)
        {
            win = true;
            winSprite.SetActive(true);
        }
    }
}
