using TMPro;
using UnityEngine;
using Zenject;

public class SectionHeader : MonoBehaviour
{

    [SerializeField]
    protected TextMeshProUGUI _Label;

    [Inject]
    protected string _SectionName;

    [Inject]
    protected void Inject()
    {
        _Label.text = _SectionName;
    }

    public class Factory : Factory<string, SectionHeader> { }
}
