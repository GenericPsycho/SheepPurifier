using UnityEngine;
using TMPro;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Settings;

public class SheepHelp : MonoBehaviour
{
    public int id;
    public TMP_Text[] texts = new TMP_Text[2];

    void Update()
    {
        if(texts[0].text != LocalizationSettings.StringDatabase.GetLocalizedString("SheepHelp", "HelpTitle" + id))
            texts[0].text = LocalizationSettings.StringDatabase.GetLocalizedString("SheepHelp", "HelpTitle" + id);
        if(texts[1].text != LocalizationSettings.StringDatabase.GetLocalizedString("SheepHelp", "HelpDesc" + id))
            texts[1].text = LocalizationSettings.StringDatabase.GetLocalizedString("SheepHelp", "HelpDesc" + id);
    }

    public int getID()
    {
        return id;
    }
}
