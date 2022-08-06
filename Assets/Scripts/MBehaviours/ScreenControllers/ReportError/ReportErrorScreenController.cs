using System;
using TinyMessenger;
using Zenject;

public class ReportErrorScreenController : ScreenController<ReportErrorScreenView>
{

    [Inject]
    protected void Inject(ReportErrorScreenView.Factory factory)
    {
        _Factory = factory;
    }

    protected override void ShowScreen(bool animated, float remainingAnimationTime)
    {
        base.ShowScreen(animated, remainingAnimationTime);
        _View.AnimateEntrance(0.5f);

        TinyMessengerHub
            .Instance
            .Publish(Msg.LogScreenView.Get("Report Error"));
    }

    protected override void HandleScreenExitTransitionAnimation(bool animated, Action<float> showNextScreen)
    {
        showNextScreen(0.5f);
        _View.AnimateDeparture(0.5f);
    }
}
