using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class VerticallOption : MonoBehaviour
{
    public enum IconAlignment
    {
        NONE_NONFILLED,
        NONE_FILLED,
        LEFT,
        RIGHT, SKIP
    }

    [Serializable]
    public class VerticalOptionData
    {
        public string Title;

        public Sprite Icon;

        public IconAlignment Alignment;
    }

    [Header("Config")]
    [SerializeField]
    protected Color _IconsButtonBGColor;

    [SerializeField]
    protected Color _IconsButtonBGColorHighlight;

    [SerializeField]
    protected Color _NOIconsButtonBGColor;

    [SerializeField]
    protected Color _TitleColor;

    [SerializeField]
    protected GameObject _ButtonFill;

    [Header("Bound Objects")]
    [SerializeField]
    protected Button _Button;

    [SerializeField]
    protected Image _LeftIcon;

    [SerializeField]
    protected Image _RightIcon;

    [SerializeField]
    protected TextMeshProUGUI _Title;

    [SerializeField]
    protected Image Bg;

    [SerializeField]
    Sprite border;

    [SerializeField]
    protected RectTransform bgtranfrom;

    [Inject]
    protected VerticalOptionData _Data;

    public Action OnButtonClicked;

    [Inject]
    protected void Inject()
    {

    }

    protected void Start()
    {
        _Title.text = _Data.Title;
        _Title.color = _TitleColor;

        _LeftIcon.gameObject.SetActive(false);
        _RightIcon.gameObject.SetActive(false);

        switch (_Data.Alignment)
        {
            case IconAlignment.LEFT:
                _Button.colors = new ColorBlock()
                {
                    normalColor = _IconsButtonBGColor,
                    highlightedColor = _IconsButtonBGColor,
                    selectedColor = _IconsButtonBGColor,
                    pressedColor = _IconsButtonBGColorHighlight,
                    colorMultiplier = 1.0f
                };
                _LeftIcon.gameObject.SetActive(true);
                _LeftIcon.sprite = _Data.Icon;

                _ButtonFill.gameObject.SetActive(false);
                _Title.alignment = TextAlignmentOptions.Right;

                break;

            case IconAlignment.RIGHT:
                _Button.colors = new ColorBlock()
                {
                    normalColor = _IconsButtonBGColor,
                    highlightedColor = _IconsButtonBGColor,
                    selectedColor = _IconsButtonBGColor,
                    pressedColor = _IconsButtonBGColorHighlight,
                    colorMultiplier = 1.0f
                };
                _RightIcon.gameObject.SetActive(true);
                _RightIcon.sprite = _Data.Icon;

                _ButtonFill.gameObject.SetActive(false);
                _Title.alignment = TextAlignmentOptions.Left;

                break;

            case IconAlignment.NONE_FILLED:
                _Button.colors = new ColorBlock()
                {
                    normalColor = _NOIconsButtonBGColor,
                    highlightedColor = _NOIconsButtonBGColor,
                    selectedColor = _NOIconsButtonBGColor,
                    pressedColor = Color.white,
                    colorMultiplier = 1.0f
                };

                _Title.color = _NOIconsButtonBGColor;
                _ButtonFill.gameObject.SetActive(true);
                _Title.alignment = TextAlignmentOptions.Center;

                break;

            case IconAlignment.NONE_NONFILLED:
                _Button.colors = new ColorBlock()
                {
                    normalColor = _IconsButtonBGColor,
                    highlightedColor = _IconsButtonBGColor,
                    selectedColor = _IconsButtonBGColor,
                    pressedColor = _IconsButtonBGColorHighlight,
                    colorMultiplier = 1.0f
                };

                _ButtonFill.gameObject.SetActive(false);
                _Title.alignment = TextAlignmentOptions.Center;

                break;

            case IconAlignment.SKIP:
                _Button.colors = new ColorBlock()
                {
                    normalColor = _NOIconsButtonBGColor,
                    highlightedColor = _NOIconsButtonBGColor,
                    selectedColor = _NOIconsButtonBGColor,
                    pressedColor = Color.white,
                    colorMultiplier = 1.0f
                };

                _ButtonFill.gameObject.SetActive(false);

                _Title.alignment = TextAlignmentOptions.Center;

                Bg.sprite = border;
                bgtranfrom.sizeDelta = new Vector2(100, 100);
                bgtranfrom.localScale = new Vector3(.5f, .5f, 1);
                SetLeft(bgtranfrom, 0);
                SetRight(bgtranfrom, 0);
                _Title.color = _NOIconsButtonBGColor;
                _Title.fontSize = 27;

                break;
        }
    }

    public static void SetLeft(RectTransform rt, float left)
    {
        rt.offsetMin = new Vector2(left, rt.offsetMin.y);
    }

    public static void SetRight(RectTransform rt, float right)
    {
        rt.offsetMax = new Vector2(-right, rt.offsetMax.y);
    }

    public static void SetTop(RectTransform rt, float top)
    {
        rt.offsetMax = new Vector2(rt.offsetMax.x, -top);
    }

    public static void SetBottom(RectTransform rt, float bottom)
    {
        rt.offsetMin = new Vector2(rt.offsetMin.x, bottom);
    }

    public void OnClick()
    {
        Lambda.CallIfNotNull(OnButtonClicked);
    }

    public class Factory : Factory<VerticalOptionData, VerticallOption> { }
}
