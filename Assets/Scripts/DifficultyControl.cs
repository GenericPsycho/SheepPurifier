using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Settings;
using System.Collections;
using TMPro;

public class DifficultyControl : MonoBehaviour
{
    public TMP_Text title, description;
    public Slider slid;
    public GameObject transition;

    [Header("Values")]
    public int[] difficultySetting = new int[4];
    public int[] cookieSetting = new int[4];
    public int[] timeSetting = new int[4];
    bool playSound;

    Animator anim;
    private SaveController save;
    private int dif = 0, ran = 0, cook = 0;
    private float time = 0;

    void Start()
    {
        GameObject control = GameObject.Find("Controller");
        save = control.GetComponent<SaveController>();

        StartCoroutine(Starting());
        anim = GetComponent<Animator>();
        slid.value = save.GetConfig_LastDif();
        dif = save.GetConfig_LastDif();
        SetDifficulty();
    }

    public void SFXPlay()
    {
        if(playSound)
            FMODController.instance.PlayOneShot(FMODController.instance.Timer, this.transform.position);
    }

    public void SetDifficulty()
    {
        Color[] txtC = new Color[4]
        {
            Color.green,
            Color.yellow,
            Color.red,
            Color.black,
        };
        Color[] outC = new Color[4]
        {
            Color.black,
            Color.black,
            Color.black,
            Color.white,
        };
        float[] size = new float[4]
        {
            140.0f,
            150.0f,
            160.0f, 
            50.0f,
        };
        title.color = txtC[Mathf.RoundToInt(slid.value)];
        title.fontSize = size[Mathf.RoundToInt(slid.value)];
        title.text = LocalizationSettings.StringDatabase.GetLocalizedString("UIText", "difficulty" + Mathf.RoundToInt(slid.value).ToString());
        title.fontMaterial.SetColor("_OutlineColor", outC[Mathf.RoundToInt(slid.value)]);
        description.text = LocalizationSettings.StringDatabase.GetLocalizedString("UIText", "difficultyDesc" + Mathf.RoundToInt(slid.value).ToString());
        SetDifVal(Mathf.RoundToInt(slid.value));
    }

    public void SetDifVal(int val)
    {
        switch(val)
        {
            case 0:
                ran = difficultySetting[0];
                cook = cookieSetting[0];
                time = timeSetting[0];
                break;
            case 1:
                ran = difficultySetting[1];
                cook = cookieSetting[1];
                time = timeSetting[1];
                break;
            case 2:
                ran = difficultySetting[2];
                cook = cookieSetting[2];
                time = timeSetting[2];
                break;
            case 3:
                ran = difficultySetting[3];
                cook = cookieSetting[3];
                time = timeSetting[3];
                break;
        }
        save.setLastDifficulty(val);
        dif = Mathf.RoundToInt(slid.value);
    }

    public void StartGame()
    {
        save.SaveGameTemp(dif, ran, cook, time);
        FMODController.instance.PlayOneShot(FMODController.instance.ButtonPress, this.transform.position);
        GameObject tra = Instantiate(transition, new Vector3(0.0f, 0.0f, 0.0f), Quaternion.identity);
        tra.transform.SetParent(GameObject.FindGameObjectWithTag("Canvas").transform, false);
        tra.GetComponent<TransitionControl>().SetSceneString("MainGame");
    }

    public void Close()
    {
        FMODController.instance.PlayOneShot(FMODController.instance.ButtonPress, this.transform.position);
        StartCoroutine(Closing());
    }


    private IEnumerator Closing()
    {
        anim.SetTrigger("Exit");
        yield return new WaitForSeconds(0.366f);
        Destroy(this.gameObject);
    }

    private IEnumerator Starting()
    {
        yield return new WaitForSeconds(0.366f);
        playSound = true;
    }
}
