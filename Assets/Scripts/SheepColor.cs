using UnityEngine;
using UnityEngine.UI;

public class SheepColor : MonoBehaviour
{
    public GameObject sheep;
    public Color[] sheepSkin = new Color[10];
    public Color defaultSkin = new Color();
    public bool isEyes = false;
    private int id = -1;
    private Image img;
    private Color[] pvEyes = new Color[10];

    void Start()
    {
        img = GetComponent<Image>();
        img.color = defaultSkin;
        if (isEyes)
        {
            pvEyes = sheep.gameObject.transform.GetChild(0).GetComponent<SheepColor>().sheepSkin;
        }
    }

    void Update()
    {
        SheepController sheepCode = sheep.GetComponent<SheepController>();
        SheepHelp sheepCodeAlt = sheep.GetComponent<SheepHelp>();
        int gottenID = sheepCode != null ? sheepCode.getID() : sheepCodeAlt.getID();
        if (id != gottenID)
        {
            id = gottenID;
            img.color = (id == -1) ? defaultSkin : sheepSkin[id];
            if (sheepCodeAlt == null && isEyes && id == 9)
            {
                img.color = pvEyes[sheepCode.getRealID()];
            }
        }
    }
}
