using System;
using TinyMessenger;
using Zenject;
public class profilesetupcontroller : ScreenController<profilesetupview>
{

    [Inject]
    protected void Inject(profilesetupview.Factory factory)
    {
        _Factory = factory;
    }
    protected override void ShowScreen(bool animated, float remainingAnimationTime)
    {
        base.ShowScreen(animated, remainingAnimationTime);

        transform.SetAsLastSibling();

        TinyMessengerHub
            .Instance
            .Publish(Msg.LogScreenView.Get("Loading Screen"));
    }
}
