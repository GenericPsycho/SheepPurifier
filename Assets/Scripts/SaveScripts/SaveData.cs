using UnityEngine;

public class ConfigData
{
    public float volume_music, volume_sfx, volume_voice;
    public int language, lastused;
    public bool subtitles;
}

public class ScoreData
{
    public string[] playername;
    public int[] highscore;
}

public class GameData
{
    public int difficulty, sheepchance, cookiechance;
    public float gametime;
}
