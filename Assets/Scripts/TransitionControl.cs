using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Settings;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;
public class TransitionControl : MonoBehaviour
{
    public bool fade, isQuit, isLang;
    public GameObject loading;
    public TMP_Text tip;
    public float waitFor = 0.0f;
    Animator anim;
    string nextScene;

    void Start()
    {
        anim = GetComponent<Animator>();
        if(!isQuit)
        {
            tip.text = "";
            loading.SetActive(isLang);
            TransTrigger(fade);
        }
        else
            anim.SetTrigger("Start");
    }

    public void SetSceneString(string s)
    {
        nextScene = s;
    }

    public void TransTrigger(bool state) // False = Out; True = In
    {
        if (state)
            StartCoroutine(FadeIn());
        else
            StartCoroutine(FadeOut());
    }

    void Music()
    {
        GameObject check = GameObject.FindGameObjectWithTag("Player");
        int musicID = check == null ? 0 : 1;
        if (!isLang)
            FMODController.instance.PlayMusic(musicID);
    }

    private IEnumerator FadeIn()
    {
        yield return new WaitForSecondsRealtime(waitFor);
        anim.SetTrigger("Start");
        FMODController.instance.SetParameter("fadeOut", 1);
        yield return new WaitForSecondsRealtime(0.25f);
        //tip.text = LocalizationSettings.StringDatabase.GetLocalizedString("TransitionTips", "tip" + Random.Range(0, 2).ToString());
        loading.SetActive(true);
        //yield return new WaitForSecondsRealtime(1.0f);
        //yield return new WaitForSecondsRealtime(0.5f);
        AsyncOperation op = SceneManager.LoadSceneAsync(nextScene);
        while(!op.isDone)
        {
            yield return null;
        }
    }
    private IEnumerator FadeOut()
    {
        yield return new WaitForSecondsRealtime(waitFor);
        Music();
        anim.SetTrigger("Start");
        loading.SetActive(false);
        yield return new WaitForSecondsRealtime(0.25f);
        Destroy(this.gameObject);
    }
}
