using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class SheepPoints : MonoBehaviour
{
    private TMP_Text txt;
    private Animator anim;
    private int pointDis;
    void Start()
    {
        txt = GetComponent<TMP_Text>();
        anim = GetComponent<Animator>();
        StartCoroutine(animationTimer());
    }

    public void setExternals(int i)
    {
        pointDis = i;
    }

    private IEnumerator animationTimer()
    {
        txt.text = "+" + pointDis;
        anim.SetTrigger("Appear");
        yield return new WaitForSeconds(0.75f);
        Destroy(this.gameObject);
    }
}
