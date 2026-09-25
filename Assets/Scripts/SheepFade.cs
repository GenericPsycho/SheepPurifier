using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class SheepFade : MonoBehaviour
{
    private float hexVal;
    private SheepController ogSheep;
    private Image img;
    private Animator anim;


    void Start()
    {
        img = GetComponent<Image>();
        anim = GetComponent<Animator>();
        StartCoroutine(fadeEffect());
    }

    public void setExternals(float f, SheepController sc)
    {
        ogSheep = sc;
        hexVal = f;
    }

    private IEnumerator fadeEffect()
    {
        ogSheep.setPureREADONLY(hexVal == 0.0f ? false : true);
        img.color = new Color(hexVal, hexVal, hexVal, 0);
        anim.SetTrigger("Fade");
        yield return new WaitForSeconds(0.16f);
        ogSheep.setPure(hexVal == 0.0f ? false : true);
        yield return new WaitForSeconds(0.25f);
        Destroy(this.gameObject);
    }
}
