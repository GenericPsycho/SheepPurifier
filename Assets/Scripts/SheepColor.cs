using UnityEngine;
using UnityEngine.UI;

public class SheepColor : MonoBehaviour
{
    public GameObject sheep;
    public Color[] sheepSkin = new Color[10];
    private int id = -1;
    private Image img;

    void Start()
    {
        img = GetComponent<Image>();
    }

    void Update()
    {
        SheepController sheepCode = sheep.GetComponent<SheepController>();
        SheepHelp sheepCodeAlt = sheep.GetComponent<SheepHelp>();
        int gottenID = sheepCode != null ? sheepCode.getID() : sheepCodeAlt.getID();
        if (id != gottenID)
        {
            id = gottenID;
            img.color = sheepSkin[id];
        }
    }
}
