using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System;

public class SceneChange_1 : MonoBehaviour
{
    public Animator animatorA;

    public AudioSource music_effect;
    void Start()
    {
        DontDestroyOnLoad(music_effect);
        
        
        

    }


    IEnumerator LoadScene(int index)
    {
        animatorA.SetBool("FadeIn", true);
        animatorA.SetBool("FadeOut", false);

        yield return new WaitForSeconds(1);

        AsyncOperation async = SceneManager.LoadSceneAsync(index);
        async.completed += OnLoadedScene;
    }

    private void OnLoadedScene(AsyncOperation obj)
    {
        animatorA.SetBool("FadeIn", false);
        animatorA.SetBool("FadeOut", true);
    }
    
}
