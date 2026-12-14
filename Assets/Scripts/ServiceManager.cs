using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Advertisements;
using UnityEngine.Purchasing;
using UnityEngine.UI;
using System;
using GooglePlayGames;
using GooglePlayGames.BasicApi;
using UnityEngine.SocialPlatforms;

public class ServiceManager : MonoBehaviour, IStoreListener, IUnityAdsInitializationListener, IUnityAdsLoadListener, IUnityAdsShowListener
{
    public bool RewardAdReady { get { return rewardAdReady; } }
    public string PremiumOfferString { get { return premiumOfferString; } }
    public float TopSpeed { get; set; }
    public float TopJumpHeight { get; set; }
    public bool ConnectedToPlayGames { get { return connectedToPlayGames; } }
    public bool InitializationComplete { get { return true; } }

    bool iapInitialized;
    bool adsInitialized;
    bool connectedToPlayGames;

    IStoreController iapController; // The Unity Purchasing system.
    bool rewardAdReady;
    private GameObject buyerMenu;
    private string premiumOfferString = "";
    private float prevAchievementUpdate;
    private float topReportedSpeed;
    private float topReportedJumpHeight;
    private bool gameServicesPinged;
    private bool adsPinged;
    private bool purchasesPinged;

    private const float randomAdDelay = 300;
    private const string premiumID = "premium";
    private const float updateDelay = 1;

#if UNITY_IOS
    public const string gameID = "4916886";
    private const string normalAdID = "Interstitial_iOS";
    private const string rewardAdID = "Rewarded_iOS";
    private const string bannerAdID = "Banner_iOS";
#elif UNITY_ANDROID
    public const string gameID = "4916887";
    private const string normalAdID = "Interstitial_Android";
    private const string rewardAdID = "Rewarded_Android";
    private const string bannerAdID = "Banner_Android";
#endif

    void Awake()
    {
        //check if this is the first instance
        var predecessors = UnityEngine.Object.FindObjectsOfType<ServiceManager>();
        if (predecessors.Length > 1)
        {
            DestroyImmediate(gameObject);
            return;
        }

        GameSaveLoader.Manager = this;
        //manage events
        SceneManager.sceneLoaded += OnSceneLoaded;
        DontDestroyOnLoad(gameObject);

        //initialize IAP. After it's done, the script will get an OnInitialized or OnInitializeFailed call
        var builder = ConfigurationBuilder.Instance(StandardPurchasingModule.Instance());
        builder.AddProduct(premiumID, ProductType.NonConsumable);
        UnityPurchasing.Initialize(this, builder);

        //initialize ads
        if (!GameSaveLoader.BoughtPremium) Advertisement.Initialize(gameID, false, this);

        //initialize play games services
        PlayGamesPlatform.Activate();
        PlayGamesPlatform.Instance.Authenticate(ProcessAuthentication);

        //PlayGamesPlatform.Instance.ReportProgress("MyGooglePlayAchievementIdHere", 100.0f, callback);
    }

    private void Update()
    {
        if (Time.time - prevAchievementUpdate >= updateDelay)
        {
            UpdateSpeed();
            UpdateJumpHeight();

            prevAchievementUpdate = Time.time;

            //if (!PlayGamesPlatform.Instance.IsAuthenticated()) connectedToPlayGames = false;
        }
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (adsInitialized) AdsReady(false);
    }

    public void ExperimentProgress(int currentProgress)
    {
        Debug.Log("finished " + currentProgress + " experiments");

        if (connectedToPlayGames)
        {
            PlayGamesPlatform.Instance.SetStepsAtLeast("CgkIqef9lMMMEAIQBA", currentProgress, (bool success) => { });
            PlayGamesPlatform.Instance.SetStepsAtLeast("CgkIqef9lMMMEAIQBQ", currentProgress, (bool success) => { });
            PlayGamesPlatform.Instance.SetStepsAtLeast("CgkIqef9lMMMEAIQBg", currentProgress, (bool success) => { });
            PlayGamesPlatform.Instance.SetStepsAtLeast("CgkIqef9lMMMEAIQBw", currentProgress, (bool success) => { });
            PlayGamesPlatform.Instance.SetStepsAtLeast("CgkIqef9lMMMEAIQCA", currentProgress, (bool success) => { });
            PlayGamesPlatform.Instance.SetStepsAtLeast("CgkIqef9lMMMEAIQCQ", currentProgress, (bool success) => { });
            PlayGamesPlatform.Instance.SetStepsAtLeast("CgkIqef9lMMMEAIQCg", currentProgress, (bool success) => { });
        }
    }

   

