using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using GoogleMobileAds.Sample;

public class loss : MonoBehaviour
{
    InterstitialAdController inter;
    // Start is called before the first frame update
    void Start()
    {
        inter = FindObjectOfType<InterstitialAdController>();
        inter.LoadAd();
        inter.ShowAd();

    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void onretrybtnclick()
    {
        SceneManager.LoadScene("play");
    }
    public void onhomebtnclick()
    {
        SceneManager.LoadScene("home");
    }
}
