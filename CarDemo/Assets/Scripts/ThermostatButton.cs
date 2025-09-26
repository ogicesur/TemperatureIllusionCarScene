using System.Collections;
using UnityEngine;
using UnityEngine.VFX;

public enum FeedbackMode
{
    AudioVisual,
    SteamOnly
}

[RequireComponent(typeof(AudioSource))]
public class ThermostatButton : MonoBehaviour
{
    [Header("Feedback Mode")]
    public FeedbackMode feedbackMode = FeedbackMode.AudioVisual;

    [Header("References")]
    [Tooltip("Current temperature is obtained from GrabController")]
    public GrabController thermostat;
    [Tooltip("VisualEffect for steam")]
    public VisualEffect steamEffect;

    [Header("Audio Clips")]
    public AudioClip iceClip;
    public AudioClip sizzlingClip;

    [Header("Temperature Settings")]
    public float threshold = 22f;
    public float minIceTemp = 16f;
    public float maxIceTemp = 22f;
    public float minSizzleTemp = 22f;
    public float maxSizzleTemp = 32f;

    [Header("Steam Settings")]
    public float steamThreshold = 22f;

    [Header("Sound Stop Delay")]
    public float stopDelay = 1f;

    [Header("VFX Strength")]
    [Tooltip("Intensity in min-max range according to temperature")]
    public float minIntensity = 0f;
    public float maxIntensity = 5f;
    [Tooltip("LifetimeMultiplier in min-max range according to temperature")]
    public float minLifetime = 1f;
    public float maxLifetime = 6f;

    private AudioSource audioSource;
    private bool isTouching = false;
    private bool vfxActive = false;
    private Coroutine stopCoroutine = null;
    private AudioClip currentClip = null;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.loop = true;
        if (steamEffect == null)
            steamEffect = GetComponentInChildren<VisualEffect>();
    }

    public void SetFeedbackMode(FeedbackMode newMode)
    {
        feedbackMode = newMode;
        
        if (vfxActive)
        {
            steamEffect.SendEvent("OnStop");
            vfxActive = false;
        }
        
        if (audioSource.isPlaying)
        {
            audioSource.Stop();
            currentClip = null;
        }
    }

    void Update()
    {
        if (!isTouching) return;

        int temp = thermostat.currentTemperature;
        float normalizedTemp = Mathf.InverseLerp(minIceTemp, maxSizzleTemp, temp);

        if (feedbackMode == FeedbackMode.AudioVisual)
        {
            HandleAudioFeedback(temp);
        }

        HandleSteamFeedback(temp, normalizedTemp);
    }

    private void HandleAudioFeedback(int temp)
    {
        AudioClip targetClip;
        float volume;
        
        if (temp <= threshold)
        {
            targetClip = iceClip;
            volume = Mathf.InverseLerp(maxIceTemp, minIceTemp, temp);
        }
        else
        {
            targetClip = sizzlingClip;
            volume = Mathf.InverseLerp(minSizzleTemp, maxSizzleTemp, temp);
        }
        
        volume = Mathf.Clamp01(volume);
        
        if (currentClip != targetClip)
        {
            currentClip = targetClip;
            audioSource.clip = currentClip;
            audioSource.volume = volume;
            audioSource.Play();
        }
        else
        {
            audioSource.volume = volume;
        }
    }

    private void HandleSteamFeedback(int temp, float normalizedTemp)
    {
        bool shouldShowSteam = false;

        if (feedbackMode == FeedbackMode.AudioVisual)
        {
            shouldShowSteam = temp > steamThreshold;
        }
        else if (feedbackMode == FeedbackMode.SteamOnly)
        {
            shouldShowSteam = true;
        }

        if (shouldShowSteam && !vfxActive)
        {
            steamEffect.SendEvent("OnTouch");
            vfxActive = true;
        }
        else if (!shouldShowSteam && vfxActive)
        {
            steamEffect.SendEvent("OnStop");
            vfxActive = false;
        }

        if (vfxActive)
        {
            steamEffect.SetFloat("Intensity", Mathf.Lerp(minIntensity, maxIntensity, normalizedTemp));
            steamEffect.SetFloat("LifetimeMultiplier", Mathf.Lerp(minLifetime, maxLifetime, normalizedTemp));
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("FingerTip")) return;

        isTouching = true;
        if (stopCoroutine != null)
        {
            StopCoroutine(stopCoroutine);
            stopCoroutine = null;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("FingerTip")) return;

        isTouching = false;
        if (stopCoroutine != null) StopCoroutine(stopCoroutine);
        stopCoroutine = StartCoroutine(StopSoundAndVFX());
    }

    private IEnumerator StopSoundAndVFX()
    {
        yield return new WaitForSeconds(stopDelay);
        
        if (feedbackMode == FeedbackMode.AudioVisual)
        {
            audioSource.Stop();
            currentClip = null;
        }
        
        if (vfxActive)
        {
            steamEffect.SendEvent("OnStop");
            vfxActive = false;
        }
        stopCoroutine = null;
    }
}
