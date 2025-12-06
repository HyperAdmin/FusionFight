using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Mixer")]
    public AudioMixer mixer;
    public AudioMixerGroup musicGroup;
    public AudioMixerGroup sfxGroup;
    public AudioMixerGroup uiGroup;

    [Header("Audio Sources")]
    public AudioSource musicSource;
    public AudioSource sfxSource;
    public AudioSource uiSource;

    [Header("SFX Library")]
    public List<SoundEntry> sounds = new();

    [System.Serializable]
    public class SoundEntry
    {
        public string id;
        public AudioClip clip;
        public float volume = 1f;
        public float pitch = 1f;
        public bool randomPitch = false;
        public float pitchVariance = 0.15f;
    }

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        mixer.SetFloat("MusicVolume", 0f);
        mixer.SetFloat("SFXVolume", 0f);
        mixer.SetFloat("UIVolume", 0f);
    }

    public void PlaySFX(string id)
    {
        var s = sounds.Find(x => x.id == id);
        if (s == null)
        {
            Debug.LogWarning($"[AudioManager] No SFX with id {id}");
            return;
        }

        sfxSource.outputAudioMixerGroup = sfxGroup;
        sfxSource.volume = s.volume;

        if (s.randomPitch)
            sfxSource.pitch = s.pitch + Random.Range(-s.pitchVariance, s.pitchVariance);
        else
            sfxSource.pitch = s.pitch;

        sfxSource.PlayOneShot(s.clip);
    }

    public void PlayUI(string id)
    {
        Debug.Log("UI SOUND TRIGGERED: " + id);

        var s = sounds.Find(x => x.id == id);
        if (s == null)
        {
            Debug.LogWarning($"[AudioManager] No UI sound with id {id}");
            return;
        }

        Debug.Log("Playing clip: " + s.clip.name);

        uiSource.outputAudioMixerGroup = uiGroup;
        uiSource.volume = s.volume;
        uiSource.pitch = s.pitch;

        uiSource.PlayOneShot(s.clip);
    }


    public void PlayMusic(AudioClip clip, float fadeDuration = 1f)
    {
        StartCoroutine(FadeMusicRoutine(clip, fadeDuration));
    }

    private IEnumerator FadeMusicRoutine(AudioClip newClip, float duration)
    {
        float startVol = musicSource.volume;

        for (float t = 0; t < duration; t += Time.deltaTime)
        {
            musicSource.volume = Mathf.Lerp(startVol, 0f, t / duration);
            yield return null;
        }

        musicSource.clip = newClip;
        musicSource.Play();

        for (float t = 0; t < duration; t += Time.deltaTime)
        {
            musicSource.volume = Mathf.Lerp(0f, startVol, t / duration);
            yield return null;
        }
    }
}
