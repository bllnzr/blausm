using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;
public class add_resource_controller :  ScreenController<add_resource_view>
{
    [Inject]
    protected void Inject(add_resource_view.Factory factory)
    {
        _Factory = factory;
    }
    protected override void ShowScreen(bool animated, float remainingAnimationTime)
{
    base.ShowScreen(animated, remainingAnimationTime);

    transform.SetAsLastSibling();


}
}
