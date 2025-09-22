using UnityEngine;
using UnityEngine.SceneManagement;

public class EndPanelScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
    public void NextScene()
    {
        int i = SceneManager.GetActiveScene().buildIndex;
        int next = (i + 1) % SceneManager.sceneCountInBuildSettings;
        SceneManager.LoadScene(next);
    }

    public void ReloadCurrent()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        Debug.Log("level1 failed" + SceneManager.GetActiveScene().buildIndex);
       // Time.timeScale = 1f;
    }
}
