using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class ToastyEasterEgg : MonoBehaviour
{
    public bool summon;
    private Animator anim;
    void Start()
    {
        if (!summon)
        {
            anim = GetComponent<Animator>();
            StartCoroutine(easterEggStart());
        }
    }

    public void summonToasty(GameObject prefab)
    {
        GameObject p = Instantiate(prefab, new Vector3(0.0f, 0.0f, 0.0f), Quaternion.identity);
        p.transform.SetParent(GameObject.FindGameObjectWithTag("Canvas").transform, false);
    }

    private IEnumerator easterEggStart()
    {
        anim.SetTrigger("Enter");
        FMODController.instance.PlayTable(2);
        yield return new WaitForSeconds(0.7f);
        anim.SetTrigger("Exit");
        yield return new WaitForSeconds(0.25f);
        Destroy(this.gameObject);
    }
}