    public void UnlockAchievement(string id)
    {
        Debug.Log("finished achievement " + id);

        if (connectedToPlayGames) Social.ReportProgress(id, 100, (bool success) => { });
    }

    public void ShowRewardedAd(IUnityAdsShowListener listener)
    {
        Advertisement.Show(rewardAdID, listener);
        rewardAdReady = false;
        Advertisement.Load(rewardAdID, this);
    }

    public void TryToBuyPremium(GameObject buyerMenu)
    {
        this.buyerMenu = buyerMenu;

        PlayerPrefs.SetInt("PreferDoubleMoney", 1);
        iapController.InitiatePurchase(premiumID);
    }

    public void PlayGamesButton()
    {
        PlayGamesPlatform.Instance.ManuallyAuthenticate(ProcessAuthentication);
    }

    private void UpdateSpeed()
    {
        if (TopSpeed > topReportedSpeed)
        {
            //human
            float barrier = 1.9f;
            if (topReportedSpeed < barrier && TopSpeed >= barrier) UnlockAchievement("CgkIqef9lMMMEAIQCw");
            //bear
            barrier = 3.3f;
            if (topReportedSpeed < barrier && TopSpeed >= barrier) UnlockAchievement("CgkIqef9lMMMEAIQDA");
            //tiger
            barrier = 5.1f;
            if (topReportedSpeed < barrier && TopSpeed >= barrier) UnlockAchievement("CgkIqef9lMMMEAIQDQ");
            //greyhound
            barrier = 6.6f;
            if (topReportedSpeed < barrier && TopSpeed >= barrier) UnlockAchievement("CgkIqef9lMMMEAIQDg");
            //hare
            barrier = 7.4f;
            if (topReportedSpeed < barrier && TopSpeed >= barrier) UnlockAchievement("CgkIqef9lMMMEAIQDw");
            //cheetah
            barrier = 10f;
            if (topReportedSpeed < barrier && TopSpeed >= barrier) UnlockAchievement("CgkIqef9lMMMEAIQEA");

            if (connectedToPlayGames) Social.ReportScore(Mathf.RoundToInt(TopSpeed * 100), "CgkIqef9lMMMEAIQAQ", (bool success) => { });
            topReportedSpeed = TopSpeed;
        }
    }

    private void UpdateJumpHeight()
    {
        if (TopJumpHeight > topReportedJumpHeight)
        {
            //flea
            float barrier = 0.5f;
            if (topReportedJumpHeight < barrier && TopJumpHeight >= barrier) UnlockAchievement("CgkIqef9lMMMEAIQEQ");
            //froghopper
            barrier = 1.4f;
            if (topReportedJumpHeight < barrier && TopJumpHeight >= barrier) UnlockAchievement("CgkIqef9lMMMEAIQEg");
            //rabbit
            barrier = 2f;
            if (topReportedJumpHeight < barrier && TopJumpHeight >= barrier) UnlockAchievement("CgkIqef9lMMMEAIQEw");
            //horse
            barrier = 4.9f;
            if (topReportedJumpHeight < barrier && TopJumpHeight >= barrier) UnlockAchievement("CgkIqef9lMMMEAIQFA");
            //goat
            barrier = 7.3f;
            if (topReportedJumpHeight < barrier && TopJumpHeight >= barrier) UnlockAchievement("CgkIqef9lMMMEAIQFQ");
            //cougar
            barrier = 12f;
            if (topReportedJumpHeight < barrier && TopJumpHeight >= barrier) UnlockAchievement("CgkIqef9lMMMEAIQFg");

            if (connectedToPlayGames) Social.ReportScore(Mathf.RoundToInt(TopJumpHeight * 100), "CgkIqef9lMMMEAIQAg", (bool success) => { });
            topReportedJumpHeight = TopJumpHeight;
        }
    }

