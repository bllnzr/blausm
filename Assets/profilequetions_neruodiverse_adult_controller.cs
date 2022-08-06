using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;
public class profilequetions_neruodiverse_adult_controller : ScreenController<profilequetions_neruodiverse_adult_view>
{
    [Inject]
    protected void Inject(profilequetions_neruodiverse_adult_view.Factory factory)
    {
        _Factory = factory;
    }
    protected override void ShowScreen(bool animated, float remainingAnimationTime)
    {
        base.ShowScreen(animated, remainingAnimationTime);

        transform.SetAsLastSibling();


    }
}
