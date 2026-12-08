using System.Collections;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    private AudioSource musicSource;
    private AudioSource musicSource2;
    private AudioSource[] sfxSources;
    private AudioSource ambientSource;

    private bool isMusicSource1Active = true;
    private Coroutine fadeCoroutine;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeSources();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void InitializeSources()
    {
        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource2 = gameObject.AddComponent<AudioSource>();
        ambientSource = gameObject.AddComponent<AudioSource>();

        musicSource.playOnAwake = false;
        musicSource2.playOnAwake = false;
        ambientSource.playOnAwake = false;

        musicSource.loop = true;
        musicSource2.loop = true;
        ambientSource.loop = true;

        sfxSources = new AudioSource[15];
        for (int i = 0; i < sfxSources.Length; i++)
        {
            sfxSources[i] = gameObject.AddComponent<AudioSource>();
            sfxSources[i].playOnAwake = false;
            sfxSources[i].loop = false;
        }
    }


    public void PlayMusic(AudioClip clip, bool fade = false, float fadeTime = 1f, float volumen = 0.5f)
    {
        if (clip == null) return;

        AudioSource current = isMusicSource1Active ? musicSource : musicSource2;
        AudioSource next = isMusicSource1Active ? musicSource2 : musicSource;

        // Evita reiniciar si ya suena la misma canción
        if (current.isPlaying && current.clip == clip) return;

        if (fadeCoroutine != null)
        {
            StopCoroutine(fadeCoroutine);
            fadeCoroutine = null;
            // Deja todo limpio antes de iniciar un nuevo fade
            current.volume = 1f;
            next.Stop();
            next.volume = 0f;
        }

        if (fade && current.isPlaying)
        {
            next.clip = clip;
            next.loop = true;
            next.volume = 0f;
            next.Play();

            fadeCoroutine = StartCoroutine(CrossFade(current, next, fadeTime));
            isMusicSource1Active = !isMusicSource1Active;
        }
        else
        {
            current.Stop();
            next.Stop();

            current.clip = clip;
            current.loop = true;
            current.volume = volumen;
            current.Play();
        }
    }

    public void StopMusic()
    {
        if (fadeCoroutine != null)
        {
            StopCoroutine(fadeCoroutine);
            fadeCoroutine = null;
        }

        musicSource.Stop();
        musicSource.clip = null;
        musicSource.volume = 1f;

        musicSource2.Stop();
        musicSource2.clip = null;
        musicSource2.volume = 1f;
    }

    private IEnumerator CrossFade(AudioSource from, AudioSource to, float time)
    {
        float elapsed = 0f;
        time = Mathf.Max(time, 0.01f);

        while (elapsed < time)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / time);

            from.volume = Mathf.Lerp(1f, 0f, t);
            to.volume = Mathf.Lerp(0f, 1f, t);

            yield return null;
        }

        from.Stop();
        from.clip = null;
        from.volume = 1f;
        to.volume = 1f;

        fadeCoroutine = null;
    }


    public void PlayAmbient(AudioClip clip, float volume = 1f)
    {
        if (clip == null) return;
        if (ambientSource.isPlaying && ambientSource.clip == clip) return;

        ambientSource.clip = clip;
        ambientSource.volume = volume;
        ambientSource.loop = true;
        ambientSource.Play();
    }

    public void StopAmbient()
    {
        ambientSource.Stop();
        ambientSource.clip = null;
    }


    public void PlaySfx(AudioClip clip, float volume = 1f)
    {
        if (clip == null) return;

        for (int i = 0; i < sfxSources.Length; i++)
        {
            if (!sfxSources[i].isPlaying)
            {
                sfxSources[i].clip = clip;
                sfxSources[i].volume = volume;
                sfxSources[i].loop = false;
                sfxSources[i].Play();
                return;
            }
        }

        // Si todos están ocupados, reutiliza el primero
        sfxSources[0].Stop();
        sfxSources[0].clip = clip;
        sfxSources[0].volume = volume;
        sfxSources[0].Play();
    }
}