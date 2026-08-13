using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class ScencesLoader : MonoBehaviour
{
    // Start is called before the first frame update
    public int index = 0;
    public void NextScenes()
    {
        int now = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(now + 1);
    }

    public void Retry()
    {
        int now = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(now);
    }

    // Update is called once per frame
    public void PrevScenes()
    {
        int now = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(now - 1);
    }

    public void TargetLoad()
    {
        SceneManager.LoadScene(index);
    }
}
