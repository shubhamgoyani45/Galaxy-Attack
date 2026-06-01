using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.Tracing;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class levels : MonoBehaviour
{
    public Button[] btns;
    public Sprite tickimg;
    int levelno;
    // Start is called before the first frame update
    void Start()
    {
        levelno = PlayerPrefs.GetInt("levelno", 1);
        for(int i = 0; i < levelno; i++)
        {
            if (i == levelno-1)
            {
                //btns[i].GetComponent<Image>().sprite = null;

            }
            if (i <= levelno-2)
            {
                btns[i].GetComponent <Image>().sprite = tickimg;
            }
            btns[i].GetComponentInChildren<Text>().text = (i+1).ToString();
            btns[i].interactable = true;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void onlevelbtnclick(int i)
    {
        PlayerPrefs.SetInt("levelno", i);
        SceneManager.LoadScene("play");
    }
}
