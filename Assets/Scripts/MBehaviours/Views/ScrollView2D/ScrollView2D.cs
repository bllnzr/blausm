using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class ScrollView2D : MonoBehaviour
{
    [Serializable]
    public class Element
    {
        public string Name;

        public Action<RawImage> Image;
    }

    [Serializable]
    public class RowData
    {
        public string SectionName;

        public List<Element> Elements;
    }

    [SerializeField]
    protected GameObject _EndOfListMarker;

    [SerializeField]
    protected RectTransform _VerticalScrollContainer;

    [Inject]
    protected Func<HorizontalScrollView> _HorizontalScrollViewFactory;

    public RectTransform Container => _VerticalScrollContainer;

    public List<RowData> Data => _Data;

    private List<HorizontalScrollView> _ScrollViews = new List<HorizontalScrollView>();

    private List<RowData> _Data;

    [Inject]
    protected void Inject() { }

    private void SetButtonAction(Action<GameObject, int, int> onClick)
    {
        var row = 0;
        foreach (var horizView in _ScrollViews)
        {
            horizView.SetButtonAction(row, onClick);

            row++;
        }
    }

    public void SetData(List<RowData> data, Action<GameObject, int, int> onClick, Action<int> onSectionClick)
    {
        _VerticalScrollContainer
            .gameObject
            .RemoveAllChildren();

        _Data = data;

        _ScrollViews.ForEach(x => { if (x != null) Destroy(x.gameObject); });
        _ScrollViews = new List<HorizontalScrollView>();

        for (var i = 0; i < data.Count; i++)
        {
            var rowData = data[i];
            var counter = i;
            var horizontalScrollView = _HorizontalScrollViewFactory();

            if (rowData.Elements.Count >= 4)
            {
                horizontalScrollView.Container.pivot = Vector2.one * 0.5f;
            }
            else
            {
                horizontalScrollView.Container.pivot = Vector2.up * 0.5f;
            }

            horizontalScrollView
                .transform
                .SetParent(_VerticalScrollContainer.transform, false);

            _ScrollViews.Add(horizontalScrollView);

            horizontalScrollView.SetData(rowData);
            horizontalScrollView.SetShowAllClicked(() => onSectionClick(counter));
        }

        Instantiate(_EndOfListMarker, _VerticalScrollContainer.transform, false);

        SetButtonAction(onClick);
    }

    public void SetPadding(int leftRight, int top, int bottom)
    {
        var vertGroup = _VerticalScrollContainer.GetComponent<VerticalLayoutGroup>();
        var padding = vertGroup.padding;

        padding = new RectOffset(leftRight, leftRight, top, bottom);

        vertGroup.padding = padding;
    }

    public void SetSpacing(int spacing)
    {
        var vertGroup = _VerticalScrollContainer.GetComponent<VerticalLayoutGroup>();

        vertGroup.spacing = spacing;
    }

    public void Filter(string search)
    {
        foreach (var sV in _ScrollViews)
            sV.Filter(search);
    }

    public class Factory : Factory<Func<HorizontalScrollView>, ScrollView2D> { }
}
