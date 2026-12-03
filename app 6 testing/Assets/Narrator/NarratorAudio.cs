
using UnityEngine;
using TMPro;

[RequireComponent(typeof(AudioSource))]
public class NarratorAudio : MonoBehaviour
{
    [Header("Narrator Audio Files")]
    public AudioClip audioEN;
    public AudioClip audioPT;
    public AudioClip audioES;
    public AudioClip audioDE;
    public AudioClip audioSK;

    [Header("UI References")]
    public TextMeshProUGUI narratorButtonText;

    private AudioSource audioSource;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();

        audioSource.playOnAwake = false;
        audioSource.loop = false;
        audioSource.spatialBlend = 0f;
    }

    void Start()
    {
        UpdateButtonLanguage();
    }

    private void UpdateButtonLanguage()
    {
        if (narratorButtonText == null)
            return;

        switch (LanguageSwap.Current)
        {
            case "PT":
                narratorButtonText.text = "Ouvir Explicação";
                break;

            case "ES":
                narratorButtonText.text = "Escuchar Explicación";
                break;

            case "DE":
                narratorButtonText.text = "Erklärung anhören";
                break;

            case "SK":
                narratorButtonText.text = "Vypočuť vysvetlenie";
                break;

            case "EN":
            default:
                narratorButtonText.text = "Play Narrator Explanation";
                break;
        }
    }

    public void ToggleNarration()
    {
        AudioClip selectedAudio = GetLanguageAudio();

        if (selectedAudio == null)
        {
            Debug.LogWarning("Narrator audio not assigned!");
            return;
        }

        if (audioSource.isPlaying)
        {
            audioSource.Stop();
            return;
        }

        audioSource.clip = selectedAudio;
        audioSource.Play();
    }

    private AudioClip GetLanguageAudio()
    {
        switch (LanguageSwap.Current)
        {
            case "PT": return audioPT;
            case "ES": return audioES;
            case "DE": return audioDE;
            case "SK": return audioSK;
            case "EN":
            default: return audioEN;
        }
    }
}





