using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class OptionsPopupView : MonoBehaviour
{

    [Serializable]
    public struct OptionsPopupData
    {
        public String Label;

        public List<string> Options;
    }

    [Header("Bound Objects")]
    [SerializeField]
    protected TextMeshProUGUI _Label;

    [SerializeField]
    protected GridLayoutGroup _VerticalOptionsList;

    [SerializeField]
    protected Button _AcceptButton;

    [Inject]
    protected OptionsPopupItemView.Factory _ItemViewFactory;

    [Inject]
    protected OptionsPopupData _Data;

    [Inject]
    protected Action<int> _OnSelectedOption;

    [Inject]
    protected Action _OnCancel;

    public int SelectedOptionId
    {
        get => _SelectedOptionID;
        set
        {
            _SelectedOptionID = value;

            _AcceptButton.interactable = _SelectedOptionID >= 0;
        }
    }

    private int _SelectedOptionID;

    [Inject]
    protected void Inject()
    {
        _Label.text = _Data.Label;

        _VerticalOptionsList
            .gameObject
            .RemoveAllChildren();

        SelectedOptionId = -1;

        var optionID = 0;
        foreach (var option in _Data.Options)
        {
            var optID = optionID;
            _ItemViewFactory
                .Create(option, () =>
                {
                    SelectedOptionId = optID;
                })
                .transform
                .SetParent(_VerticalOptionsList.transform);
            optionID++;
        }
    }

    public void OnAccept()
    {
        _OnSelectedOption(SelectedOptionId);
        DestroyImmediate(gameObject);
    }

    public void OnCancel()
    {
        _OnCancel();
        DestroyImmediate(gameObject);
    }

    public class Factory : Factory<OptionsPopupData, Action<int>, Action, OptionsPopupView> { }
}
