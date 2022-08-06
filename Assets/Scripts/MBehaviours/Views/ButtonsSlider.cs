using DG.Tweening;
using UnityEngine;
using Zenject;

public class ButtonsSlider : MonoBehaviour
{

    [SerializeField]
    protected SlideButtonPair _SlideButtonPair;

    [SerializeField]
    protected RectTransform _FormContainer;

    [SerializeField]
    protected RectTransform _LeftPanel;

    [SerializeField]
    protected RectTransform _RightPanel;


    private Sequence _ContainerAnim;

    [Inject]
    protected void Inject()
    {
        _ContainerAnim = DOTween.Sequence();
    }

    protected void OnEnable()
    {
        TinyTokenManager
            .Instance
            .Register(this, (Msg.SlideButtonSlider msg) =>
            {
                switch (msg.SlideDir)
                {
                    case Msg.SlideButtonSlider.SlideDirection.LEFT:
                        SetLeftSide();
                        break;
                    case Msg.SlideButtonSlider.SlideDirection.RIGHT:
                        SetRightSide();
                        break;
                }
            });

        _LeftPanel.gameObject.SetActive(true);
        _RightPanel.gameObject.SetActive(true);
    }

    protected void OnDisable()
    {
        TinyTokenManager
            .Instance
            .UnregisterAll(this);
    }

    public void SetLeftSide()
    {
        if (_ContainerAnim.IsPlaying())
            _ContainerAnim.Complete();

        _ContainerAnim.Append(
            _FormContainer
                .DOAnchorPosX(0, 0.3f)
                .SetEase(Ease.OutCirc)
                .OnStart(() =>
                {
                    _LeftPanel.gameObject.SetActive(true);
                    _RightPanel.gameObject.SetActive(true);
                })
                .OnComplete(() =>
                {
                    _LeftPanel.gameObject.SetActive(true);
                    _RightPanel.gameObject.SetActive(false);
                }));

        _SlideButtonPair.SlideToLeft();
    }

    public void SetRightSide()
    {
        if (_ContainerAnim.IsPlaying())
            _ContainerAnim.Complete();

        _ContainerAnim.Append(
            _FormContainer
                .DOAnchorPosX(-600, 0.3f)
                .SetEase(Ease.OutCirc)
                .OnStart(() =>
                {
                    _LeftPanel.gameObject.SetActive(true);
                    _RightPanel.gameObject.SetActive(true);
                })
                .OnComplete(() =>
                {
                    _LeftPanel.gameObject.SetActive(false);
                    _RightPanel.gameObject.SetActive(true);
                }));

        _SlideButtonPair.SlideToRight();

    }
}
