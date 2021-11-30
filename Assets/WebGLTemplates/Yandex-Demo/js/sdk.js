const sdkBridgeName = "[Yandex SDK]";

const options = {
  adv: {
    onAdvClose: wasShown => {
      console.log(`adv closed! ${wasShown}`);
    }
  }
};

function showFullscreenAdv() {
  window.ysdk.adv.showFullscreenAdv({
    callbacks: {
      onClose: (wasShown) => {
        unityInstance.SendMessage(sdkBridgeName, "OnInterstitialClosed");
        console.log(`OnInterstitialClosed: ${wasShown}`);
      },
      onOpen: () => {
        unityInstance.SendMessage(sdkBridgeName, "OnInterstitialOpen");
        console.log("OnInterstitialOpen");
      },
      onError: (error) => {
        unityInstance.SendMessage(sdkBridgeName, "OnInterstitialError", "123");
        console.log("OnInterstitialError", error);
      }
    }
  });
}

function showRewardedAdv(id) {
  window.ysdk.adv.showRewardedVideo({
    callbacks: {
      onOpen: () => {
        unityInstance.SendMessage(sdkBridgeName, "OnRewardedAdOpened", id);
        console.log(`OnRewardedAdOpened: ${id}`);
      },
      onRewarded: () => {
        unityInstance.SendMessage(sdkBridgeName, "OnRewardedAdWatched", id);
        console.log(`OnRewardedAdWatched: ${id}`);
      },
      onClose: () => {
        unityInstance.SendMessage(sdkBridgeName, "OnRewardedAdClosed", id);
        console.log(`OnRewardedAdClosed: ${id}`);
      }, 
      onError: (error) => {
        const data = JSON.stringify({ id });
        unityInstance.SendMessage(sdkBridgeName, "OnRewardedAdError", data);
        console.log("OnRewardedAdError", error);
      }
    }
  });
}

YaGames.init(options).then(ysdk => {
  window.ysdk = ysdk;
  
  console.log("SDK initialized");

  showFullscreenAdv();
});
