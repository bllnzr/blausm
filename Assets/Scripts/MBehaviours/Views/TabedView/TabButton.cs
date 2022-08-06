using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class TabButton : MonoBehaviour
{
    [SerializeField]
    protected TextMeshProUGUI _Name;

    [SerializeField]
    protected GameObject _FocusMarker;

    [SerializeField]
    protected Button _Button;

    [Inject]
    private TabView.TabDef _TabDef;

    public bool IsFocused
    {
        get { return _IsFocused; }
        set
        {
            _IsFocused = value;

            _FocusMarker
                .gameObject
                .SetActive(value);
        }
    }

    public Button Button
    {
        get { return _Button; }
    }

    private bool _IsFocused = false;

    [Inject]
    protected void Inject()
    {
        _Name.text = _TabDef.TabName;

        IsFocused = false;
    }

    public class Factory : Factory<TabView.TabDef, TabButton> { }
}
