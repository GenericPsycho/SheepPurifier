using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Settings;

public class CookieController : MonoBehaviour
{
    [Header("Cookie Data")]
    public string[] cookieName = new string[10];
    public Color[] cookieHex = new Color[10];
    public Sprite[] spriteDefault = new Sprite[10], spriteVictory = new Sprite[10], spriteDefeat = new Sprite[10];
    public GameObject subtitle, gameOver;

    [Header("Debug Config")]
    public bool debugMode;
    public int cookieID = 0, voiceMode;
    private Image cookie;
    private Animator anim;
    private GameObject subTL;
    private bool subTLWait, subActive, canSquish;

    private SaveController save;

    void Start()
    {
        GameObject control = GameObject.Find("Controller");
        save = control.GetComponent<SaveController>();

        if(!debugMode)
        {
            SetID(Random.Range(0, 10));
            GameObject.FindGameObjectWithTag("Player").GetComponent<GameController>().SetChallenge(true, cookieID);
        }
        else
            FMODController.instance.PlayMusic(2);
        cookie = GetComponent<Image>();
        anim = GetComponent<Animator>();
        StartCoroutine(CookieIntro());
    }
    
    void Update()
    {
        subActive = save.GetConfig_Sub();
        if (subTLWait && subTL != null && getAudioState(voiceMode))
        {
            if(voiceMode == 1)
                StartCoroutine(CookieLeave());
            else if(voiceMode == 2 && !debugMode)
                StartCoroutine(CookieWin());
            subTLWait = false;
            if(subTL != null)
                Destroy(subTL.gameObject);
        }
    }

    public bool getAudioState(int i)
    {
        return (FMODController.instance.VoicePlayback(i) == FMOD.Studio.PLAYBACK_STATE.STOPPED || FMODController.instance.VoicePlayback(i) == FMOD.Studio.PLAYBACK_STATE.STOPPING);
    }

    public int getID()
    {
        return cookieID;
    }

    public void SetID(int i)
    {
        cookieID = i;
    }

    public void CookieState(int i)
    {
        switch (i)
        {
            case 0: // Intro
                StartCoroutine(CookieIntro());
                break;
            case 1: // Defeat
                StartCoroutine(CookieDefeat());
                break;
            case 2: // Victory
                CookieVictory();
                break;
            case 3: // Squeak
                CookieSqueak();
                break;
        }
    }

    private int getRandomRange(bool multiply)
    {
        if (multiply)
            return ((cookieID * 3) + Random.Range(0, 3));
        else
            return (Random.Range(0, 3));
    }
    
    private void playVoice(int mode)
    {
        int aud = getRandomRange(false);
        string subTable = "";
        voiceMode = mode;
        switch (mode)
        {
            case 0: // INTRO
                subTable = cookieName[cookieID] + "Default" + (aud + 1).ToString();
                break;
            case 1: // DEFEAT
                subTable = cookieName[cookieID] + "Defeat" + (aud + 1).ToString();
                if(!debugMode)
                    GameObject.FindGameObjectWithTag("Player").GetComponent<GameController>().SetChallenge(false, -1);
                break;
            case 2: // VICTORY
                subTable = cookieName[cookieID] + "Victory" + (aud + 1).ToString();
                break;
        }
        FMODController.instance.PlayVoice(mode, aud, cookieID);
        StartCoroutine(CookieSubtitle(subTable, mode));
    }

    public void DEBUG_SetID(Slider slid)
    {
        cookieID = Mathf.RoundToInt(slid.value);
        StartCoroutine(DEBUG_Switch());
    }

    private IEnumerator CookieIntro()
    {
        anim.SetTrigger("StartAnim");
        cookie.sprite = spriteDefault[cookieID];
        yield return new WaitForSeconds(0.1f);
        playVoice(0);
        yield return new WaitForSeconds(0.25f);
        anim.SetTrigger("DefaultAnim");
        canSquish = true;
    }

    private void CookieVictory()
    {
        canSquish = false;
        cookie.sprite = spriteVictory[cookieID];
        playVoice(2);
    }

    private void CookieSqueak()
    {
        if (canSquish)
        {
            FMODController.instance.PlayTable(3);
            anim.SetTrigger("SqueakAnim");
        }
    }

    private IEnumerator CookieDefeat()
    {
        canSquish = false;
        cookie.sprite = spriteDefeat[cookieID];
        playVoice(1);
        yield return null;
    }

    private IEnumerator CookieLeave()
    {
        anim.SetTrigger("EndAnim");
        yield return new WaitForSeconds(0.25f);
        if(!debugMode)
            Destroy(this.gameObject);
    }

    private IEnumerator CookieWin()
    {
        GameObject.FindGameObjectWithTag("Player").GetComponent<GameController>().SetPaused(false);
        Time.timeScale = 0;
        GameObject p = Instantiate(gameOver, new Vector3(0.0f, 0.0f, 0.0f), Quaternion.identity);
        p.transform.SetParent(GameObject.FindGameObjectWithTag("Canvas").transform, false);
        p.gameObject.GetComponent<GameOverController>().SetValues(GameObject.FindGameObjectWithTag("Player").GetComponent<GameController>().GetScore(), (GameObject.FindGameObjectWithTag("Player").GetComponent<GameController>().GetTables()) - 1, save.GetGame_Dif());
        yield return null;
    }

    private IEnumerator CookieSubtitle(string entry, int mode)
    {
        if (subTL != null)
        {
            Destroy(subTL.gameObject);
        }
        subTL = Instantiate(subtitle, new Vector3(0.0f, 0.0f, 0.0f), Quaternion.identity);
        subTL.transform.SetParent(GameObject.FindGameObjectWithTag("Canvas").transform, false);
        subTL.GetComponent<LocalizeStringEvent>().SetEntry(entry);
        subTL.GetComponent<TMP_Text>().color = subActive ? cookieHex[cookieID] : new Color(cookieHex[cookieID].r, cookieHex[cookieID].g, cookieHex[cookieID].b, 0.0f);
        subTLWait = true;
        yield return null;
    }

    private IEnumerator DEBUG_Switch()
    {
        anim.SetTrigger("EndAnim");
        yield return new WaitForSeconds(0.25f);
        cookie.sprite = spriteDefault[cookieID];
        StartCoroutine(CookieIntro());
    }
}
