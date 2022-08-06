using System;
using TinyMessenger;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

[RequireComponent(typeof(Button))]
public class OptionsPopupItemView : MonoBehaviour
{

    [Header("Bound Game Objects")]
    [SerializeField]
    protected TextMeshProUGUI _Label;

    [SerializeField]
    protected Image _ToggleImage;

    [Header("Config")]
    [SerializeField]
    protected Sprite _ToggleOn;

    [SerializeField]
    protected Sprite _ToggleOff;

    [Inject]
    protected String _LabelField;

    [Inject]
    protected Action _OnClick;

    public Button Button
    {
        get
        {
            if (_Button == null)
                _Button = GetComponent<Button>();

            return _Button;
        }
    }

    public string Label
    {
        get => _Label.text;
        set => _Label.text = value;
    }

    public bool IsToggled
    {
        get => _IsToggled;
        set
        {
            _IsToggled = value;

            _ToggleImage.sprite = _IsToggled ?
                _ToggleOn :
                _ToggleOff;

            if (_IsToggled)
                Lambda.CallIfNotNull(_OnClick);
        }
    }

    private bool _IsToggled;

    private Button _Button;

    [Inject]
    protected void Inject()
    {
        IsToggled = false;

        Label = _LabelField;
    }

    protected void OnEnable()
    {
        TinyTokenManager
            .Instance
            .Register(this, (Msg.OptionsPopupUntoggleAll msg) =>
            {
                IsToggled = false;
            });
    }

    protected void OnDisable()
    {
        TinyTokenManager
            .Instance
            .UnregisterAll(this);
    }

    public void OnClick()
    {
        TinyMessengerHub
            .Instance
            .Publish(Msg.OptionsPopupUntoggleAll.Get());

        IsToggled = true;
    }

    public class Factory : Factory<string, Action, OptionsPopupItemView> { }
}
