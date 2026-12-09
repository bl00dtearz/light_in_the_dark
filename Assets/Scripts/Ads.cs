using System;
using GoogleMobileAds.Api;
using GoogleMobileAds.Ump.Api;
using UnityEngine;
using UnityEngine.SceneManagement;

// AdMob in TEST mode: a banner in the main menu, an interstitial between levels
// (at most once every 3 minutes) and a rewarded ad that gives "+1 life".
// Only Google's test IDs (ca-app-pub-3940256099942544/...) are used: real IDs are never used for testing.
// Lives in every scene like the SaveManager: the first copy survives scene loads.
public class Ads : MonoBehaviour
{
    public static Ads Instance;

    const string BannerId = "ca-app-pub-3940256099942544/6300978111";
    const string InterstitialId = "ca-app-pub-3940256099942544/1033173712";
    const string RewardedId = "ca-app-pub-3940256099942544/5224354917";

    // Seconds between two interstitials (the first one also waits this long after the game starts)
    public float interstitialGap = 180f;

    // Test only: the hashed id of your phone (from logcat) shows the consent form as if you were in the EU
    public string consentTestDeviceId = "";

    BannerView banner;
    InterstitialAd interstitial;
    RewardedAd rewarded;
    bool ready;
    float lastInterstitial;

    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += (scene, mode) => UpdateBanner();
    }

    // 1) Ask for consent (UMP). 2) Only if ads may be requested: start the SDK and load the ads.
    void Start()
    {
        MobileAds.RaiseAdEventsOnUnityMainThread = true;   // ad callbacks run on the Unity thread

        // The Editor has no real consent server: start ads right away to see Google's placeholder ads
        if (Application.isEditor) { MobileAds.Initialize(status => StartAds()); return; }

        ConsentRequestParameters request = new ConsentRequestParameters();
        if (consentTestDeviceId != "")
        {
            request.ConsentDebugSettings = new ConsentDebugSettings
            {
                DebugGeography = DebugGeography.EEA,
                TestDeviceHashedIds = new System.Collections.Generic.List<string> { consentTestDeviceId }
            };
        }

        ConsentInformation.Update(request, updateError =>
        {
            if (updateError != null) Debug.Log("Consent: " + updateError.Message);
            // Shows the form only when the law needs it (EU/UK); otherwise calls back at once
            ConsentForm.LoadAndShowConsentFormIfRequired(formError =>
            {
                if (formError != null) Debug.Log("Consent form: " + formError.Message);
                if (ConsentInformation.CanRequestAds()) MobileAds.Initialize(status => StartAds());
            });
        });
    }

    void StartAds()
    {
        ready = true;
        LoadInterstitial();
        LoadRewarded();
        UpdateBanner();
    }

    // Banner: only in the main menu (at the top, away from the buttons), never during play
    void UpdateBanner()
    {
        if (!ready) return;
        bool inMenu = SceneManager.GetActiveScene().name == "MainMenu";
        if (inMenu && banner == null)
        {
            banner = new BannerView(BannerId, AdSize.Banner, AdPosition.Top);
            banner.LoadAd(new AdRequest());
        }
        else if (inMenu) banner.Show();
        else if (banner != null) banner.Hide();
    }

    // Interstitial: the door calls this after a level is completed
    public void ShowInterstitial()
    {
        if (interstitial == null || !interstitial.CanShowAd()) return;
        if (Time.realtimeSinceStartup - lastInterstitial < interstitialGap) return;   // frequency cap: 3 minutes
        lastInterstitial = Time.realtimeSinceStartup;
        interstitial.Show();
    }

    void LoadInterstitial()
    {
        InterstitialAd.Load(InterstitialId, new AdRequest(), (ad, error) =>
        {
            if (error != null) return;
            interstitial = ad;
            ad.OnAdFullScreenContentClosed += () => { ad.Destroy(); LoadInterstitial(); };   // load the next one
        });
    }

    // Rewarded: the death panel shows "+1 LIFE (AD)" only when an ad is ready
    public bool RewardedReady => rewarded != null && rewarded.CanShowAd();

    // onReward runs ONLY when the player watched the ad to the end (the reward callback)
    public void ShowRewarded(Action onReward)
    {
        if (!RewardedReady) return;
        rewarded.Show(reward => onReward());
    }

    void LoadRewarded()
    {
        RewardedAd.Load(RewardedId, new AdRequest(), (ad, error) =>
        {
            if (error != null) return;
            rewarded = ad;
            ad.OnAdFullScreenContentClosed += () => { ad.Destroy(); LoadRewarded(); };
        });
    }
}
