using DG.Tweening;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class AcceptDeclinePicker : MonoBehaviour
{

    [Inject]
    private Action<bool> _OnPicked;

    [Inject]
    private String[] _Labels;

    [Header("Objects")]
    [SerializeField]
    private CanvasGroup _Canvas;

    [Header("Left Button")]
    [SerializeField]
    private Button _LeftButton;

    [SerializeField]
    private TextMeshProUGUI _LeftLabel;

    [Header("Right Button")]
    [SerializeField]
    private Button _RightButton;

    [SerializeField]
    private TextMeshProUGUI _RightLabel;

    protected void OnEnable()
    {
        _LeftLabel.text = _Labels[0];
        _RightLabel.text = _Labels[1];

        var lB = _LeftButton.GetComponent<RectTransform>();
        var rB = _RightButton.GetComponent<RectTransform>();

        lB.anchoredPosition = new Vector2(-lB.rect.width, lB.anchoredPosition.y);
        rB.anchoredPosition = new Vector2(rB.rect.width, rB.anchoredPosition.y);

        _LeftButton.interactable = false;
        _RightButton.interactable = false;

        _Canvas.alpha = 1.0f;

        DOTween
            .Sequence()
            .Insert(0.0f, lB.DOAnchorPosX(10.0f, 0.5f).SetEase(Ease.OutSine))
            .Insert(0.0f, rB.DOAnchorPosX(-10.0f, 0.5f).SetEase(Ease.OutSine))
            .AppendCallback(() =>
            {
                _LeftButton.interactable = true;
                _RightButton.interactable = true;
            });
    }

    public void Pick(bool accepted)
    {
        _LeftButton.interactable = false;
        _RightButton.interactable = false;

        _Canvas
            .DOFade(0.0f, 0.5f)
            .OnComplete(() =>
            {
                _LeftButton.interactable = true;
                _RightButton.interactable = true;

                if (_OnPicked != null)
                {
                    _OnPicked(accepted);
                }

                if (this != null && gameObject != null)
                {
                    DestroyImmediate(gameObject);
                }
            });
    }

    public class Factory : Factory<String[], Action<bool>, AcceptDeclinePicker> { }
}