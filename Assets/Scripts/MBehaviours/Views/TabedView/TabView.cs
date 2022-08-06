using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class TabView : MonoBehaviour
{

    [Serializable]
    public class TabDef
    {
        public string TabName;

        public Action OnSelected;

        public GameObject TabView;
    }

    [SerializeField]
    protected GridLayoutGroup _TabContainer;

    [Inject]
    protected int _FirstSelected;

    [Inject]
    protected TabButton.Factory _TabButtonFactory;

    [Inject]
    protected List<TabDef> _Tabs;

    private int _LastFocusedTab;

    private List<TabButton> TabViews = new List<TabButton>();

    [Inject]
    protected void Inject()
    {
        _LastFocusedTab = -1;

        for (var i = 0; i < _Tabs.Count; i++)
        {
            var id = i;
            var tabDef = _Tabs[i];
            var tab = _TabButtonFactory.Create(tabDef);

            tab.transform
               .SetParent(_TabContainer.transform, false);
            TabViews
               .Add(tab);
            tabDef
                .TabView
                .gameObject
                .SetActive(false);

            tab.Button
               .onClick
               .AddListener(() =>
               {
                   if (id == _LastFocusedTab) return;

                   for (var j = 0; j < TabViews.Count; j++)
                   {
                       var currTab = TabViews[j];
                       if (j == id)
                       {
                           currTab.IsFocused = true;

                           _Tabs[j]
                               .TabView
                               .gameObject
                               .SetActive(true);

                           Lambda.CallIfNotNull(_Tabs[j].OnSelected);
                       }

                       if (j == _LastFocusedTab)
                       {
                           currTab.IsFocused = false;

                           _Tabs[j]
                               .TabView
                               .gameObject
                               .SetActive(false);
                       }
                   }

                   _LastFocusedTab = id;
               });
        }

        TabViews[_FirstSelected]
            .Button
            .onClick
            .Invoke();

        _LastFocusedTab = _FirstSelected;
    }

    public class Factory : Factory<int, List<TabDef>, TabView> { }
}
