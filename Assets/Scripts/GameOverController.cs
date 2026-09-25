using UnityEngine;
using TMPro;

public class GameOverController : MonoBehaviour
{
    public GameObject highScore, saveScore, warning, fadeScene;
    public TMP_Text score, bonus, total;
    int totalscore;
    void Start()
    {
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
            PrefControl.instance.SaveScore(name, totalscore);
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
        tra.GetComponent<TransitionControl>().SetSceneString("MainMenu");
    }

    public void SetValues(int getScore)
    {
        highScore.SetActive(getScore > PrefControl.instance.GetHighScore());
        int bonusScore = (1500 * (PrefControl.instance.GetInt("UsedDif", 1) + 1));
        totalscore = getScore + bonusScore;
        score.text = getScore.ToString();
        bonus.text = bonusScore.ToString();
        total.text = totalscore.ToString();
    }
}
