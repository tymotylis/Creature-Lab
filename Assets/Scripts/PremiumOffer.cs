using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System;
using UnityEngine.Advertisements;

public class PremiumOffer : MonoBehaviour, IUnityAdsShowListener
{
    public GameObject BeforeBuyingPremium;
    public GameObject AfterBuyingPremium;   
    public TMP_Text PremiumPrice;
    public TMP_Text InjectionTime;
    public TMP_Text InjectionAmount;

    private const int injectionDelay = 900;

    void Start()
    {
    }

    private void Update()
    {
        (int, int) timer = TimeToNextInjection();

        if (timer.Item1 == 0 && timer.Item2 == 0)
        {
            InjectionTime.text = "Free";
        }
        else
        {
            InjectionTime.text = string.Format("avaiable in {0}:{1}", timer.Item1, timer.Item2.ToString().PadLeft(2, '0'));
        }

        InjectionAmount.text = string.Format("<sprite=1>{0}", GameSaveLoader.MoneyInjectionAmount * (GameSaveLoader.BoughtPremium ? GameSaveLoader.PremiumMultiplier : 1));
    }

    public void Show()
    {
        if (GameSaveLoader.BoughtPremium)
        {
            BeforeBuyingPremium.SetActive(false);
            AfterBuyingPremium.SetActive(true);
        }
        else
        {
            PremiumPrice.text = GameSaveLoader.Manager.PremiumOfferString;// string.Format("Buy ({0})", );
        }
        gameObject.SetActive(true);
    }

    public void TryToBuyPremium()
    {
        GameSaveLoader.Manager.TryToBuyPremium(gameObject);
    }

    public void MoneyInjection()
    {
        if (TimeToNextInjection() == (0, 0))
        {
            if (GameSaveLoader.BoughtPremium)
            {
                GameSaveLoader.InjectedMoney();
            }
            else
            {
                if (GameSaveLoader.Manager.RewardAdReady)
                {
                    GameSaveLoader.Manager.ShowRewardedAd(this);
                }
                else
                {
                    GameSaveLoader.Pinger.Ping("Ad not ready yet");
                }
            }
        }
    }

    private (int, int) TimeToNextInjection()
    {
        int timeSinceLastAd = Mathf.CeilToInt((float)(System.DateTime.Now - GameSaveLoader.ShopData.PrevMoneyInjection).TotalSeconds);
        int timeToNextAd = injectionDelay - timeSinceLastAd;

        int minutes = Mathf.FloorToInt((float)timeToNextAd / 60.0f);
        if (minutes < 0) minutes = 0;
        int seconds = Mathf.FloorToInt(timeToNextAd - minutes * 60);
        if (seconds < 0) seconds = 0;

        return (minutes, seconds);

    }

    public void OnUnityAdsShowComplete(string placementId, UnityAdsShowCompletionState showCompletionState)
    {
        GameSaveLoader.InjectedMoney();
    }

    public void OnUnityAdsShowFailure(string placementId, UnityAdsShowError error, string message)
    {
        GameSaveLoader.Pinger.Ping("Ad show failed (" + message + ")");
    }

    public void OnUnityAdsShowStart(string placementId)
    {
    }

    public void OnUnityAdsShowClick(string placementId)
    {
    }

    
}
