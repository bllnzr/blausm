using System;
using System.Collections.Generic;
#if UNITY_ANDROID
#endif
using TinyMessenger;
using UnityEngine;
using Zenject;

public class ReportErrorScreenView : BaseAnimatedScreenView
{

    [Header("Bound game objects"),
     SerializeField]
    protected NavBar _NavBar;

    [SerializeField]
    protected GameObject _Spinner;

    [Header("Form fields"),
     SerializeField]
    protected ValidatedInputField _Name;

    [SerializeField]
    protected ValidatedInputField _EmailAddress;

    [SerializeField]
    protected ValidatedInputField _Message;

  


    [Inject]
    private IDataProvider _Provider;

    private Action _CancellPendingRequest;

    protected bool _IsFormValid;

    [Inject]
    protected void Inject()
    {
        _NavBar.OnBackButton = () =>
        {
            WindowController
                .Instance
                .HideScreenOverlay(typeof(ReportErrorScreenController), true);
        };

        #region Setup validators
        _Name.Validators = new List<Func<ValidatedInputField, bool>>() {
            ValidatedInputField.GetNonEmptyValidator(3)
        };
        _EmailAddress.Validators = new List<Func<ValidatedInputField, bool>>() {
            ValidatedInputField.GetEmailValidator()
        };
        _Message.Validators = new List<Func<ValidatedInputField, bool>>() {
            ValidatedInputField.GetNonEmptyValidator(10)
        };
        #endregion
    }

    protected void OnEnable()
    {
        _Spinner
            .gameObject
            .SetActive(false);

        TinyTokenManager
            .Instance
            .Register(this, (Msg.FormIsInvalid m) => { _IsFormValid = false; });

        ClearForm();
    }

    protected void OnDisable()
    {
        TinyTokenManager
            .Instance
            .UnregisterAll(this);

        Lambda.CallIfNotNull(_CancellPendingRequest);
    }

    public void SendErrorReport()
    {
        if (!ValidateForm()) return;
    }

    protected bool ValidateForm()
    {
        _IsFormValid = true;

        TinyMessengerHub
            .Instance
            .Publish(Msg.ValidateForm.Get());

        return _IsFormValid;
    }

    protected void ClearForm()
    {
        _Name.Clear();
        _EmailAddress.Clear();
        _Message.Clear();
    }

    public class Factory : Factory<ReportErrorScreenView> { }
}
