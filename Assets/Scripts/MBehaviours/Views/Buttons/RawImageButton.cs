using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class RawImageButton : MonoBehaviour
{

    [SerializeField]
    protected RawImage _RawImage;

    [SerializeField]
    protected AspectRatioFitter _Fitter;

    [SerializeField]
    protected TextMeshProUGUI _Label;

    public Button Button
    {
        get
        {
            if (_Button == null)
            {
                _Button = GetComponent<Button>();
            }

            return _Button;
        }
    }

    public TextMeshProUGUI Label => _Label;

    public RawImage RawImage => _RawImage;

    private Button _Button;

    protected void Update()
    {
        if (_RawImage == null) return;

        var texture = _RawImage.texture;
        if (texture == null) return;

        _Fitter.aspectRatio =
            (float)texture.width /
            (float)texture.height;
    }
}
