using UnityEngine;
using UnityEngine.UI;
using FMODUnity;

public class FMODController : MonoBehaviour
{
    public static FMODController instance { get; private set; }

    [field: Header("Event Library")]
    [field: SerializeField] public EventReference MusicMenu { get; private set; }
    [field: SerializeField] public EventReference MusicGame { get; private set; }
    [field: SerializeField] public EventReference MusicDebug { get; private set; }
    [field: SerializeField] public EventReference CookieDefault { get; private set; }
    [field: SerializeField] public EventReference CookieDefeat { get; private set; }
    [field: SerializeField] public EventReference CookieVictory { get; private set; }
    [field: SerializeField] public EventReference ButtonPress { get; private set; }
    [field: SerializeField] public EventReference SheepPurify { get; private set; }
    [field: SerializeField] public EventReference SheepCorrupt { get; private set; }
    [field: SerializeField] public EventReference PointsUp { get; private set; }
    [field: SerializeField] public EventReference TableComplete { get; private set; }
    [field: SerializeField] public EventReference Timer { get; private set; }
    [field: SerializeField] public EventReference Toasty { get; private set; }
    [field: SerializeField] public EventReference Squee { get; private set; }

    FMOD.Studio.EventInstance[] voices = new FMOD.Studio.EventInstance[3], sheep = new FMOD.Studio.EventInstance[2], tableUI = new FMOD.Studio.EventInstance[4], music = new FMOD.Studio.EventInstance[3];

    private void Awake()
    {
        instance = this;
        voices[0] = RuntimeManager.CreateInstance(CookieDefault);
        voices[1] = RuntimeManager.CreateInstance(CookieDefeat);
        voices[2] = RuntimeManager.CreateInstance(CookieVictory);
        sheep[0] = RuntimeManager.CreateInstance(SheepCorrupt);
        sheep[1] = RuntimeManager.CreateInstance(SheepPurify);
        tableUI[0] = RuntimeManager.CreateInstance(PointsUp);
        tableUI[1] = RuntimeManager.CreateInstance(TableComplete);
        tableUI[2] = RuntimeManager.CreateInstance(Toasty);
        tableUI[3] = RuntimeManager.CreateInstance(Squee);
        music[0] = RuntimeManager.CreateInstance(MusicMenu);
        music[1] = RuntimeManager.CreateInstance(MusicGame);
        music[2] = RuntimeManager.CreateInstance(MusicDebug);
    }

    public void PlayVoice(int mode, float randomline, int cookie)
    {
        SetParameter("randomState", randomline);
        SetParameter("cookieID", cookie);
        voices[mode].start();
    }

    public FMOD.Studio.PLAYBACK_STATE VoicePlayback(int mode)
    {
        voices[mode].getPlaybackState(out FMOD.Studio.PLAYBACK_STATE state);
        return state;
    }

    public FMOD.Studio.EventInstance getTableInstance(int mode)
    {
        return tableUI[mode];
    }

    public void PlayTable(int mode)
    {
        tableUI[mode].start();
    }

    public void Pause(bool state)
    {
        voices[0].setPaused(state);
        voices[1].setPaused(state);
        voices[2].setPaused(state);
        sheep[0].setPaused(state);
        sheep[1].setPaused(state);
        tableUI[0].setPaused(state);
        tableUI[1].setPaused(state);
        tableUI[2].setPaused(state);
        tableUI[3].setPaused(state);
        //music[1].setPaused(state);
    }

    public void PlayMusic(int mode)
    {
        SetParameter("fadeOut", 0);
        music[mode].start();
    }


    public void PlayOneShot(EventReference sound, Vector3 worldPos)
    {
        RuntimeManager.PlayOneShot(sound, worldPos);
    }

    public void PlaySFX(int mode)
    {
        sheep[mode].getPlaybackState(out FMOD.Studio.PLAYBACK_STATE state);
        if(state == FMOD.Studio.PLAYBACK_STATE.PLAYING)
            sheep[mode].stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
        sheep[mode].start();
    }

    public void SetParameter(string id, float parvalue)
    {
        RuntimeManager.StudioSystem.setParameterByName(id, parvalue);
    }

    public float GetMusicVolume()
    {
        float vol = 0.0f;
        RuntimeManager.StudioSystem.getParameterByName("musicVolume", out vol);
        return vol;
    }

    public float GetSFXVolume()
    {
        float vol = 0.0f;
        RuntimeManager.StudioSystem.getParameterByName("sfxVolume", out vol);
        return vol;
    }

    public float GetVoiceVolume()
    {
        float vol = 0.0f;
        RuntimeManager.StudioSystem.getParameterByName("voiceVolume", out vol);
        return vol;
    }

    public void SetMusicVolume(float vol)
    {
        SetParameter("musicVolume", vol);
    }

    public void SetSFXVolume(float vol)
    {
        SetParameter("sfxVolume", vol);
    }

    public void SetVoiceVolume(float vol)
    {
        SetParameter("voiceVolume", vol);
    }
}
