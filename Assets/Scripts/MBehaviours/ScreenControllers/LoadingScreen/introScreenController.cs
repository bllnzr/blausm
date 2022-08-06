using System;
using TinyMessenger;
using Zenject;

public class introScreenController  : ScreenController<LoadingScreenView> {

    private bool _IsInitialised = false;
    
    [Inject]
    protected void Inject(LoadingScreenView.Factory factory) {
        _Factory = factory;
    }

    protected override void ShowScreen(bool animated, float remainingAnimationTime) {
        base.ShowScreen(animated, remainingAnimationTime);
        
        transform.SetAsLastSibling();
        
        TinyMessengerHub
            .Instance
            .Publish(Msg.LogScreenView.Get("Loading Screen"));
    }
}
