using UnityEngine;
using System.Collections;

public class QuitControl : MonoBehaviour
{
    public GameObject fadeGame, fadeScene, lostWarning;
    public bool deleteScore;
    string scene;
    Animator anim;
    void Start()
    {
        anim = GetComponent<Animator>();
    }

    public void setScene(string sceneName)
    {
        scene = sceneName;
        lostWarning.SetActive(scene != "");
    }
    
    public void quitGame()
    {
        FMODController.instance.PlayOneShot(FMODController.instance.ButtonPress, this.transform.position);
        if(!deleteScore)
            StartCoroutine(quit());
        else
        {
            PrefControl.instance.WipeScore();
            closeWindow();
        }
    }
    public void closeWindow()
    {
        FMODController.instance.PlayOneShot(FMODController.instance.ButtonPress, this.transform.position);
        StartCoroutine(close());
    }

    private IEnumerator quit()
    {
        if(scene == "")
        {          
            GameObject traQ = Instantiate(fadeGame, new Vector3(0.0f, 0.0f, 0.0f), Quaternion.identity);
            traQ.transform.SetParent(GameObject.FindGameObjectWithTag("Canvas").transform, false);
            yield return new WaitForSecondsRealtime(0.25f);
            Application.Quit();
            Debug.Log("Quitting...");
        }
        else
        {
            GameObject tra = Instantiate(fadeScene, new Vector3(0.0f, 0.0f, 0.0f), Quaternion.identity);
            tra.transform.SetParent(GameObject.FindGameObjectWithTag("Canvas").transform, false);
            tra.GetComponent<TransitionControl>().SetSceneString(scene);
            yield return null;
        }
    }

    private IEnumerator close()
    {
        anim.SetTrigger("Close");
        yield return new WaitForSecondsRealtime(0.25f);
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if(player != null)
            player.GetComponent<GameController>().SetUnpause(true);
        Destroy(this.gameObject);
    }
}
