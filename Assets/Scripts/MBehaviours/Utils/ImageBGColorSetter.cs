using UnityEngine;
using UnityEngine.UI;

public class ImageBGColorSetter : MonoBehaviour
{
    [SerializeField]
    protected Image _BGImage;

    public void SetColor(Color color)
    {
        _BGImage.color = color;
    }
}
