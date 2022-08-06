using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class VerticallOptionPicker : MonoBehaviour
{

    [SerializeField]
    protected GameObject _ListContainer;

    [SerializeField]
    protected TextMeshProUGUI _LabelText;

    [Inject]
    protected List<VerticallOption.VerticalOptionData> _Data;

    [Inject]
    protected VerticallOption.Factory _VerticalOptionFactory;

    [Inject]
    protected Action<int> _OnClick;

    [Inject]
    protected void Inject(string title, float listSpacing)
    {
        _LabelText.text = title;
        _ListContainer.GetComponent<VerticalLayoutGroup>().spacing = listSpacing;

        var counter = 0;
        foreach (var option in _Data)
        {
            var opt = _VerticalOptionFactory.Create(option);

            opt.transform
               .SetParent(_ListContainer.transform, false);

            var ctr = counter++;
            opt.OnButtonClicked = () =>
            {
                _OnClick(ctr);
            };
        }
    }

    public void LabelConfig(float fontSize, float labelHeight = float.MinValue)
    {
        _LabelText.fontSize = fontSize;

        if (labelHeight != float.MinValue)
            _LabelText.rectTransform.anchoredPosition3D = new Vector3(0, labelHeight, 0);
    }

    public class Factory : Factory<string, float, Action<int>, List<VerticallOption.VerticalOptionData>, VerticallOptionPicker> { }
}