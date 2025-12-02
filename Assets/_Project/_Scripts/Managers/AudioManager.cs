/* Auto-refactored file
 * Project namespace: OTD.Managers
 * Note: This file was automatically moved into the OTD utils structure and wrapped with namespace.
 * Please review manually for complex constructs (partial classes, multiple namespaces, conditional compilation).
 */

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using OTD.Utils.Patterns;


namespace OTD.Managers
{
public class AudioManager : SingletonMonoDontDestroy<AudioManager>
{
    [Header("Audio Sources")]
    [SerializeField] private AudioSource bgmSource;
    [SerializeField] private List<AudioSource> sfxSources = new();

    [Header("Audio Clips")]
    [SerializeField] private List<AudioClip> audioClips = new(); // Add clip ở đây
    private Dictionary<string, AudioClip> clipDict = new();

    private Coroutine fadeCoroutine;

    protected override void Awake()
    {
        base.Awake();

        // init dictionary
        clipDict.Clear();
        foreach (var clip in audioClips)
        {
            if (clip == null) continue;
            if (!clipDict.ContainsKey(clip.name))
                clipDict[clip.name] = clip;
        }
    }

    // ================== BGM ==================

    public void PlayBGM(string clipName, float fadeTime = 1f, float volume = 1f, bool loop = true)
    {
        if (!clipDict.TryGetValue(clipName, out var clip))
        {
            Debug.LogWarning($"[AudioManager] BGM {clipName} not found!");
            return;
        }

        if (fadeCoroutine != null) StopCoroutine(fadeCoroutine);
        fadeCoroutine = StartCoroutine(FadeToBGM(clip, fadeTime, volume, loop));
    }

    private IEnumerator FadeToBGM(AudioClip newClip, float fadeTime, float volume, bool loop)
    {
        if (bgmSource.isPlaying)
        {
            // fade out
            float startVol = bgmSource.volume;
            for (float t = 0; t < fadeTime; t += Time.deltaTime)
            {
                bgmSource.volume = Mathf.Lerp(startVol, 0, t / fadeTime);
                yield return null;
            }
            bgmSource.Stop();
        }

        // set new clip
        bgmSource.clip = newClip;
        bgmSource.loop = loop;
        bgmSource.Play();

        // fade in
        for (float t = 0; t < fadeTime; t += Time.deltaTime)
        {
            bgmSource.volume = Mathf.Lerp(0, volume, t / fadeTime);
            yield return null;
        }
        bgmSource.volume = volume;
    }

    public void StopBGM(float fadeTime = 1f)
    {
        if (fadeCoroutine != null) StopCoroutine(fadeCoroutine);
        fadeCoroutine = StartCoroutine(FadeOutBGM(fadeTime));
    }

    private IEnumerator FadeOutBGM(float fadeTime)
    {
        float startVol = bgmSource.volume;
        for (float t = 0; t < fadeTime; t += Time.deltaTime)
        {
            bgmSource.volume = Mathf.Lerp(startVol, 0, t / fadeTime);
            yield return null;
        }
        bgmSource.Stop();
        bgmSource.clip = null;
    }

    // ================== SFX ==================

    public void PlaySFX(string clipName, float volume = 1f, int sourceIndex = 0)
    {
        if (!clipDict.TryGetValue(clipName, out var clip))
        {
            Debug.LogWarning($"[AudioManager] SFX {clipName} not found!");
            return;
        }

        if (sfxSources.Count == 0)
        {
            Debug.LogWarning("[AudioManager] No SFX source assigned!");
            return;
        }

        sourceIndex = Mathf.Clamp(sourceIndex, 0, sfxSources.Count - 1);
        sfxSources[sourceIndex].PlayOneShot(clip, volume);
    }

    public void PlaySFXAtTime(string clipName, float startTime, float duration = -1f, float volume = 1f, int sourceIndex = 0)
    {
        if (!clipDict.TryGetValue(clipName, out var clip))
        {
            Debug.LogWarning($"[AudioManager] SFX {clipName} not found!");
            return;
        }

        sourceIndex = Mathf.Clamp(sourceIndex, 0, sfxSources.Count - 1);
        var source = sfxSources[sourceIndex];
        source.clip = clip;
        source.time = Mathf.Clamp(startTime, 0, clip.length);
        source.volume = volume;
        source.loop = false;
        source.Play();

        if (duration > 0)
            StartCoroutine(StopAfterTime(source, duration));
    }

    private IEnumerator StopAfterTime(AudioSource source, float duration)
    {
        yield return new WaitForSeconds(duration);
        source.Stop();
    }

    // ================== Utility ==================

    public bool IsBGMPlaying => bgmSource.isPlaying;
    public bool IsSFXPlaying(int sourceIndex = 0)
    {
        sourceIndex = Mathf.Clamp(sourceIndex, 0, sfxSources.Count - 1);
        return sfxSources[sourceIndex].isPlaying;
    }
}
}
