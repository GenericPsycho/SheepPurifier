using UnityEngine;

public class PrefControl : MonoBehaviour
{
    public static PrefControl instance { get; private set; }
    private void Awake()
    {
        instance = this;
    }

    public int GetInt(string key, int defaultKey)
    {
        if(PlayerPrefs.HasKey(key))
            return PlayerPrefs.GetInt(key);
        else
        {
            PlayerPrefs.SetInt(key, defaultKey);
            return defaultKey;
        }
    }

    public void SetInt(string key, int setKey)
    {
        if(PlayerPrefs.HasKey(key))
            PlayerPrefs.SetInt(key, setKey);
    }

    public float GetFloat(string key, float defaultKey)
    {
        if(PlayerPrefs.HasKey(key))
            return PlayerPrefs.GetFloat(key);
        else
        {
            PlayerPrefs.SetFloat(key, defaultKey);
            return defaultKey;
        }
    }

    public void SetFloat(string key, float setKey)
    {
        if(PlayerPrefs.HasKey(key))
            PlayerPrefs.SetFloat(key, setKey);
    }

    public string GetString(string key, string defaultKey)
    {
        if(PlayerPrefs.HasKey(key))
            return PlayerPrefs.GetString(key);
        else
        {
            PlayerPrefs.SetString(key, defaultKey);
            return defaultKey;
        }
    }

    public void SetString(string key, string setKey)
    {
        if(PlayerPrefs.HasKey(key))
            PlayerPrefs.SetString(key, setKey);
    }

    public bool GetBool(string key, bool defaultKey)
    {
        if(!PlayerPrefs.HasKey(key))
        {   
            PlayerPrefs.SetInt(key, defaultKey ? 1 : 0);
            return defaultKey;
        }
        else
        {
            int ver = PlayerPrefs.GetInt(key);
            return ver == 0 ? false : true;
        }
    }

    public void SetBool(string key, bool setKey)
    {
        if(PlayerPrefs.HasKey(key))
            PlayerPrefs.SetInt(key, setKey ? 1 : 0);
    }

    public void Delete(string key)
    {
        PlayerPrefs.DeleteKey(key);
    }

    public void DeleteMultiple(string[] keys)
    {
        for(int i = 0; i < keys.Length; i++)
            PlayerPrefs.DeleteKey(keys[i]);
    }

    public void DeleteAll()
    {
        PlayerPrefs.DeleteAll();
    }

    public void Save()
    {
        PlayerPrefs.Save();
    }

    public bool HasKey(string key)
    {
        return PlayerPrefs.HasKey(key);
    }

    public int GetScoreTotal()
    {
        bool breakCycle = false;
        int i = -1;
        while(!breakCycle)
        {
            string key1 = "ScoreName" + (i + 1), key2 = "Score" + (i + 1);
            if(PlayerPrefs.HasKey(key1) && PlayerPrefs.HasKey(key2))
                i++;
            else
                breakCycle = true;
        }
        return i;
    }

    public int GetScore(int space)
    {
        string key = "Score" + space;
        return PlayerPrefs.GetInt(key);
    }

    public string GetScoreName(int space)
    {
        string key = "ScoreName" + space;
        return PlayerPrefs.GetString(key);
    }

    public void SaveScore(string name, int score)
    {
        int count = GetScoreTotal();
        string keyName = "ScoreName" + (count + 1), keyScore = "Score" + (count + 1);
        PlayerPrefs.SetString(keyName, name);
        PlayerPrefs.SetInt(keyScore, score);
    }

    public void WipeScore()
    {
        int limit = (GetScoreTotal() + 1);
        for(int i = 0; i < limit; i++)
        {
            PlayerPrefs.DeleteKey("Score" + i);
            PlayerPrefs.DeleteKey("ScoreName" + i);
        }
    }

    public int GetHighScore()
    {
        int score = 0;
        for(int i = 0; i <= GetScoreTotal(); i++)
        {
            if (PlayerPrefs.GetInt("Score" + i) > score)
                score = PlayerPrefs.GetInt("Score" + i);
        }
        return score;
    }
}