    //play games initialized
    internal void ProcessAuthentication(SignInStatus status)
    {
        if (status == SignInStatus.Success)
        {
            connectedToPlayGames = true;
            Debug.Log("play games connected");
        }
        else
        {
            Debug.Log("play games failed");
        }

        gameServicesPinged = true;
        GameSaveLoader.LoadGameSave();
    }

    //IAP initialized
    public void OnInitialized(IStoreController controller, IExtensionProvider extensions)
    {
        purchasesPinged = true;
        iapInitialized = true;
        iapController = controller;

        Product product = controller.products.WithID(premiumID);
        premiumOfferString = product.metadata.localizedPriceString;
        if (product != null && product.hasReceipt) GameSaveLoader.BoughtPremium = true;
    }

    //ads initialized
    public void OnInitializationComplete()
    {
        adsPinged = true;
        AdsReady(true);
    }

    private void AdsReady(bool firstTime)
    {
        adsInitialized = true;
        if (GameSaveLoader.BoughtPremium || (GameSaveLoader.ShopData.CurrentBundle == 0 && GameSaveLoader.ShopData.FinishedLevels.Count == 0)) return;

        string sceneName = SceneManager.GetActiveScene().name;
        if (sceneName == "TrainingGrounds")
            Advertisement.Load(bannerAdID, this);
        else
        {
            Advertisement.Banner.Hide();

            if (sceneName == "AgentControl" && !firstTime)
                Advertisement.Load(normalAdID, this);
            Advertisement.Load(rewardAdID, this);
        }
    }

    //IAP failed
    public void OnInitializeFailed(InitializationFailureReason error)
    {
        purchasesPinged = true;
        GameSaveLoader.Pinger.Ping("In-app purchase initialization failed (" + error + ")");
    }

    //ads failed
    public void OnInitializationFailed(UnityAdsInitializationError error, string message)
    {
        adsPinged = true;
        GameSaveLoader.Pinger.Ping("ad initialization failed (" + message + ")");
    }

    //something bought
    public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs args)
    {
        //Retrieve the purchased product
        var product = args.purchasedProduct;

        //Add the purchased product to the players inventory
        if (product.definition.id == premiumID)
        {
            GameSaveLoader.BoughtPremium = true;
            buyerMenu.SetActive(false);
        }

        Debug.Log($"Purchase Complete - Product: {product.definition.id}");

        //We return Complete, informing IAP that the processing on our side is done and the transaction can be closed.
        return PurchaseProcessingResult.Complete;
    }

    //buying failed
    public void OnPurchaseFailed(Product product, PurchaseFailureReason failureReason)
    {
        GameSaveLoader.Pinger.Ping($"Purchase failed ({failureReason})");
    }

    //ad loaded
    public void OnUnityAdsAdLoaded(string adUnitId)
    {
        if (GameSaveLoader.BoughtPremium) return;

        if (adUnitId.Equals(bannerAdID))
        {
            Advertisement.Banner.SetPosition(BannerPosition.BOTTOM_CENTER);
            Advertisement.Banner.Show(bannerAdID);
        }
        else if (adUnitId.Equals(normalAdID))
        {
            //test time
            System.DateTime now = System.DateTime.Now;

            float timeSinceLastAd = (float)(now - GameSaveLoader.ShopData.PrevRandomAd).TotalSeconds;
            Debug.Log(timeSinceLastAd + " since last ad");
            if (timeSinceLastAd >= randomAdDelay)
            {
                Advertisement.Show(normalAdID, this);
                GameSaveLoader.RandomAdShown();
            }
        }
        else if (adUnitId.Equals(rewardAdID))
        {
            rewardAdReady = true;
        }
    }

    public void OnUnityAdsFailedToLoad(string placementId, UnityAdsLoadError error, string message)
    {
        GameSaveLoader.Pinger.Ping("Ad load failed (" + message + ")");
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

    public void OnUnityAdsShowComplete(string placementId, UnityAdsShowCompletionState showCompletionState)
    {
    }
}
