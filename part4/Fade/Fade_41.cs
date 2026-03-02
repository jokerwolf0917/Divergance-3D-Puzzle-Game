using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Fade_41 : MonoBehaviour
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
        
    }
    


    private void OnGUI()
    {
        if (danchu)
        {
            alpha += speed * Time.deltaTime;//alphaֵ����ʱ����иı�
            if (alpha >= 1)//alphaֵ����1���г����л�
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
                danchu = false;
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
