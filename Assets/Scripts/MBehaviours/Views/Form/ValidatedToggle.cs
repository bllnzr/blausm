using DG.Tweening;
using TinyMessenger;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Toggle)),
 RequireComponent(typeof(RectTransform))]
public class ValidatedToggle : MonoBehaviour
{
    public bool ShouldBeToggled;

    public Toggle Toggle
    {
        get
        {
            if (_Toggle == null)
                _Toggle = GetComponent<Toggle>();
            return _Toggle;
        }
    }

    public RectTransform RTransform
    {
        get
        {
            if (_RTransform == null)
                _RTransform = GetComponent<RectTransform>();

            return _RTransform;
        }
    }

    private Toggle _Toggle;

    private RectTransform _RTransform;
    protected void OnEnable()
    {
        TinyTokenManager
            .Instance
            .Register(this, (Msg.ValidateForm m) =>
            {
                if (Toggle.isOn == ShouldBeToggled) return;

                TinyMessengerHub
                    .Instance
                    .Publish(Msg.FormIsInvalid.Get());
                AnimateInvalid();
            });
    }

    protected void OnDisable()
    {
        TinyTokenManager
            .Instance
            .UnregisterAll(this);
    }

    protected void AnimateInvalid()
    {
        DOTween.Kill(RTransform, true);
        RTransform.DOShakePosition(1.0f, Vector3.right * 30.0f, 6, 0, true);
    }
}
