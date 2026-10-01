using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Settings;
using System.IO;

public class SaveController : MonoBehaviour
{
    // PATHS
    string getPath() {
        //return Application.dataPath;
        return Application.persistentDataPath;
    }

    // LOAD ALL DATA
    public void LoadConfig()
    {
        if (File.Exists(getPath() + "/config.json"))
        {
            string json = File.ReadAllText(getPath() + "/config.json");
            ConfigData config = JsonUtility.FromJson<ConfigData>(json);
            LocalizationSettings.SelectedLocale = LocalizationSettings.AvailableLocales.Locales[config.language];
            FMODController.instance.SetParameter("useKorean", config.language == 1 ? 1 : 0);
            FMODController.instance.SetMusicVolume(config.volume_music);
            FMODController.instance.SetSFXVolume(config.volume_sfx);
            FMODController.instance.SetVoiceVolume(config.volume_voice);
        }
        else
        {
            SaveSettings(1.0f, 1.0f, 1.0f, 0, true, 1);
        }
    }

    // SAVE ALL DATA
    public void SaveSettings(float music, float sfx, float voice, int lang, bool sub, int lastdif)
    {
        ConfigData config = new ConfigData();
        config.volume_music = music;
        config.volume_sfx = sfx;
        config.volume_voice = voice;
        config.language = lang;
        config.subtitles = sub;
        config.lastused = lastdif;

        string json = JsonUtility.ToJson(config);
        File.WriteAllText(getPath() + "/config.json", json);
        print(getPath());
    }

    public void SaveGameTemp(int dif, int sheep, int chance, float time)
    {
        GameData game = new GameData();
        game.difficulty = dif;
        game.sheepchance = sheep;
        game.cookiechance = chance;
        game.gametime = time;

        string json = JsonUtility.ToJson(game);
        File.WriteAllText(getPath() + "/gametemp.json", json);
    }

    public void SaveHighscore(string name, int score)
    {
        ScoreData board = new ScoreData();
        List<string> listNames = new List<string>();
        List<int> listScores = new List<int>();
        if (File.Exists(getPath() + "/highscore.json"))
        {
            string json_saved = File.ReadAllText(getPath() + "/highscore.json");
            ScoreData board_saved = JsonUtility.FromJson<ScoreData>(json_saved);
            listNames = new List<string>(board_saved.playername);
            listScores = new List<int>(board_saved.highscore);
        }
        listNames.Add(name);
        listScores.Add(score);

        board.playername = listNames.ToArray();
        board.highscore = listScores.ToArray();

        string json = JsonUtility.ToJson(board);
        File.WriteAllText(getPath() + "/highscore.json", json);
    }

    // GET INDIVIDUALLY
    public float GetConfig_Vol(int val)
    {
        if (!(File.Exists(getPath() + "/config.json")))
        {
            return 1.0f;
        }
        float _vol = 0.0f;
        string json = File.ReadAllText(getPath() + "/config.json");
        ConfigData config = JsonUtility.FromJson<ConfigData>(json);
        switch(val)
        {
            case 0:
                _vol = config.volume_music;
                break;
            case 1:
                _vol = config.volume_sfx;
                break;
            case 2:
                _vol = config.volume_voice;
                break;
        }
        return _vol;
    }

    public int GetConfig_Lan()
    {
        if (!(File.Exists(getPath() + "/config.json")))
        {
            return 0;
        }
        string json = File.ReadAllText(getPath() + "/config.json");
        ConfigData config = JsonUtility.FromJson<ConfigData>(json);
        return config.language;
    }

    public bool GetConfig_Sub()
    {
        if (!(File.Exists(getPath() + "/config.json")))
        {
            return true;
        }
        string json = File.ReadAllText(getPath() + "/config.json");
        ConfigData config = JsonUtility.FromJson<ConfigData>(json);
        return config.subtitles;
    }

    public int GetConfig_LastDif()
    {
        if (!(File.Exists(getPath() + "/config.json")))
        {
            return 1;
        }
        string json = File.ReadAllText(getPath() + "/config.json");
        ConfigData config = JsonUtility.FromJson<ConfigData>(json);
        return config.lastused;
    }

    public int GetGame_Dif()
    {
        if (!(File.Exists(getPath() + "/gametemp.json")))
        {
            return 1;
        }
        string json = File.ReadAllText(getPath() + "/gametemp.json");
        GameData game = JsonUtility.FromJson<GameData>(json);
        return game.difficulty;
    }

    public int GetGame_Chance(bool cookie)
    {
        if (!(File.Exists(getPath() + "/gametemp.json")))
        {
            return 0;
        }
        int _chance = 0;
        string json = File.ReadAllText(getPath() + "/gametemp.json");
        GameData game = JsonUtility.FromJson<GameData>(json);
        if (cookie)
        {
            _chance = game.cookiechance;
        }
        else
        {
            _chance = game.sheepchance;
        }
        return _chance;
    }

    public float GetGame_Time()
    {
        if (!(File.Exists(getPath() + "/gametemp.json")))
        {
            return 0.0f;
        }
        string json = File.ReadAllText(getPath() + "/gametemp.json");
        GameData game = JsonUtility.FromJson<GameData>(json);
        return game.gametime;
    }

    public string[] GetRank_Names()
    {
        if (!(File.Exists(getPath() + "/highscore.json")))
        {
            return null;
        }
        string json = File.ReadAllText(getPath() + "/highscore.json");
        ScoreData board = JsonUtility.FromJson<ScoreData>(json);
        return board.playername;
    }

    public int[] GetRank_Scores()
    {
        if (!(File.Exists(getPath() + "/highscore.json")))
        {
            return null;
        }
        string json = File.ReadAllText(getPath() + "/highscore.json");
        ScoreData board = JsonUtility.FromJson<ScoreData>(json);
        return board.highscore;
    }

    // OTHER
    public void deleteSave(string name)
    {
        if (File.Exists(getPath() + "/" + name + ".json"))
        {
            File.Delete(getPath() + "/" + name + ".json");
        }
    }

    public void setLastDifficulty(int newDif)
    {
        string json = File.ReadAllText(getPath() + "/config.json");
        ConfigData config = JsonUtility.FromJson<ConfigData>(json);
        config.lastused = newDif;
        string json_new = JsonUtility.ToJson(config);
        File.WriteAllText(getPath() + "/config.json", json_new);
    }
}
