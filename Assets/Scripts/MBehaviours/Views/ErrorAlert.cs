using System;
using TMPro;
using UnityEngine;
using Zenject;

public class ErrorAlert : MonoBehaviour
{

    [SerializeField]
    protected TextMeshProUGUI _Label;

    [Inject]
    protected String _LabelValue;

    [Inject]
    protected Action _OnClose;

    [Inject]
    protected void Inject()
    {
        _Label.text = _LabelValue;

        this.transform.SetParent(WindowController.Instance.SceneRoot.transform, false);
        this.transform.SetAsLastSibling();
    }

    public void Close()
    {
        Lambda.CallIfNotNull(_OnClose);
        DestroyImmediate(this.gameObject);
    }

    public class Factory : Factory<string, Action, ErrorAlert> { }
}
