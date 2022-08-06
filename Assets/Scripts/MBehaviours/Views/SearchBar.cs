
using System;
using TMPro;
using UnityEngine;
using Zenject;

public class SearchBar : MonoBehaviour
{

    [SerializeField]
    protected TMP_InputField _InputField;

    [Inject]
    protected Action<string> _OnSearchFieldChanged;

    [Inject]
    protected void Inject() { }

    // OnValueChanged
    public void OnSearchEntered()
    {
        _OnSearchFieldChanged(_InputField.text);
    }

    public void OnCancelClicked()
    {
        _InputField.text = "";
        _OnSearchFieldChanged("");
    }

    public class Factory : Factory<Action<string>, SearchBar> { }
}
