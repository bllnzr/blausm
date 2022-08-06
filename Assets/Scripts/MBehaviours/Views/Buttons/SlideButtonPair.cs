using DG.Tweening;
using TMPro;
using UnityEngine;

public class SlideButtonPair : MonoBehaviour
{
    [SerializeField]
    private RectTransform _Slider;

    [SerializeField]
    private Color _ActiveColor;

    [SerializeField]
    private Color _InactiveColor;

    [SerializeField]
    private TextMeshProUGUI _LeftLabel;

    [SerializeField]
    private TextMeshProUGUI _RightLabel;

    private Sequence _SliderAnim;

    public void SlideToLeft()
    {

        if (_SliderAnim != null && _SliderAnim.IsPlaying())
            _SliderAnim.Complete();

        _SliderAnim = DOTween.Sequence();
        _SliderAnim
            .Insert(
                0.0f,
                _Slider
                    .DOAnchorPosX(-(_Slider.sizeDelta.x / 2 + 5), 0.3f)
                    .SetEase(Ease.OutCirc)
            )
            .InsertCallback(0.0f, () =>
            {
                _LeftLabel.color = _ActiveColor;
                _RightLabel.color = _InactiveColor;
            });
    }

    public void SlideToRight()
    {
        if (_SliderAnim != null && _SliderAnim.IsPlaying())
            _SliderAnim.Complete();

        _SliderAnim = DOTween.Sequence();
        _SliderAnim
            .Insert(
                0.0f,
                _Slider
                    .DOAnchorPosX(_Slider.sizeDelta.x / 2 + 5, 0.3f)
                    .SetEase(Ease.OutCirc)
            )
            .InsertCallback(0.0f, () =>
            {
                _LeftLabel.color = _InactiveColor;
                _RightLabel.color = _ActiveColor;
            });
    }
}
