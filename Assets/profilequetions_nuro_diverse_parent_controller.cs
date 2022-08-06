using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;
public class profilequetions_nuro_diverse_parent_controller : ScreenController<profilequetions_nuro_diverse_parent_view>
{
    [Inject]
    protected void Inject(profilequetions_nuro_diverse_parent_view.Factory factory)
    {
        _Factory = factory;
    }
    protected override void ShowScreen(bool animated, float remainingAnimationTime)
    {
        base.ShowScreen(animated, remainingAnimationTime);

        transform.SetAsLastSibling();


    }
}
