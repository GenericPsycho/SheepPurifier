using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Settings;
using System.Collections;

public class MenuController : MonoBehaviour
{
    private SaveController save;
    public bool onMenu = true;
    public Animator anim;
    string parent = "Pause";

    void Start()
    {
        GameObject control = GameObject.Find("Controller");
        save = control.GetComponent<SaveController>();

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
        save.LoadConfig();
        save.deleteSave("gametemp");
        Time.timeScale = 1;
    }
}
