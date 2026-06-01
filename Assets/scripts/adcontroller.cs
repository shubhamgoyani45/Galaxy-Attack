using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using GoogleMobileAds.Sample;

public class adcontroller : MonoBehaviour
{
    BannerViewController banner;
    // Start is called before the first frame update
    void Start()
    {
        banner = FindObjectOfType<BannerViewController>();
        banner.CreateBannerView();
        banner.LoadAd();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
