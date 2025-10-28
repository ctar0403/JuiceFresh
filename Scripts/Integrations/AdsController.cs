using UnityEngine;
using System.Collections;
#if UNITYADS
using UnityEngine.Advertisements;
#endif

public class AdsController : MonoBehaviour {
    public static AdsController THIS;




    void Start()
    {
        //Gley.MobileAds.API.Initialize(OnInitialized);
	Debug.Log("adsinti");
    }

    private void OnInitialized()
    {
        //Show ads only after this method is called
        //This callback is not mandatory if you do not want to show banners as soon as your app starts.
    }

    
public void ShowBanner()
{
   
    //Gley.MobileAds.API.ShowBanner(BannerPosition.Bottom, BannerType.Banner);
    // Gley.MobileAds.API.ShowBanner();
}
public void HideBanner()
{
    //Gley.MobileAds.API.HideBanner();
}

int coins = 0;

public void ShowRewardedVideo()
{
   // Gley.MobileAds.API.ShowRewardedVideo(CompleteMethod);
}

private void CompleteMethod(bool completed)
{
    if (completed)
    {
        coins += 100;
    }
}

public void ShowInterstitial()
{
   // Gley.MobileAds.API.ShowInterstitial();
}







    public void ShowRewardedAds() {
        //#if UNITYADS
        //        if (Advertisement.IsReady())
        //        {
        //            Advertisement.Show(rewardedVideoZone, new ShowOptions
        //            {
        //                resultCallback = result =>
        //                {
        //                    if (result == ShowResult.Finished)
        //                    {
        //                        CheckRewardedAds();
        //                    }
        //                }
        //            });
        //        }
        //#endif
    }

}


