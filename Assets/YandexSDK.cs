using System.Collections;
using System.Collections.Generic;
using System;
using System.Runtime.InteropServices;
using UnityEngine;

public class YandexSDK : MonoBehaviour
{
    [DllImport("__Internal")]
    private static extern void ShowFullscreenAdv();

    [DllImport("__Internal")]
    private static extern void ShowRewardedAdv(string id);

    public event Action<string> OnRewardedAdvWatched = null;

    public void ShowFullscreenAd()
    {
#if UNITY_EDITOR
        Debug.Log("Initiator: ShowFullscreenAd");
#elif UNITY_WEBGL
        ShowFullscreenAdv();
#endif
    }

    public void ShowRewardedAd(string id)
    {
#if UNITY_EDITOR
        OnRewardedAdvWatched?.Invoke(id);
#elif UNITY_WEBGL
        ShowRewardedAdv(id);
#endif
    }

    // send message callbacks

    private void OnInterstitialClosed()
    {

    }

    private void OnInterstitialOpen()
    {

    }

    private void OnInterstitialError(string errorJsonData)
    {
        
    }

    private void OnRewardedAdOpened(string id)
    {

    }

    private void OnRewardedAdWatched(string id)
    {
        OnRewardedAdvWatched?.Invoke(id);
    }

    private void OnRewardedAdClosed(string id)
    {

    }

    private void OnRewardedAdError(string errorJsonData)
    {

    }
}
