using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class SideMenuView : BaseAnimatedScreenView {

    [Header("Menu Data")] 
    [SerializeField] 
    protected List<String> _TopListLabels;
    
    [SerializeField] 
    protected List<Sprite> _TopListIcons;

    [SerializeField] 
    protected List<String> _BottomListLabels;
    
    [SerializeField] 
    protected List<Sprite> _BottomListIcons;

    [Header("Bound Objects")]
    [SerializeField]
    private RectTransform _MenuContainer = null;

    [SerializeField]
    private RectTransform _BottomMenu = null;

    [SerializeField] 
    protected CanvasGroup _BGShade;
    
    [Inject] 
    protected SideMenuButton.Factory _SideMenuButtonFactory;

    [Inject]
    SideMenuScreenController _Controller;

    [Inject] 
    private IDataProvider _Provider;

    [Inject]
    protected void Inject() {

   

        _Controller
            .transform
            .SetAsLastSibling();
    }

    public override void AnimateEntrance(float duration = 0.5f, NAVIGATION_DIRECTION direction = NAVIGATION_DIRECTION.NONE) {
        base.AnimateEntrance(duration, direction);

        _BGShade.alpha = 0.0f;
        _BGShade.DOFade(1.0f, duration);
    }

    public override void AnimateDeparture(float duration = 0.5f, NAVIGATION_DIRECTION direction = NAVIGATION_DIRECTION.NONE) {
        base.AnimateDeparture(duration, direction);

        DOTween.Kill(_BGShade);
        _BGShade.DOFade(0.0f, duration * 0.7f);
    }

    protected void OnEnable() {
        NavBar
            .NavBarStack
            .Add(this.gameObject);
    }

    protected void OnDisable() {
        NavBar
            .NavBarStack
            .Remove(this.gameObject);
    }

    public void CloseMenu() {
        WindowController
            .Instance
            .HideScreenOverlay(typeof(SideMenuScreenController), true);        
    }

    protected void Update() {
        if (NavBar.NavBarStack.Count > 0 &&
                NavBar.NavBarStack[NavBar.NavBarStack.Count - 1] == this.gameObject &&
                Input.GetKeyDown(KeyCode.Escape))
            CloseMenu();
    }

    protected void OnButtonClicked(int clicked) {
     
    }

    public void OpenDebugMenu() {
        SRDebug.Instance.ShowDebugPanel();
    }
    
    public class Factory : Factory<SideMenuView> { }
}
