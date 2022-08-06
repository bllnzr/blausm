using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class SideMenuButton : MonoBehaviour
{
    [SerializeField]
    protected Image _Icon;

    [SerializeField]
    protected TextMeshProUGUI _Label;

    [Inject]
    protected void Inject(Sprite image, string label)
    {
        _Icon.sprite = image;
        _Label.text = label;
    }

    public class Factory : Factory<Sprite, string, SideMenuButton> { }
}
