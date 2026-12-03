using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Steuert die Hintergrundmusik und die Lautstaerkeregelung
public class MusicManager : MonoBehaviour
{
    public AudioSource musicSource;     // AudioSource mit dem Lied (Loop)
    public Slider volumeSlider;         // Schieberegler fuer die Lautstaerke
    public Button muteButton;           // Button zum Stummschalten
    public Text muteButtonText;         // Beschriftung vom Button

    [Range(0f, 1f)]
    public float startVolume = 0.4f;    // Lautstaerke beim Spielstart

    private void Start()
    {
        musicSource.loop = true;
        musicSource.volume = startVolume;

        // Slider und Button per C# mit den Methoden verbinden
        volumeSlider.value = startVolume;
        volumeSlider.onValueChanged.AddListener(SetVolume);
        muteButton.onClick.AddListener(ToggleMute);

        UpdateButtonText();

        // Musik nur einmal starten. Beim Neustart der Runde laeuft sie einfach weiter,
        // dadurch wird sie nie doppelt gestartet.
        if (!musicSource.isPlaying)
        {
            musicSource.Play();
        }
    }

    private void Update()
    {
        // Taste M schaltet die Musik ebenfalls stumm / an
        if (Input.GetKeyDown(KeyCode.M))
        {
            ToggleMute();
        }
    }

    // wird vom Slider aufgerufen (Wert 0 bis 1)
    public void SetVolume(float volume)
    {
        musicSource.volume = volume;
    }

    // wird vom Button aufgerufen
    public void ToggleMute()
    {
        musicSource.mute = !musicSource.mute;
        UpdateButtonText();
    }

    private void UpdateButtonText()
    {
        if (musicSource.mute)
        {
            muteButtonText.text = "Musik: Aus";
        }
        else
        {
            muteButtonText.text = "Musik: An";
        }
    }
}
