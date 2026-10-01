using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Settings;
using System.Collections;
using TMPro;

public class SettingControl : MonoBehaviour
{
    private SaveController save;
    public RectTransform helpContent, settingContent;
    public Image barrier;
    public Button back;
    public TMP_Dropdown langSel;
    public Slider music, sfx, voice;
    public Toggle subsel;
    public GameObject[] menuOnly;
    bool changeL;
    ScrollRect scroll;
    Animator anim;

    void Start()
    {
        GameObject control = GameObject.Find("Controller");
        save = control.GetComponent<SaveController>();

        anim = GetComponent<Animator>();
        scroll = GetComponent<ScrollRect>();
        back.gameObject.SetActive(false);
        helpContent.gameObject.SetActive(false);
        StartCoroutine(SetContent());
        music.value = FMODController.instance.GetMusicVolume();
        sfx.value = FMODController.instance.GetSFXVolume();
        voice.value = FMODController.instance.GetVoiceVolume();
        langSel.value = save.GetConfig_Lan();
        subsel.isOn = save.GetConfig_Sub();

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        for(int i = 0; i < menuOnly.Length; i++)
            menuOnly[i].SetActive(player == null);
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

    public void openHelp(bool open)
    {
        back.gameObject.SetActive(open);
        barrier.gameObject.SetActive(!open);
        settingContent.gameObject.SetActive(!open);
        scroll.content = open ? helpContent : settingContent;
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
        anim.SetTrigger("Enter");
        yield return new WaitForSecondsRealtime(0.166f);
        helpContent.anchoredPosition  = new Vector2(0, 0);
        settingContent.anchoredPosition  = new Vector2(0, 0);
        yield return new WaitForSecondsRealtime(0.183f);
        helpContent.gameObject.SetActive(true);
        changeL = true;
    }

    private IEnumerator Closing()
    {
        save.SaveSettings(music.value, sfx.value, voice.value, langSel.value, subsel.isOn, save.GetConfig_LastDif());
        helpContent.gameObject.SetActive(false);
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
