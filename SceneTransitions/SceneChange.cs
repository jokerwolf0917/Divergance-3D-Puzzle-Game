using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System;

public class SceneChange : MonoBehaviour
{
    public Animator animatorA;
    public Animator animatorB;
    public Button btnA;
    public AudioSource music;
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
        animatorA.SetBool("FlewIn", false);
        animatorA.SetBool("FlewOut", true);
        animatorB.SetBool("FadeIn", true);
        animatorB.SetBool("FadeOut", false);

        yield return new WaitForSeconds(1);

        AsyncOperation async = SceneManager.LoadSceneAsync(index);
        async.completed += OnLoadedScene;
    }

    private void OnLoadedScene(AsyncOperation obj)
    {
        animatorA.SetBool("FlewIn", true);
        animatorA.SetBool("FlewOut", false);
        animatorB.SetBool("FadeIn", false);
        animatorB.SetBool("FadeOut", true);
    }
    
}
