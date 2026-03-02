using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Fade_4 : MonoBehaviour
{
    public Texture image;

    float alpha = 0f;
    public static bool danchu = false;
    public static bool danchu1 = false;

    
    public static bool danru = false;

    public float speed;
    void Start()
    {

        GameObject obj = GameObject.Find("music");
        if (obj)
        {
            Destroy(obj);
        }
        DontDestroyOnLoad(gameObject);
    }

    private void OnGUI()
    {
        if (danchu)
        {
            alpha += speed * Time.deltaTime;//alphaֵ����ʱ����иı�
            if (alpha >= 1)//alphaֵ����1���г����л�
            {
                SceneManager.LoadScene(7);
                danchu = false;
                danru = true;
            }
    
        }
        if (danchu1)
        {
            alpha += speed * Time.deltaTime;//alphaֵ����ʱ����иı�
            if (alpha >= 1)//alphaֵ����1���г����л�
            {
                SceneManager.LoadScene(2);
                danchu1 = false;
                danru = true;
            }

        }
        
        if (danru)
        {
            alpha -= 0.1f * Time.deltaTime;
            if (alpha <= 0)
            {
                danru = false;
            }
        }
        GUI.color = new Color(GUI.color.r, GUI.color.g, GUI.color.b, alpha);
        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), image);

    }
}
