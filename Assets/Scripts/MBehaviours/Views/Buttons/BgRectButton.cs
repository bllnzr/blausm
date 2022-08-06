using UnityEngine;
using UnityEngine.UI;

public class BgRectButton : MonoBehaviour
{

    [Header("Config")]
    [SerializeField]
    protected Color _ColorBg;

    [SerializeField]
    protected Sprite _GradientBg;

    [Header("Bound Game Objects")]
    [SerializeField]
    protected Image _BG;


    public void SetGradientBg()
    {
        _BG.sprite = _GradientBg;
        _BG.color = Color.white;
    }

    public void SetColorBg()
    {
        _BG.color = _ColorBg;
        _BG.sprite = null;
    }
}
