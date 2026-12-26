using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ScenesMover : MonoBehaviour
{

    int currentScene;
    int nextScene;

    private void Awake()
    {
         currentScene = SceneManager.GetActiveScene().buildIndex;
      

    }

    public void NextScene()
    {
        nextScene = currentScene + 1;
        SceneManager.LoadScene(nextScene);
    }

    public void BackToHomeScene()
    {
        SceneManager.LoadScene(0);
    }
}
