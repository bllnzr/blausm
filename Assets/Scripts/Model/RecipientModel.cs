using System;
using System.Text.RegularExpressions;
using UnityEngine;

[Serializable]
/**
 * The recipient of the JiveBird
 */
public class RecipientModel
{
    private static readonly Regex sWhitespace = new Regex(@"\s+");

    [SerializeField]
    protected string _Email;

    [SerializeField]
    private string _DisplayName;

    [SerializeField]
    private string _Phone;

    [SerializeField]
    private string _Countrycode;



    public string Email
    {
        get => _Email;
        set
        {
            if (value == null)
            {
                _Email = "";
            }
            else
            {
                _Email = value;
            }
        }
    }

    public string DisplayName
    {
        get
        {
            if (!string.IsNullOrEmpty(_DisplayName))
                return _DisplayName;
            if (!string.IsNullOrEmpty(Email))
                return Email;
            return _Phone;
        }
        set => _DisplayName = value;
    }

    public string Phone
    {
        get => _Phone;
        set
        {
            if (value == null)
            {
                _Phone = "";
            }
            else
            {
                _Phone = sWhitespace.Replace(value, "");
            }
        }
    }

    public string Countrycode
    {
        get => _Countrycode;
        set
        {
            if (value == null)
            {
                _Countrycode = "+44";
            }
            else
            {
                _Countrycode = sWhitespace.Replace(value, "");
            }
        }
    }

    public override bool Equals(object obj)
    {
        var other = obj as RecipientModel;
        if (other == null) return base.Equals(obj);

        return string.Compare(other.Phone, Phone, StringComparison.Ordinal) == 0 &&
               string.Compare(other.Email, Email, StringComparison.Ordinal) == 0 &&
               other.DisplayName == DisplayName;
    }
}

