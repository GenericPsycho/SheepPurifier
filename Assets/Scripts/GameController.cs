using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;

public class GameController : MonoBehaviour
{
    [Header("Sheep Table")]
    public int tableSize;
    private GameObject[] sheeps; 

    [Header("Main Control")]
    public GameObject countdown;
    public TMP_Text pointsDisplay; 

    [Header("Timer Data")]
    public TMP_Text timeDisplay; 
    public GameObject endgameBarrier;
    private float time;

    [Header("Prefabs")]
    public GameObject cookiePrefab;
    public GameObject toastyPrefab, pausePrefab, gameOverPrefab;

    [Header("Debug Menu")]
    public bool debugTable;
    public int extraTimeTable = 5, extraTime = 30;
    private GameObject checkTable, cookieOID, pauseID;
    private bool completeTrigger, gameStarted, canToasty, isChallenge, useCookieTime, isPaused, canPause, canDrain, canUnpause = true;
    private bool[] checkSheeps;
    public int pointsTotal = 0, challengeID = -1, tablecount = 0;

    private SaveController save;

    void Start()
    {
        GameObject control = GameObject.Find("Controller");
        save = control.GetComponent<SaveController>();

        endgameBarrier.SetActive(false);
        time = save.GetGame_Time();
        setTimeText(Mathf.FloorToInt(time / 60), Mathf.FloorToInt(time % 60));
        countdown.SetActive(false);
        checkTable = GameObject.Find("DebugMenu");
        sheeps = new GameObject[tableSize];
        for (int i = 0; i < tableSize; i++)
        {
            sheeps[i] = GameObject.Find("SheepDeceit" + (i + 1).ToString());
        }
        checkSheeps = new bool[tableSize];
        checkTable.SetActive(debugTable);
        StartCoroutine(countdownStart(countdown));
    }

    void Update()
    {
        getSheeps();
        if (gameStarted && canDrain)
            TimeDown();
        if(useCookieTime && completeTrigger && cookieOID != null)
        {
            bool end = cookieOID.GetComponent<CookieController>().getAudioState(1);
            if(end)
            {
                cookieOID = null;
                useCookieTime = false;
                StartCoroutine(summonNewTable());
            }
        }
        if(Input.GetKeyDown("escape") && !isPaused)
            PauseGame(true);
        else if(Input.GetKeyDown("escape") && isPaused && canUnpause)
            PauseGame(false);
    }

    void setTimeText(int min, int sec)
    {
        timeDisplay.text = string.Format("{0:00}:{1:00}", min, sec);
    }

    void TimeDown()
    {
        if (time > 0.0f)
        {
            float deduction = cookieOID != null ? 1.5f : 1.0f;
            if(save.GetGame_Chance(true) > 50)
                deduction = cookieOID != null ? 2.5f : 1.0f;
            time -= (Time.deltaTime * deduction);
        }
        else if(time <= 0.0f)
        {
            time = 0.0f;
            gameStarted = false;
            endgameBarrier.SetActive(true);
            if(cookieOID != null)
                cookieOID.GetComponent<CookieController>().CookieState(2);
            else
                summonGameOver();
        }
        timeDisplay.color = (time < save.GetGame_Time() / 4) ? Color.red : Color.green;
        setTimeText(Mathf.FloorToInt(time / 60), Mathf.FloorToInt(time % 60));
    }
    public void PauseGame(bool state)
    {
        if(canPause && isPaused == !state)
            StartCoroutine(pause(state));
    }

    private void getSheeps()
    {
        int counter = 0;
        for(int i = 0; i < sheeps.Length; i++)
        {
            sheeps[i].GetComponent<SheepController>().setChallenge(isChallenge, challengeID);
            checkSheeps[i] = sheeps[i].GetComponent<SheepController>().getPure();
            sheeps[i].GetComponent<SheepController>().setDifficultyChance(save.GetGame_Chance(false));
            counter = checkSheeps[i] ? counter + 1 : counter - 1;
            if (debugTable)
            {
                Image img = checkTable.transform.Find("S" + i).GetComponent<Image>();
                img.color = checkSheeps[i] ? Color.green : Color.red;
            }
        }
        if (counter == 9 && !completeTrigger && gameStarted)
            StartCoroutine(completeTable());
    }

    public void AddPoints(int i)
    {
        StartCoroutine(pointRaise(i));
    }

    public bool GetPaused()
    {
        return isPaused;
    }

    public void SetPaused(bool _p)
    {
        canPause = _p;
    }

    public int GetScore()
    {
        return pointsTotal;
    }

    public int GetTables()
    {
        return tablecount;
    }

    public void SetChallenge(bool b, int i)
    {
        isChallenge = b;
        challengeID = i;
    }

    public void SetUnpause(bool b)
    {
        canUnpause = b;
    }

