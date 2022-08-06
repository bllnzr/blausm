using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using Zenject;

public class HorizontalScrollView : MonoBehaviour
{

    [SerializeField]
    protected TextMeshProUGUI _SectionTitle;

    [SerializeField]
    protected RectTransform _ScrollContainer;

    [Inject]
    private Func<RawImageButton> _ButtonFactory;

    public RectTransform Container => _ScrollContainer;

    private Action _ShowAll;

    private List<RawImageButton> _SpawnedButtons = new List<RawImageButton>();

    private ScrollView2D.RowData _RowData;

    [Inject]
    protected void Inject() { }

    public void SetButtonAction(int row, Action<GameObject, int, int> onClick)
    {
        for (var i = 0; i < _SpawnedButtons.Count; i++)
        {
            var button = _SpawnedButtons[i];
            var column = i;

            button
                .Button
                .onClick
                .RemoveAllListeners();

            button
                .Button
                .onClick
                .AddListener(() => { onClick(button.gameObject, column, row); });
        }
    }

    public void SetShowAllClicked(Action onShowAllClicked)
    {
        _ShowAll = onShowAllClicked;
    }

    public void SetData(ScrollView2D.RowData data)
    {
        _RowData = data;

        _SectionTitle.text = data.SectionName.ToUpper();

        _SpawnedButtons.ForEach(x => { if (x != null) Destroy(x.gameObject); });
        _SpawnedButtons = new List<RawImageButton>();

        for (var i = 0; i < data.Elements.Count; i++)
        {
            var element = data.Elements[i];

            var button = _ButtonFactory();

            button
                .transform
                .SetParent(_ScrollContainer.transform, false);

            button
                .gameObject
                .SetActive(true);
            element
                .Image(button.RawImage);

            if (button.Label != null)
                button
                    .Label
                    .text = element.Name;

            _SpawnedButtons.Add(button);
        }
    }

    public void OnShowAllClicked()
    {
        Lambda.CallIfNotNull(_ShowAll);
    }

    public void Filter(string search)
    {
        if (_RowData == null) return;

        var activeCounter = 0;
        var counter = 0;
        foreach (var button in _SpawnedButtons)
        {
            button.gameObject.SetActive(
                string.IsNullOrEmpty(search) ||
                _RowData
                    .Elements[counter]
                    .Name
                    .IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0);

            activeCounter += button.gameObject.activeSelf ? 1 : 0;
            counter++;
        }

        gameObject.SetActive(activeCounter != 0);
    }

    public class Factory : Factory<Func<RawImageButton>, HorizontalScrollView> { }
}
