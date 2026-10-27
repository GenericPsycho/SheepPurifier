using UnityEngine;
using UnityEngine.UI;

public class LightRadius : MonoBehaviour
{
    public LightController lamp;
    public Sprite[] lightSprite = new Sprite[2];

    void Start()
    {
        gameObject.GetComponent<Image>().sprite = lightSprite[lamp.getTruth() ? 1 : 0];
    }

    void Update()
    {
        transform.position = lamp.transform.position;
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        bool alreadyGot = false;
        for(int i = 0; i < lamp.checkSheep.Length; i++)
        {
            if (!alreadyGot && lamp.checkSheep[i] == null)
            {
                lamp.checkSheep[i] = col.gameObject.GetComponent<SheepController>();
                lamp.checkSheep[i].outlineState(true, lamp.getColor());
                lamp.checkSheep[i].setLamp(true);
                alreadyGot = true;
            }
        }
    }

    void OnTriggerExit2D(Collider2D col)
    {
        for(int i = 0; i < lamp.checkSheep.Length; i++)
        {
            if (lamp.checkSheep[i] == col.gameObject.GetComponent<SheepController>())
            {
                lamp.checkSheep[i].outlineState(false, lamp.getColor());
                lamp.checkSheep[i].setLamp(false);
                lamp.checkSheep[i] = null;
            }
        }
    }
}
