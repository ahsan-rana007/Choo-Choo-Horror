using EasyMobile;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;
public class Ad_Manager : MonoBehaviour
{
    public static Ad_Manager instance;
    bool ad_watched;
    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(this);
        }
        else
            Destroy(this);
    }
    
    public void Show_Banner() => Advertising.ShowBannerAd(BannerAdPosition.Top, BannerAdSize.SmartBanner);
    public void Hide_Banner() => Advertising.HideBannerAd();
    public void Destroy_Banner() => Advertising.DestroyBannerAd();
    public void Load_Rewarded() => Advertising.LoadRewardedAd();
    public void Show_Interstitial()
    {
        if (Advertising.IsInterstitialAdReady())
            Advertising.ShowInterstitialAd();
    }
}
