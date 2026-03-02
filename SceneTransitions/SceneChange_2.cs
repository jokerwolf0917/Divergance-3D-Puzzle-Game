using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System;

public class SceneChange_2 : MonoBehaviour
{
    public Animator animatorA;
    public Button btnA;
    public AudioSource music_effect;
    void Start()
    {
        btnA.onClick.AddListener(LoadSceneA);     
        DontDestroyOnLoad(music_effect); 
        
    }

    private void LoadSceneA()
    {
        music_effect.Play();
        StartCoroutine(LoadScene(1));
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
