using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Settings;
using System.Collections;
using TMPro;

public class SettingControl : MonoBehaviour
{
    [Header("General")]
    private SaveController save;
    public bool isHelp = false;
    public RectTransform rectContent;
    Animator anim;
    bool isEnter = false;

    [Header("Settings")]
    public TMP_Dropdown langSel;
    public Slider music, sfx, voice;
    public Toggle subsel;
    public GameObject[] menuOnly;
    bool changeL;

    [Header("Help")]
    ScrollRect scroll;

    void Start()
    {
        GameObject control = GameObject.Find("Controller");
        save = control.GetComponent<SaveController>();
        anim = GetComponent<Animator>();
        if (!isHelp)
        {
            music.value = FMODController.instance.GetMusicVolume();
            sfx.value = FMODController.instance.GetSFXVolume();
            voice.value = FMODController.instance.GetVoiceVolume();
            langSel.value = save.GetConfig_Lan();
            subsel.isOn = save.GetConfig_Sub();

            GameObject player = GameObject.FindGameObjectWithTag("Player");
            for(int i = 0; i < menuOnly.Length; i++)
                menuOnly[i].SetActive(player == null);
            rectContent.localPosition = new Vector3(0, (player == null) ? 0 : -46.17f, 0);
            rectContent.localScale = new Vector3((player == null) ? 1 : 1.22f, (player == null) ? 1 : 1.22f, (player == null) ? 1 : 1.22f);
        }
        else
            scroll = GetComponent<ScrollRect>();
        StartCoroutine(SetContent());

    }

    void Update()
    {
        if (isHelp && isEnter && scroll != null)
            scroll.verticalScrollbar.value = 1;
    }

    public void setPos(bool menu)
    {
        if (!isHelp)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            float menu_y = (player == null) ? 3.84f : 2.91f, menu_s = (player == null) ? 1.0f : 1.22f;
            rectContent.position = new Vector3(0, menu_y, 90);
            rectContent.localScale = new Vector3(menu_s, menu_s, menu_s);
        }
    }

    public void SFX()
    {
        FMODController.instance.PlayOneShot(FMODController.instance.ButtonPress, this.transform.position);
    }

    public void Close()
    {
        StartCoroutine(Closing());
    }

    public void changeLanguage(GameObject fade)
    {
        if(changeL)
        {
            GameObject p = Instantiate(fade, new Vector3(0.0f, 0.0f, 0.0f), Quaternion.identity);
            p.transform.SetParent(GameObject.FindGameObjectWithTag("Canvas").transform, false);
            StartCoroutine(setLang(langSel.value, p));
        }
    }

    public void SetMusicVolume()
    {
        FMODController.instance.SetMusicVolume(music.value);
    }

    public void SetSFXVolume()
    {
        FMODController.instance.SetSFXVolume(sfx.value);
    }

    public void SetVoiceVolume()
    {
        FMODController.instance.SetVoiceVolume(voice.value);
    }

    public void FormatScore(GameObject summon)
    {
        GameObject p = Instantiate(summon, new Vector3(0.0f, 0.0f, 0.0f), Quaternion.identity);
        p.transform.SetParent(GameObject.FindGameObjectWithTag("Canvas").transform, false);
        p.gameObject.GetComponent<QuitControl>().deleteScore = true;
    }

    private IEnumerator SetContent()
    {
        isEnter = true;
        anim.SetTrigger("Enter");
        yield return new WaitForSecondsRealtime(0.166f);
        setPos((GameObject.FindGameObjectWithTag("Player") == null));
        yield return new WaitForSecondsRealtime(0.183f);
        changeL = true;
        isEnter = false;
    }

    private IEnumerator Closing()
    {
        if (!isHelp)
            save.SaveSettings(music.value, sfx.value, voice.value, langSel.value, subsel.isOn, save.GetConfig_LastDif());
        anim.SetTrigger("Exit");
        yield return new WaitForSecondsRealtime(0.35f);
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if(player != null)
            player.GetComponent<GameController>().SetUnpause(true);
        Destroy(this.gameObject);
    }

    private IEnumerator setLang(int _localeID, GameObject fade)
    {
        yield return LocalizationSettings.InitializationOperation;
        LocalizationSettings.SelectedLocale = LocalizationSettings.AvailableLocales.Locales[_localeID];
        FMODController.instance.SetParameter("useKorean", _localeID == 1 ? 1 : 0);
        yield return new WaitForSecondsRealtime(0.5f);
        Destroy(fade.gameObject);
    }
}
