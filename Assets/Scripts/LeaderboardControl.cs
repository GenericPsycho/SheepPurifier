using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using TMPro;

public class LeaderboardControl : MonoBehaviour
{
    public GameObject prefab;
    Animator anim;
    private SaveController save;
    void Start()
    {
        GameObject control = GameObject.Find("Controller");
        save = control.GetComponent<SaveController>();
        anim = GetComponent<Animator>();
        StartCoroutine(StartAnimation());

        int[] scoresGet = save.GetRank_Scores();
        string[] namesGet = save.GetRank_Names();
        List<int> listScores = new List<int>(scoresGet);
        List<string> listNames = new List<string>();
        listScores.Sort();
        listScores.Reverse();

        for (int j = 0; j < listScores.Count; j++)
        {
            for (int i = 0; i < listScores.Count; i++)
            {
                if (scoresGet[i] == listScores[j])
                    listNames.Add(namesGet[i]);
            }
        }

        int[] arrayScores = listScores.ToArray();
        string[] arrayNames = listNames.ToArray();
        for (int i = 0; i < arrayScores.Length; i++)
        {
            GameObject p = Instantiate(prefab, new Vector3(0.0f, 0.0f, 0.0f), Quaternion.identity);
            p.transform.SetParent(GameObject.FindGameObjectWithTag("Leaderboard").transform, false);
            SetRanking(p.transform.Find("Rank"), (i + 1).ToString(), (i + 1));
            SetRanking(p.transform.Find("Name"), arrayNames[i], (i + 1));
            SetRanking(p.transform.Find("Score"), arrayScores[i].ToString(), (i + 1));
        }
    }

    void SetRanking(Transform obj, string txt, int clrCheck)
    {
        obj.gameObject.GetComponent<TMP_Text>().text = txt;
        obj.gameObject.GetComponent<TMP_Text>().color = getPodiumColor(clrCheck);
        obj.gameObject.GetComponent<TMP_Text>().fontSize = save.GetConfig_Lan() == 2 ? 29.7f : 36f;
    }

    public void Close()
    {
        FMODController.instance.PlayOneShot(FMODController.instance.ButtonPress, this.transform.position);
        StartCoroutine(CloseAnimation());
    }

    Color getPodiumColor(int i)
    {
        Color clr;
        switch (i)
        {
            case 1:
                clr = new Color(0.976f, 0.725f, 0.058f);
                break;
            case 2:
                clr = new Color(0.517f, 0.517f, 0.517f);
                break;
            case 3:
                clr = new Color(0.745f, 0.486f, 0.2f);
                break;
            default:
                clr = new Color(1.0f, 1.0f, 1.0f);
                break;
        }
        return clr;
    }

    private IEnumerator StartAnimation()
    {
        anim.SetTrigger("Enter");
        yield return new WaitForSeconds(0.35f);
    }

    private IEnumerator CloseAnimation()
    {
        anim.SetTrigger("Exit");
        yield return new WaitForSeconds(0.35f);
        Destroy(this.gameObject);
    }
}
