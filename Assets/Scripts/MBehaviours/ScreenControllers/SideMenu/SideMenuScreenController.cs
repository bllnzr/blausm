using System;
using Zenject;

public class SideMenuScreenController : ScreenController<SideMenuView>
{
    [Inject]



    protected void Inject(SideMenuView.Factory factory)
    {
        _Factory = factory;
    }

    protected override void ShowScreen(bool animated, float remainingAnimationTime)
    {
        base.ShowScreen(animated, remainingAnimationTime);

        _View.AnimateEntrance(0.5f);
    }

    protected override void HandleScreenExitTransitionAnimation(bool animated, Action<float> showNextScreen)
    {
        _View.AnimateDeparture(0.5f);

        showNextScreen(0.5f);
    }
}
