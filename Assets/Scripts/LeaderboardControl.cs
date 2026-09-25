using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using TMPro;

public class LeaderboardControl : MonoBehaviour
{
    public GameObject prefab;
    Animator anim;
    void Start()
    {
        anim = GetComponent<Animator>();
        StartCoroutine(StartAnimation());
        int count = PrefControl.instance.GetScoreTotal() + 1;
        int[] scores = new int[count];
        string[] names = new string[count];
        for (int i = 0; i < scores.Length; i++)
        {
            scores[i] = PrefControl.instance.GetScore(i);
        }
        List<int> listScores = new List<int>(scores);
        listScores.Sort();
        for (int j = 0; j < listScores.Count; j++)
        {
            for (int i = 0; i < count; i++)
            {
                if (PrefControl.instance.GetInt(("Score" + i), 0) == listScores[j])
                    names[j] = PrefControl.instance.GetScoreName(i);
            }
        }
        int rank = 0;
        for (int i = (count - 1); i >= 0; i--)
        {
            rank++;
            GameObject p = Instantiate(prefab, new Vector3(0.0f, 0.0f, 0.0f), Quaternion.identity);
            p.transform.SetParent(GameObject.FindGameObjectWithTag("Leaderboard").transform, false);
            SetRanking(p.transform.Find("Rank"), rank.ToString(), rank);
            SetRanking(p.transform.Find("Name"), names[i], rank);
            SetRanking(p.transform.Find("Score"), listScores[i].ToString(), rank);
        }
    }

    void SetRanking(Transform obj, string txt, int clrCheck)
    {
        obj.gameObject.GetComponent<TMP_Text>().text = txt;
        obj.gameObject.GetComponent<TMP_Text>().color = getPodiumColor(clrCheck);
        obj.gameObject.GetComponent<TMP_Text>().fontSize = PrefControl.instance.GetInt("LangSelect", 0) == 2 ? 29.7f : 36f;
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
