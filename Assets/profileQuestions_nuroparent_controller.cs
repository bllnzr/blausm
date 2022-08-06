using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;
public class profileQuestions_nuroparent_controller : ScreenController<profilequetions_nuroparent_view>
{
    [Inject]
    protected void Inject(profilequetions_nuroparent_view.Factory factory)
    {
        _Factory = factory;
    }
    protected override void ShowScreen(bool animated, float remainingAnimationTime)
    {
        base.ShowScreen(animated, remainingAnimationTime);

        transform.SetAsLastSibling();

       
    }
}
