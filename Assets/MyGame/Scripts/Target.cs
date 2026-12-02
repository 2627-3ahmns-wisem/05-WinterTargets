using System.Collections;
using UnityEngine;

public class Target : MonoBehaviour
{
    public GameManager gameManager;

    public int points = 10;         // Punktewert, im Inspector pro Prefab einstellbar
    public float speed = 150f;      // Geschwindigkeit (0 = steht still)
    public float lifetime = 3f;     // wie lange das Ziel sichtbar bleibt (in Sekunden)
    public AudioClip hitSound;      // eigener Treffer-Sound pro Zieltyp

    private bool hit = false;       // damit ein Treffer nur einmal zaehlt
    private Vector2 direction;      // Bewegungsrichtung

    private void Start()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();

        // zufaellige Richtung mit Laenge 1
        direction = Random.insideUnitCircle.normalized;

        Destroy(gameObject, lifetime);
    }

    private void Update()
    {
        // nach einem Treffer bewegt sich das Ziel nicht mehr
        if (hit) return;

        Vector3 pos = transform.localPosition;

        // bewegen, unabhaengig von der Bildrate (Time.deltaTime)
        pos.x += direction.x * speed * Time.deltaTime;
        pos.y += direction.y * speed * Time.deltaTime;

        // am linken/rechten Rand abprallen
        if (pos.x > 365f || pos.x < -365f)
        {
            direction.x = -direction.x;
            pos.x = Mathf.Clamp(pos.x, -365f, 365f);
        }

        // am oberen/unteren Rand abprallen
        if (pos.y > 202f || pos.y < -202f)
        {
            direction.y = -direction.y;
            pos.y = Mathf.Clamp(pos.y, -202f, 202f);
        }

        transform.localPosition = pos;
    }

    // Treffer-Ereignis: wird aufgerufen, wenn das Ziel angeklickt wird
    private void OnMouseDown()
    {
        if (hit) return;        // schon getroffen -> nichts mehr tun
        hit = true;

        gameManager.AddScore(points);
        gameManager.PlayHitSound(hitSound);   // Treffer-Sound abspielen

        StartCoroutine(HitAnimation());       // Trefferanimation starten
    }

    // Trefferanimation: Ziel wird kurz groesser und blendet aus, danach geloescht
    private IEnumerator HitAnimation()
    {
        GetComponent<Collider2D>().enabled = false;   // kein zweiter Klick moeglich

        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        Vector3 startScale = transform.localScale;
        Color startColor = sr.color;

        float duration = 0.25f;
        float t = 0f;

        while (t < duration)
        {
            t += Time.deltaTime;
            float progress = t / duration;                   // 0 -> 1

            transform.localScale = startScale * (1f + 0.6f * progress);   // groesser werden
            sr.color = new Color(startColor.r, startColor.g, startColor.b, 1f - progress);  // ausblenden

            yield return null;    // auf den naechsten Frame warten
        }

        Destroy(gameObject);
    }
}