    private void summonCookie()
    {
        cookieOID = Instantiate(cookiePrefab, new Vector3(0.0f, -386.0f, 0.0f), Quaternion.identity);
        cookieOID.transform.SetParent(GameObject.FindGameObjectWithTag("CookieContainer").transform, false);        
    }

    private void summonGameOver()
    {
        canPause = false;
        Time.timeScale = 0;
        GameObject p = Instantiate(gameOverPrefab, new Vector3(0.0f, 0.0f, 0.0f), Quaternion.identity);
        p.transform.SetParent(GameObject.FindGameObjectWithTag("Canvas").transform, false);    
        p.gameObject.GetComponent<GameOverController>().SetValues(pointsTotal, tablecount - 1, save.GetGame_Dif());
    }

    private void summonToasty()
    {
        GameObject p = Instantiate(toastyPrefab, new Vector3(0.0f, -200.0f, 0.0f), Quaternion.identity);
        p.transform.SetParent(GameObject.FindGameObjectWithTag("Canvas").transform, false);
    }

    private IEnumerator completeTable()
    {
        completeTrigger = true;
        canDrain = false;
        FMODController.instance.PlayTable(1);
        if(Random.Range(0, 99) < 5 && canToasty)
            summonToasty();
        if(cookieOID != null)
        {
            cookieOID.GetComponent<CookieController>().CookieState(1);
            useCookieTime = true;
        }
        if(!useCookieTime)
        {    
            yield return new WaitForSeconds(1.162f);
            StartCoroutine(summonNewTable());
        }
    }

    private IEnumerator summonNewTable()
    {
        if(tablecount > 0 && tablecount % extraTimeTable == 0)
            StartCoroutine(moreTime(extraTime));
        tablecount++;
        if(Random.Range(0, 99) < save.GetGame_Chance(true))
            summonCookie();
        //tableDisplay.text = "TABLE " + tablecount;
        //tableDisplay.color = cookieOID != null ? Color.yellow : Color.green;
        for(int i = 0; i < sheeps.Length; i++)
        {
            sheeps[i].GetComponent<SheepController>().setCorruptSound(true);
            sheeps[i].GetComponent<SheepController>().corruptSheep(Random.Range(0, 10));
        }
        yield return new WaitForSeconds(0.2f);
        for(int i = 0; i < sheeps.Length; i++)
        {
            sheeps[i].GetComponent<SheepController>().setCorruptSound(false);
        }
        completeTrigger = false;
        canDrain = true;
    }

    private IEnumerator countdownStart(GameObject timer)
    {
        Color[] hex = new Color[4] { Color.green, Color.yellow, Color.red, Color.cyan};
        TMP_Text tmp = timer.GetComponent<TMP_Text>();
        float timeWait = 0.975f;//1.0f;
        tmp.enableVertexGradient = true;
        yield return new WaitForSeconds(0.25f);
        timer.SetActive(true);
        for(int i = 0; i < 4; i++)
        {
            tmp.colorGradient = new VertexGradient(hex[i]);
            if(i < 3)
            {
                tmp.text = (3 - i).ToString();
                FMODController.instance.PlayOneShot(FMODController.instance.Timer, this.transform.position);
            }
            else
            {
                gameStarted = true;
                timeWait = 0.95f;
                tmp.text = "GO!";
            }
            yield return new WaitForSeconds(timeWait);
        }
        Destroy(timer.gameObject);
        canToasty = true;
        canPause = true;
    }

    private IEnumerator pointRaise(int i)
    {
        FMODController.instance.SetParameter("state", 0);
        FMODController.instance.PlayTable(0);
        for(int j = 0; j < i; j++)
        {
            pointsTotal++;
            pointsDisplay.text = (pointsTotal).ToString();
            yield return new WaitForSeconds(0.025f);
        }
        FMODController.instance.SetParameter("state", 1);
    }

    private IEnumerator moreTime(int sum)
    {
        canDrain = false;
        FMODController.instance.SetParameter("state", 0);
        FMODController.instance.PlayTable(0);
        for(int i = 0; i < sum; i++)
        {
            time++;
            setTimeText(Mathf.FloorToInt(time / 60), Mathf.FloorToInt(time % 60));
            yield return null;
        }
        FMODController.instance.SetParameter("state", 1);
        canDrain = true;
    }

    private IEnumerator pause(bool state)
    {
        isPaused = state;
        FMODController.instance.Pause(state);
        if(state)
        {
            pauseID = Instantiate(pausePrefab, new Vector3(0.0f, 0.0f, 0.0f), Quaternion.identity);
            pauseID.transform.SetParent(GameObject.FindGameObjectWithTag("Canvas").transform, false);
        }
        else
        {
            pauseID.GetComponent<Animator>().SetTrigger("Close");
            yield return new WaitForSecondsRealtime(0.2f);
            Destroy(pauseID);
            pauseID = null;
        }
        Time.timeScale = state ? 0 : 1;
    }

    public void forceEnd()
    {
        time = 0.0f;
    }
}
