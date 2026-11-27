using UnityEngine;

public class Target : MonoBehaviour
{
    public GameManager gameManager;

    public int points = 10;     // Punktewert, im Inspector pro Prefab einstellbar
    private bool hit = false;   // damit ein Treffer nur einmal zaehlt

    private void Start()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        Destroy(gameObject, 2f);
    }

    private void OnMouseDown()
    {
        if (hit) return;        // schon getroffen -> nichts mehr tun
        hit = true;

        gameManager.AddScore(points);
        Destroy(gameObject);
    }
}
