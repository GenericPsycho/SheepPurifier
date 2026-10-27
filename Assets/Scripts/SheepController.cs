using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using System.Collections;

public class SheepController : MonoBehaviour
{
    [Header("Prefabs")]
    public GameObject fadePrefab;
    public GameObject pointsPrefab; 

    [Header("Others")]
    public GameObject sheepOutline;
    private Color[] selectOutl = new Color[3];
    private int sheepID = -1, points, otherSheeps, recorruptChance, cookieID = -1;
    private bool isRandom, isPure, pureReader, tableReset, challenge, selected, lampOn;

    private SaveController save;
    void Start()
    {
        for(int i = 7; i < 10; i++)
            selectOutl[i - 7] = gameObject.transform.GetChild(3).GetComponent<SheepColor>().sheepSkin[i];
        GameObject control = GameObject.Find("Controller");
        save = control.GetComponent<SaveController>();
        GameObject[] sheepcount = GameObject.FindGameObjectsWithTag("Sheep");
        otherSheeps = sheepcount.Length;
        isPure = true;
        pureReader = true;
        points = 0;
        //outlineState(false, Color.white);
    }

    void Update()
    {
        if ((sheepID == 7 || sheepID == 8) && !lampOn)
            outlineState(selected, selectOutl[isRandom ? 2 : sheepID - 7]);
    }

    public void sheepPress()
    {
        FMODController.instance.PlayOneShot(FMODController.instance.ButtonPress, this.transform.position);
    }

    public void purifySheep(int idcheck)
    {
        if (idcheck == sheepID && !isPure)
        {
            selectSheep(false);
            fadeFX(1.0f);
            pointFX();

            if(otherSheeps > 1)
            {
                for(int i = 0; i < otherSheeps; i++)
                {
                    if(Random.Range(0, 99) < recorruptChance)
                    {
                        SheepController othersheep = GameObject.Find("SheepDeceit" + (i + 1).ToString()).GetComponent<SheepController>();
                        if (othersheep.getPure() && Random.Range(0, 99) < (recorruptChance * 0.33))
                            othersheep.corruptSheep(Random.Range(0, 10));
                    }
                }
            }
        }
    }

    public void corruptSheep(int i)
    {
        StartCoroutine(corruptFX(i));
    }

    public void outlineState(bool state, Color hex)
    {
        sheepOutline.SetActive(state);
        sheepOutline.GetComponent<Image>().color = hex;
    }

    public void selectSheep(bool state)
    {
        selected = state;
    }

    private void fadeFX(float f)
    {
        if(!(tableReset && f == 0.0f))
            FMODController.instance.PlaySFX(Mathf.RoundToInt(f));
        GameObject p = Instantiate(fadePrefab, new Vector3(0.0f, 0.0f, 0.0f), Quaternion.identity);
        p.transform.SetParent(GameObject.FindGameObjectWithTag("Canvas").transform, false);
        p.transform.position = GetComponent<Transform>().transform.position;
        p.GetComponent<SheepFade>().setExternals(f, this.GetComponent<SheepController>());
    }

    private void pointFX()
    {
        GameObject p = Instantiate(pointsPrefab, new Vector3(0.0f, 0.0f, 0.0f), Quaternion.identity);
        p.transform.SetParent(GameObject.FindGameObjectWithTag("Canvas").transform, false);
        p.transform.position = GetComponent<Transform>().transform.position;
        p.GetComponent<SheepPoints>().setExternals(points);

        GameObject pointcontrol = GameObject.FindGameObjectWithTag("Player");
        if(pointcontrol != null)
            pointcontrol.GetComponent<GameController>().AddPoints(points);
    }

    public int getID()
    {
        int i = isRandom ? 9 : sheepID;
        return i;
    }

    public int getRealID()
    {
        return sheepID;
    }

    public void setID(int i)
    {
        if(challenge && cookieID != -1 && Random.Range(0, 99) < (save.GetGame_Chance(true) + 0.05))
        {
            i = cookieID;
        }
        switch (i)
        {
            case 9:
                sheepID = Random.Range(0, 9);
                isRandom = true;
                points = 30;
                break;
            default:
                sheepID = i;
                isRandom = false;
                points = 10;
                break;
        }
    }

    public bool getPure()
    {
        return pureReader;
    }

    public void setPure(bool b)
    {
        isPure = b;
        if (b == true)
        {
            sheepID = -1;
            isRandom = false;
        }
    }

    public void setLamp(bool b)
    {
        lampOn = b;
    }

    public void setCorruptSound(bool b)
    {
        tableReset = b;
    }

    public void setDifficultyChance(int i)
    {
        recorruptChance = i;
    }

    public void setChallenge(bool b, int i)
    {
        challenge = b;
        cookieID = i;
    }

    public void setPureREADONLY(bool b)
    {
        pureReader = b;
    }

    private IEnumerator corruptFX(int i)
    {
        fadeFX(0.0f);
        yield return new WaitForSeconds(0.16f);
        setID(i);
    }

    public void DEBUG_setID(Slider slid)
    {
        StartCoroutine(corruptFX(Mathf.RoundToInt(slid.value)));
    }
}
