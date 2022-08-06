using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class InputFieldFocuser : Button
{
    [SerializeField]
    protected TMP_InputField _InputField;

    private int _IgnoreFocusClicks = 0;

    protected void Update()
    {
        if (_InputField.isFocused)
        {
            _IgnoreFocusClicks = 2;
        }
        else if (_IgnoreFocusClicks > 0)
        {
            _IgnoreFocusClicks--;
        }
    }

    public override void OnPointerDown(PointerEventData eventData)
    {
        base.OnPointerDown(eventData);
        if (_IgnoreFocusClicks > 0) return;
        if (_InputField.isFocused) return;

        _InputField.ActivateInputField();
        _InputField.Select();
    }
}