using UnityEngine;
using TMPro;

public class GameOverController : MonoBehaviour
{
    public GameObject highScore, saveScore, warning, fadeScene;
    public TMP_Text score, bonus, total;
    int totalscore;
    private SaveController save;

    void Start()
    {
        GameObject control = GameObject.Find("Controller");
        save = control.GetComponent<SaveController>();

        highScore.SetActive(false);
        saveScore.SetActive(false);
        warning.SetActive(false);
    }

    public void SaveOpen()
    {
        saveScore.SetActive(true);
    }

    public void SaveScore(TMP_InputField input)
    {
        string name = input.text;
        if(name.Length < 4)
            warning.SetActive(true);
        else
        {
            save.SaveHighscore(name, totalscore);
            QuitToMenu();
        }
    }

    public void Upper(TMP_InputField input)
    {
        input.text = (input.text).ToUpper();
    }

    public void QuitToMenu()
    {
        GameObject tra = Instantiate(fadeScene, new Vector3(0.0f, 0.0f, 0.0f), Quaternion.identity);
        tra.transform.SetParent(GameObject.FindGameObjectWithTag("Canvas").transform, false);
        save.deleteSave("gametemp");
        tra.GetComponent<TransitionControl>().SetSceneString("MainMenu");
    }

    public void SetValues(int getScore, int getTables, int dif)
    {
        float difFactor = 1.0f;
        switch(dif)
        {
            case 0:
                difFactor = 16.0f;
                break;
            case 1:
                difFactor = 8.0f;
                break;
            case 2:
                difFactor = 4.0f;
                break;
            case 3:
                difFactor = 2.0f;
                break;
        }
        float bonusScore = (100 * (Mathf.Round(getTables) * (Mathf.Round(getTables) / difFactor)));
        totalscore = getScore + Mathf.FloorToInt(bonusScore);
        highScore.SetActive(isHighscore(totalscore));
        score.text = getScore.ToString();
        bonus.text = (getTables.ToString() + " (+" + Mathf.FloorToInt(bonusScore).ToString() + ")");
        total.text = totalscore.ToString();
    }

    private bool isHighscore(int score)
    {
        return false;
    }
}
