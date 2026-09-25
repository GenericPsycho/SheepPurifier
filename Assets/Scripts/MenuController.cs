using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Settings;
using System.Collections;

public class MenuController : MonoBehaviour
{
    public bool onMenu = true;
    public Animator anim;
    string parent = "Pause";
    void Start()
    {
        anim = GetComponent<Animator>();
        if(onMenu)
        {
            parent = "Canvas";
            startupSet();
        }
    }

    public void SummonWin(GameObject obj)
    {
        FMODController.instance.PlayOneShot(FMODController.instance.ButtonPress, this.transform.position);
        GameObject p = Instantiate(obj, new Vector3(0.0f, 0.0f, 0.0f), Quaternion.identity);
        p.transform.SetParent(GameObject.FindGameObjectWithTag(parent).transform, false);
        QuitControl quit = p.GetComponent<QuitControl>();
        if(quit != null)
            quit.setScene(onMenu ? "" : "MainMenu");
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if(player != null)
            player.GetComponent<GameController>().SetUnpause(false);
    }

    public void KillWin(GameObject obj)
    {
        FMODController.instance.PlayOneShot(FMODController.instance.ButtonPress, this.transform.position);
        GameObject.FindGameObjectWithTag("Player").GetComponent<GameController>().PauseGame(false);
    }

    void startupSet()
    {
        Time.timeScale = 1;
        int lang = PrefControl.instance.GetInt("LangSelect", 0);
        LocalizationSettings.SelectedLocale = LocalizationSettings.AvailableLocales.Locales[lang];
        FMODController.instance.SetParameter("useKorean", lang == 1 ? 1 : 0);
        FMODController.instance.SetMusicVolume(PrefControl.instance.GetFloat("MusicVol", 1.0f));
        FMODController.instance.SetSFXVolume(PrefControl.instance.GetFloat("SFXVol", 1.0f));
    }
}
