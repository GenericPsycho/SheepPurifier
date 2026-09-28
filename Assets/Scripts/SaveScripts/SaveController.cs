using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SaveController : MonoBehaviour
{
    private SaveData.SettingData settingData;
    private string path = "";

    void Start()
    {
        
    }

    void Update()
    {
        
    }

    private void SettingData()
    {
        settingData = new SaveData.SettingData(1, 1, 0, true);
    }
}
