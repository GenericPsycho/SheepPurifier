using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SaveData
{
    public string rank_name;
    public float volume_music, volume_sfx;
    public int language, rank_score;
    public bool subtitles;

    public SettingData(float music, float sfx, int lang, bool sub)
    {
        this.volume_music = music;
        this.volume_sfx = sfx;
        this.language = lang;
        this.subtitles = sub;
    }

    public RankData(string name, int score)
    {
        this.rank_name = name;
        this.rank_score = score;
    }
}
