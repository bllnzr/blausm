using TMPro;
using UnityEngine;

[RequireComponent(typeof(TextMeshProUGUI))]
public class BuildVersion : MonoBehaviour
{
    [SerializeField]
    protected TextMeshProUGUI _Label;

    protected void Awake()
    {
        _Label = GetComponent<TextMeshProUGUI>();
        _Label.text = $"v. {Application.version}";
    }
}
