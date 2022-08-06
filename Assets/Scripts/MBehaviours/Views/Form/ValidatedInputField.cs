using Mopsicus.Plugins;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using TinyMessenger;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(InputField))]
public class ValidatedInputField : MonoBehaviour
{

    [SerializeField]
    protected InputField _InputField;

    [SerializeField]
    protected GameObject _ErrorFieldContainer;

    [SerializeField]
    protected Text _ErrorField;

    public InputField InputField
    {
        get
        {
            if (_InputField == null)
                _InputField = GetComponent<InputField>();
            return _InputField;
        }
    }

    public List<Func<ValidatedInputField, bool>> Validators;

    public string Value => _InputField.text.Trim();

    protected void Start()
    {
        ClearErrorMessages();

    }



    private void Update()
    {

        InputField.ForceLabelUpdate();
    }

    protected void OnEnable()
    {
        TinyTokenManager
            .Instance
            .Register(
                this,
                (Msg.ValidateForm m) =>
                {
                    if (!Validate())
                        TinyMessengerHub
                            .Instance
                            .Publish(Msg.FormIsInvalid.Get());
                });
    }

    protected void OnDisable()
    {
        TinyTokenManager
            .Instance
            .UnregisterAll(this);
    }

    public void runvalidation()
    {
        Validate();
    }
    public bool Validate()
    {
        ClearErrorMessages();

        var result = true;

        if (Validators == null) return true;
        Validators.ForEach(x => result = result && x(this));

        return result;
    }

    public void errorrmessage()
    {
        ClearErrorMessages();

        var result = true;

        if (Validators == null) result = true;
        Validators.ForEach(x => result = result && x(this));

    }
    public void Clear()
    {
        _InputField.text = "";

#if UNITY_ANDROID
        var mobileInput = _InputField.GetComponent<MobileInputField>();
        if (mobileInput != null)
            mobileInput.Text = "";
#endif
    }

    public void DisplayErrorMessage(string error)
    {
        if (_ErrorFieldContainer == null)
        {
            _ErrorField
                .gameObject
                .SetActive(true);
        }
        else
        {
            _ErrorFieldContainer
                .gameObject
                .SetActive(true);
        }

        _ErrorField.text = error;
    }

    public void ClearErrorMessages()
    {
        if (_ErrorFieldContainer == null)
        {
            _ErrorField
                .gameObject
                .SetActive(false);
        }
        else
        {
            _ErrorFieldContainer
                .gameObject
                .SetActive(false);
        }

        _ErrorField.text = "";
    }

    public static Func<ValidatedInputField, bool> GetNonEmptyValidator(int minTexLen = -1, int maxTenLen = -1)
    {
        return (ValidatedInputField field) =>
        {
            if (minTexLen != -1 && field.Value.Length < minTexLen)
            {
                field.DisplayErrorMessage("Too short.");
                return false;
            }

            if (maxTenLen != -1 && field.InputField.text.Length > maxTenLen)
            {
                field.DisplayErrorMessage("Too long.");
                return false;
            }

            return true;
        };
    }

    public static Func<ValidatedInputField, bool> Getcountrycode()
    {
        return (ValidatedInputField field) =>
        {
            if (field.Value.Length > 0)
            {

                return true;
            }
            else
            {
                field.DisplayErrorMessage("Invalid");
                return false;
            }




        };
    }

    public static Func<ValidatedInputField, bool> GetEmailValidator(bool allowForEmpty = false)
    {
        return (ValidatedInputField field) =>
        {
            if (allowForEmpty &&
                (string.IsNullOrEmpty(field.Value) || string.IsNullOrWhiteSpace(field.Value)))
                return true;

            try
            {
                var addr = new System.Net.Mail.MailAddress(field.Value);
                if (addr.Address == field.Value && field.Value.Contains("."))
                {
                    return true;
                }

                field.DisplayErrorMessage("Invalid email.");

                return false;
            }
            catch
            {
                field.DisplayErrorMessage("Invalid email.");
                return false;
            }
        };
    }

    public static Func<ValidatedInputField, bool> GetPasswordValidator()
    {
        return GetNonEmptyValidator(8, 30);
    }

    public static Func<ValidatedInputField, bool> GetEqualityValidator(ValidatedInputField otherField)
    {
        return (ValidatedInputField field) =>
        {
            if (string.Compare(
                    field.Value,
                    otherField.Value, StringComparison.Ordinal) == 0)
            {
                return true;
            }

            field.DisplayErrorMessage("Passwords do not match");

            return false;
        };
    }

    static char[] badChars = { '[', ']', '{', '}', '!', '@', '#', '$', '%', '+', '&', '*', '(', ')' };
    public static Func<ValidatedInputField, bool> GetNoSpecialChar()
    {

        return (ValidatedInputField field) =>
        {

            ;
            if (field.Value.IndexOfAny(badChars) < 0)
            {
                return true;
            }

            field.DisplayErrorMessage("Special charecters are not allowed");

            return false;
        };
    }

    public void fixphonenumber()
    {
        if (GetComponent<TMP_InputField>().text.StartsWith("00") && GetComponent<TMP_InputField>().text.Length > 9)
        {

            //field.DisplayErrorMessage("Please add country code after '+'");
            //return false;
            GetComponent<TMP_InputField>().text = Value.Remove(0, 2);

        }

        if (GetComponent<TMP_InputField>().text.StartsWith("0") && GetComponent<TMP_InputField>().text.Length > 9)
        {
            //field.DisplayErrorMessage("Please add country code after '+'");
            //return false;
            GetComponent<TMP_InputField>().text = Value.Remove(0, 1);

        }

        if ((!GetComponent<TMP_InputField>().text.StartsWith("+") || GetComponent<TMP_InputField>().text.ToString().Count(f => f == '+') != 1))
        {
            //field.DisplayErrorMessage("Please add country code after '+'");
            //return false;
            if (GetComponent<TMP_InputField>().text.Length > 9) { }

        }
        GetComponent<TMP_InputField>().ForceLabelUpdate();
#if UNITY_ANDROID
        var mobileInputField = InputField.GetComponent<MobileInputField>().Text = Value;

#endif

    }


    public static Func<ValidatedInputField, bool> GetPhoneNumberValidator()
    {
        return (ValidatedInputField field) =>
        {
            var phoneVal = field
                .Value
                .ToCharArray()
                .Where(c => !Char.IsWhiteSpace(c))
                .Select(c => c.ToString())
                .Aggregate((a, b) => a + b);





            //TODO: improve
            // allowed formats  'E164', 'INTERNATIONAL', 'NATIONAL' or 'RFC3966'
            if (Regex.Matches(phoneVal, @"[a-zA-Z]").Count == 0)
                return true;

            field.DisplayErrorMessage("Invalid phone number");

            return false;
        };
    }
}
