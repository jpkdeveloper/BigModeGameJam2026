using FMODUnity;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public FMODUnity.EventReference pathFinder;
    FMOD.Studio.Bus masterBus;
    FMOD.Studio.Bus musicBus;
    FMOD.Studio.Bus sfxBus;
    FMOD.Studio.Bus ambBus;

    private static AudioManager _instance;
    public static AudioManager Instance
    {
        get
        {
            if (_instance == null)
            {
                Debug.LogError("AudioManager is null");
            }

            return _instance;
        }
    }

    private void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
            DontDestroyOnLoad(gameObject);

            masterBus = RuntimeManager.GetBus("bus:/");
            musicBus = RuntimeManager.GetBus("bus:/Mus");
            sfxBus = RuntimeManager.GetBus("bus:/SFX");
            ambBus = RuntimeManager.GetBus("bus:/Amb");
            allActiveSounds = new List<Dictionary<string, FMOD.Studio.EventInstance>>() { activeMusic, activeSFX, activeAmb };
        }
        else
        {
            Debug.Log("AudioManager already exists");
            Destroy(gameObject);
        }
    }

    public bool allowPlayOneShots = true;
    public Dictionary<AudioManager.AudioType, bool> isEventsPaused = new Dictionary<AudioManager.AudioType, bool>()
    {
        { AudioType.SFX, false },
        { AudioType.MUSIC, false },
        { AudioType.AMBIENCE, false },
        { AudioType.CUTSCENE, false }
    };

    public Dictionary<string, FMOD.Studio.EventInstance> activeMusic = new();
    public Dictionary<string, FMOD.Studio.EventInstance> activeSFX = new();
    public Dictionary<string, FMOD.Studio.EventInstance> activeAmb = new();
    public Dictionary<string, FMOD.Studio.EventInstance> activeCutscene = new();

    private List<Dictionary<string, FMOD.Studio.EventInstance>> allActiveSounds;

    public enum AudioType
    {
        MUSIC,
        SFX,
        AMBIENCE,
        CUTSCENE
    }

    private void OnDestroy()
    {
        StopAllEvents(new List<AudioType> { AudioType.MUSIC, AudioType.SFX, AudioType.AMBIENCE });
    }

    // Update is called once per frame
    void Update()
    {
        foreach (var audioDict in allActiveSounds)
        {
            List<string> toRemove = new List<string>();
            foreach (var kwp in audioDict)
            {
                if (!kwp.Value.isValid())
                {
                    toRemove.Add(kwp.Key);
                }
            }

            foreach (string key in toRemove)
            {
                audioDict.Remove(key);
            }
        }
    }

    #region playoneshots

    public void PlayOneShot(string path, float volume = 1)
    {
        if (!allowPlayOneShots) return;

        var instance = FMODUnity.RuntimeManager.CreateInstance(path);
        instance.setVolume(volume);
        instance.start();
        instance.release();
    }

    public void PlayOneShot(string path, Vector3 position, float volume = 1)
    {
        if (!allowPlayOneShots) return;

        var instance = FMODUnity.RuntimeManager.CreateInstance(path);
        instance.setVolume(volume);
        instance.set3DAttributes(RuntimeUtils.To3DAttributes(position));
        instance.start();
        instance.release();
    }

    public void PlayOneShotAttached(string path, GameObject obj, bool isMovingObj = false, float volume = 1)
    {
        if (!allowPlayOneShots) return;

        var instance = FMODUnity.RuntimeManager.CreateInstance(path);
        instance.setVolume(volume);
        FMODUnity.RuntimeManager.AttachInstanceToGameObject(instance, obj, isMovingObj);
        instance.start();
        instance.release();
    }

    public void PlayOneShotAttached(string path, GameObject obj, Rigidbody rb, float volume = 1)
    {
        if (!allowPlayOneShots) return;

        var instance = FMODUnity.RuntimeManager.CreateInstance(path);
        instance.setVolume(volume);
        FMODUnity.RuntimeManager.AttachInstanceToGameObject(instance, obj, rb);
        instance.start();
        instance.release();
    }

    public void PlayOneShotWithParameter(string path, string parameter, int index, Vector3 position, float volume = 1)
    {
        if (!allowPlayOneShots) return;

        var instance = FMODUnity.RuntimeManager.CreateInstance(path);
        instance.setVolume(volume);
        instance.setParameterByName(parameter, index);
        instance.set3DAttributes(RuntimeUtils.To3DAttributes(position));
        instance.start();
        instance.release();
    }

    public void PlayOneShotAttachedWithParameter(string path, string parameter, int index, GameObject obj, bool isMovingObj = false, float volume = 1)
    {
        if (!allowPlayOneShots) return;

        var instance = FMODUnity.RuntimeManager.CreateInstance(path);
        instance.setVolume(volume);
        instance.setParameterByName(parameter, index);
        FMODUnity.RuntimeManager.AttachInstanceToGameObject(instance, obj, isMovingObj);
        instance.start();
        instance.release();
    }

    public void PlayOneShotAttachedWithParameter(string path, string parameter, int index, GameObject obj, Rigidbody rb, float volume = 1)
    {
        if (!allowPlayOneShots) return;

        var instance = FMODUnity.RuntimeManager.CreateInstance(path);
        instance.setVolume(volume);
        instance.setParameterByName(parameter, index);
        FMODUnity.RuntimeManager.AttachInstanceToGameObject(instance, obj, rb);
        instance.start();
        instance.release();
    }

    #endregion playoneshots

    #region events

    private Dictionary<string, FMOD.Studio.EventInstance> GetDictForAudioType(AudioType type)
    {
        switch (type)
        {
            case AudioType.MUSIC:
                return activeMusic;
            case AudioType.AMBIENCE:
                return activeAmb;
            case AudioType.CUTSCENE:
                return activeCutscene;
            default:
                return activeSFX;
        }
    }

    public void StartEvent(AudioType type, string path, float volume = 1, string key = null, bool releaseImmediately = false, bool allowRestart = false)
    {
        var audioDict = GetDictForAudioType(type);

        if (string.IsNullOrEmpty(key)) key = path;

        if (!allowRestart && audioDict.ContainsKey(key) && audioDict[key].isValid()) return;

        FMOD.Studio.EventInstance instance = CreateOrGetEvent(type, path, key);

        instance.setVolume(volume);
        instance.start();
        if (releaseImmediately) instance.release();
    }

    public void StartEvent(AudioType type, string path, Vector3 position, float volume = 1, string key = null, bool allowRestart = false)
    {
        var audioDict = GetDictForAudioType(type);

        if (string.IsNullOrEmpty(key)) key = path;

        if (!allowRestart && audioDict.ContainsKey(key) && audioDict[key].isValid()) return;

        FMOD.Studio.EventInstance instance = CreateOrGetEvent(type, path, key);

        instance.set3DAttributes(RuntimeUtils.To3DAttributes(position));
        instance.setVolume(volume);
        instance.start();
    }

    public FMOD.Studio.EventInstance CreateOrGetEvent(AudioType type, string path, string key = null)
    {
        var audioDict = GetDictForAudioType(type);

        if (string.IsNullOrEmpty(key)) key = path;

        if (audioDict.ContainsKey(key) && audioDict[key].isValid()) return audioDict[key];

        var instance = RuntimeManager.CreateInstance(path);
        audioDict[key] = instance;
        return instance;
    }

    public void StopEvent(AudioType type, string key)
    {
        var audioDict = GetDictForAudioType(type);

        if (audioDict.ContainsKey(key))
        {
            audioDict[key].stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
            audioDict[key].release();
            audioDict.Remove(key);
        }
    }

    public void StopAllEvents(AudioType type)
    {
        var audioDict = GetDictForAudioType(type);

        foreach (var kwp in audioDict)
        {
            kwp.Value.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
            kwp.Value.release();
        }
        audioDict.Clear();
    }

    public void StopAllEvents(List<AudioType> types)
    {
        foreach (var type in types)
        {
            var audioDict = GetDictForAudioType(type);

            foreach (var kwp in audioDict)
            {
                kwp.Value.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
                kwp.Value.release();
            }
            audioDict.Clear();
        }
    }

    #endregion events

    #region modifiers

    public void AttachEventToObject(AudioType type, string key, GameObject obj, bool nonRigidbodyVelocity = false)
    {
        var audioDict = GetDictForAudioType(type);

        RuntimeManager.AttachInstanceToGameObject(audioDict[key], obj, nonRigidbodyVelocity);
    }

    public void AttachEventToObject(AudioType type, string key, GameObject obj, Rigidbody rb)
    {
        var audioDict = GetDictForAudioType(type);

        RuntimeManager.AttachInstanceToGameObject(audioDict[key], obj, rb);
    }

    public void SetEventVolume(AudioType type, string key, float volume)
    {
        var audioDict = GetDictForAudioType(type);

        if (audioDict.ContainsKey(key))
        {
            audioDict[key].setVolume(volume);
        }
    }

    public float GetEventVolume(AudioType type, string key)
    {
        var audioDict = GetDictForAudioType(type);
        float volume = 1;

        if (audioDict.ContainsKey(key))
        {
            audioDict[key].getVolume(out volume);
        }

        return volume;
    }

    public void SetEventParameter(AudioType type, string key, string parameterName, float value, bool ignoreSeekSpeed = false)
    {
        var audioDict = GetDictForAudioType(type);

        if (audioDict.ContainsKey(key))
        {
            audioDict[key].setParameterByName(parameterName, value, ignoreSeekSpeed);
        }
    }

    public float GetEventParameter(AudioType type, string key, string parameterName)
    {
        var audioDict = GetDictForAudioType(type);

        float value = -1;
        if (audioDict.ContainsKey(key))
        {
            audioDict[key].getParameterByName(parameterName, out value);
        }

        return value;
    }

    public void SetMasterVolume(float volume)
    {
        masterBus.setVolume(volume);
    }

    public void setMusicVolume(float volume)
    {
        musicBus.setVolume(volume);
    }

    public void setSFXVolume(float volume)
    {
        sfxBus.setVolume(volume);
    }

    public void setAmbienceVolume(float volume)
    {
        ambBus.setVolume(volume);
    }

    public void SetEventPause(AudioType type, string key, bool isPaused)
    {
        var audioDict = GetDictForAudioType(type);

        if (audioDict.ContainsKey(key))
        {
            audioDict[key].setPaused(isPaused);
        }
    }

    public void SetAllEventPause(AudioType type, bool isPaused)
    {
        var audioDict = GetDictForAudioType(type);

        foreach (var kwp in audioDict)
        {
            kwp.Value.setPaused(isPaused);
        }

        isEventsPaused[type] = isPaused;
    }

    public void SetAllEventPause(List<AudioType> types, bool isPaused)
    {
        foreach (var type in types)
        {
            var audioDict = GetDictForAudioType(type);

            foreach (var kwp in audioDict)
            {
                kwp.Value.setPaused(isPaused);
            }

            isEventsPaused[type] = isPaused;
        }
    }

    public void FadeEventParam(AudioType type, string key, string param, float duration, float startVal = -1, float targetVal = 1)
    {
        StartCoroutine(FadeEventParamRoutine(type, key, param, duration, startVal, targetVal));
    }

    private IEnumerator FadeEventParamRoutine(AudioType type, string key, string param, float duration, float startVal = -1, float targetVal = 1)
    {
        if (startVal < 0) startVal = GetEventParameter(type, key, param);

        float timer = 0;
        while (timer < duration)
        {
            float nextVal = Mathf.Lerp(startVal, targetVal, timer / duration);
            SetEventParameter(type, key, param, nextVal);

            timer += Time.deltaTime;
            yield return null;
        }
        SetEventParameter(type, key, param, targetVal);
    }

    public void FadeEventVolume(AudioType type, string key, float duration, float startVal = -1, float targetVal = 1)
    {
        StartCoroutine(FadeEventVolumeRoutine(type, key, duration, startVal, targetVal));
    }

    private IEnumerator FadeEventVolumeRoutine(AudioType type, string key, float duration, float startVal = -1, float targetVal = 1)
    {
        if (startVal < 0) startVal = GetEventVolume(type, key);

        float timer = 0;
        while (timer < duration)
        {
            float nextVal = Mathf.Lerp(startVal, targetVal, timer / duration);
            SetEventVolume(type, key, nextVal);

            timer += Time.deltaTime;
            yield return null;
        }
        SetEventVolume(type, key, targetVal);
    }

    #endregion modifiers
}