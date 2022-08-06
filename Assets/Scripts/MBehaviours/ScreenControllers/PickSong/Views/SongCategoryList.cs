using System;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class SongCategoryList : MonoBehaviour
{

    [SerializeField]
    protected GameObject _EndOfListMarker;

    [Inject]
    private SongCategoryButton.Factory _SongButtonFactory;

    [Inject]
    protected List<SongCategoryModel> _Categories;

    [Inject]
    protected Action<int, SongCategoryModel> _OnCategorySelected;

    [SerializeField]
    protected RectTransform _ButtonsContainer;

    private List<SongCategoryButton> _Buttons = new List<SongCategoryButton>();

    [Inject]
    private void Inject()
    {
        var counter = 0;

        _ButtonsContainer
            .gameObject
            .RemoveAllChildren();

        _Buttons.Clear();

        foreach (var songCat in _Categories)
        {
            var categoryId = counter;
            var button = _SongButtonFactory.Create(
                () => _OnCategorySelected(categoryId, _Categories[categoryId]),
                songCat);

            button
                .transform
                .SetParent(_ButtonsContainer.transform, false);

            _Buttons.Add(button);

            counter++;
        }

        if (counter % 2 == 1)
        {
            var obj = new GameObject();
            obj.AddComponent<RectTransform>();
            obj.transform.SetParent(_ButtonsContainer.transform, false);
        }

        Instantiate(_EndOfListMarker, _ButtonsContainer.transform, false);
    }

    public void Filter(string search)
    {
        foreach (var button in _Buttons)
        {
            button
                .gameObject
                .SetActive(
                    string.IsNullOrEmpty(search) ||
                    button.Name.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0);
        }
    }

    public class Factory : Factory<Action<int, SongCategoryModel>, List<SongCategoryModel>, SongCategoryList> { }
}
