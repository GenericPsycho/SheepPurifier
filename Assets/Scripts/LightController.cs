using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class LightController : MonoBehaviour
{
    public bool isTruth; // False = Apathy (Default); True = Truth
    public Sprite[] lamp = new Sprite[2];
    public Color[] outlineColor = new Color[2];
    public GameObject radius;
    private int collideCheck;
    private bool drag;
    private Vector3 offset, startPos;
    private Image img;
    private Color useColor;
    public SheepController[] checkSheep = new SheepController[6];
    GameObject player;

    void Start()
    {
        if (radius != null)
        {
            radius.SetActive(false);
        }
        startPos = transform.position;
        collideCheck = isTruth ? 9 : 2;
        useColor = isTruth ? outlineColor[1] : outlineColor[0];
        gameObject.GetComponent<Image>().sprite = lamp[isTruth ? 1 : 0];
        player = GameObject.FindGameObjectWithTag("Player");
    }
    void Update()
    {
        if(player != null)
        {
            bool pause = player.GetComponent<GameController>().GetPaused();
            if (pause)
                drag = false;
            if(!drag && pause)
                transform.position = startPos;
        }
        if (drag)
            transform.position = Camera.main.ScreenToWorldPoint(Input.mousePosition) + offset;
        if(radius != null)
            radius.SetActive(drag);
    }
    
    public void startDrag()
    {
        FMODController.instance.PlayOneShot(FMODController.instance.ButtonPress, this.transform.position);
        offset = transform.position - Camera.main.ScreenToWorldPoint(Input.mousePosition);
        drag = true;
    }

    public void endDrag()
    {
        foreach(SheepController sheep in checkSheep)
        {
            if (sheep != null)
            {
                bool rid = (sheep != null && sheep.getID() == collideCheck);
                if (rid)
                    sheep.purifySheep(2);
            }
            drag = false;
            if (player != null)
                transform.position = !player.GetComponent<GameController>().GetPaused() ? startPos : transform.position;
            else
                transform.position = startPos;
        }
    }
/*
    void OnTriggerEnter2D(Collider2D col)
    {
        checkSheep = col.gameObject.GetComponent<SheepController>();
        checkSheep.outlineState(true, useColor);
    }

    void OnTriggerExit2D(Collider2D col)
    {
        checkSheep.outlineState(false, useColor);
        checkSheep = null;
    }
*/
    public Color getColor()
    {
        return useColor;
    }
    
    public bool getTruth()
    {
        return isTruth;
    }
}
