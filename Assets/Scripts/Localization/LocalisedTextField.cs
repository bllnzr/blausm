
using System;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(TextMeshProUGUI))]
public class LocalisedTextField : MonoBehaviour
{

    public TextMeshProUGUI TextMesh
    {
        get
        {
            if (_TextMesh == null)
                _TextMesh = GetComponent<TextMeshProUGUI>();
            return _TextMesh;
        }
    }

    private TextMeshProUGUI _TextMesh;

    private string _TextKey;

    private string _LocalisedText;

    private bool _Inited = false;

    private void Start()
    {
        if (_Inited) return;

        _TextKey = TextMesh.text;

        ReloadLanguage();

        _Inited = true;
    }

    private void OnEnable()
    {
        TinyTokenManager
            .Instance
            .Register<Msg.LanguageChanged>(this, m => ReloadLanguage());
    }

    private void OnDisable()
    {
        TinyTokenManager
            .Instance
            .UnregisterAll(this);
    }

    private void ReloadLanguage()
    {
        _LocalisedText = LocalizationManager
            .Instance
            .Translate(_TextKey);

        TextMesh.text = _LocalisedText;
    }

    protected void Update()
    {
        if (!_Inited) return;

        if (String.Compare(TextMesh.text.Trim(), _LocalisedText.Trim(), StringComparison.OrdinalIgnoreCase) != 0)
        {
            //Debug.Log($"Key changed: {_LocalisedText} -> {TextMesh.text} - updating translation!", this);
            _TextKey = TextMesh.text;
            ReloadLanguage();
        }
    }
}
