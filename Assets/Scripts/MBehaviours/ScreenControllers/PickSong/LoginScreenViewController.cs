using System;
using System.Collections;
using System.Collections.Generic;
using TinyMessenger;
using UnityEngine;
using Zenject;

public class LoginScreenViewController : ScreenController<LoginScreenView>
{

    private bool _IsInitialised = false;





    [Inject]
    protected void Inject(LoginScreenView.Factory factory)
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
