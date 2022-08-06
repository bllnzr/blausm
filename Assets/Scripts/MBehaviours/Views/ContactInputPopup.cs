using System;
using System.Collections.Generic;
using TinyMessenger;
using UnityEngine;
using Zenject;

public class ContactInputPopup : MonoBehaviour
{

    [SerializeField]
    protected ValidatedInputField _EmailAddress;

    [SerializeField]
    protected ValidatedInputField _PhoneNumber;

    [Inject]
    protected Action<RecipientModel> _OnContactEntered;

    private bool _IsFormValid;

    [Inject]
    protected void Inject()
    {
        _EmailAddress.Validators = new List<Func<ValidatedInputField, bool>> {
            ValidatedInputField.GetEmailValidator(true)
        };
        _PhoneNumber.Validators = new List<Func<ValidatedInputField, bool>> {
            ValidatedInputField.GetNonEmptyValidator(6),
            ValidatedInputField.GetPhoneNumberValidator()
        };
    }

    protected void OnEnable()
    {
        TinyTokenManager
            .Instance
            .Register(this, (Msg.FormIsInvalid m) => _IsFormValid = false);
    }

    protected void OnDisable()
    {
        TinyTokenManager
            .Instance
            .UnregisterAll(this);
    }

    public void Confirm()
    {
        if (!Validate()) return;

        _OnContactEntered(new RecipientModel()
        {
            Email = _EmailAddress.Value,
            Phone = _PhoneNumber.Value
        });

        Destroy(this.gameObject);
    }

    public void Cancel()
    {
        Destroy(gameObject);
    }

    private bool Validate()
    {
        _IsFormValid = true;

        TinyMessengerHub
            .Instance
            .Publish(Msg.ValidateForm.Get());

        return _IsFormValid;
    }

    public class Factory : Factory<Action<RecipientModel>, ContactInputPopup> { }
}