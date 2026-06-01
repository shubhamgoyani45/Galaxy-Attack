using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class home : MonoBehaviour
{
    public GameObject modes;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void onplaybtnclick()
    {
        SceneManager.LoadScene("play");
    }
    public void onlevelsbtnclick()
    {
        SceneManager.LoadScene("levels");
    }
    public void onmodesbtnclick()
    {
        modes.SetActive(true);
    }
    public void onkeybtnclick()
    {
        int i = 1;
        PlayerPrefs.SetInt("mode", i);
        modes.SetActive(false);
    }
    public void ontouchbtnclick()
    {
        int i = 2;
        PlayerPrefs.SetInt("mode", i);
        modes.SetActive(false);
    }

    public void onaccslarationbtnclick()
    {
        int i = 3;
        PlayerPrefs.SetInt("mode", i);
        modes.SetActive(false);
    }
    public void onquitbtnclick()
    {
        Application.Quit();
    }
}
