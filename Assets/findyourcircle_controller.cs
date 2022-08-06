using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;
public class findyourcircle_controller : ScreenController<findyourcircle_view>
{
    [Inject]
    protected void Inject(findyourcircle_view.Factory factory)
    {
        _Factory = factory;
    }
    protected override void ShowScreen(bool animated, float remainingAnimationTime)
    {
        base.ShowScreen(animated, remainingAnimationTime);

        transform.SetAsLastSibling();


    }
}
