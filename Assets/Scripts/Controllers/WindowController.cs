using System;
using System.Collections.Generic;
using TinyMessenger;
using UnityEngine;
using Zenject;

[Serializable]
public class WindowController : Singleton<WindowController> {

    #region Bound Game Objects
    [Header("Bound GameObjects")]
    [SerializeField]
    protected RectTransform _CanvasScaler;

    [SerializeField]
    protected Transform _SceneRoot;   
    #endregion

    #region Properties
    public Transform SceneRoot {
        get { return _SceneRoot; }
    }

    public RectTransform SceneRootRT {
        get {
            if (_SceneRootRT == null)
                _SceneRootRT = SceneRoot.GetComponent<RectTransform>();

            return _SceneRootRT;
        }
    }
    
    public Canvas Canvas {
        get {
            if (_Canvas == null)
                _Canvas = SceneRoot.GetComponent<Canvas>();

            return _Canvas;
        }
    }
    
    public Type CurrentlyVisibleScreenController => _CurrentlyVisibleScreenController;

    public Type PreviouslyVisibleScreenController => _PreviouslyVisibleScreenController;

    public List<Type> CurrentlyVisibleScreenOverlays => _CurrentlyVisibleScreenOverlays;

    public bool IsScreenTransitionInProgress => _ScreenTransitionInProgress;

    #endregion

    private Type _PreviouslyVisibleScreenController = null;
    
    private Type _CurrentlyVisibleScreenController = null;

    private List<Type> _CurrentlyVisibleScreenOverlays = new List<Type>();

    protected bool _ScreenTransitionInProgress = false;

    private RectTransform _SceneRootRT;
    
    private Canvas _Canvas;

    List<Type> _PendingControllerClasses = new List<Type>();
    List<bool> _PendingAnimated = new List<bool>();
    List<object[]> _PendingParams = new List<object[]>();

    public void ShowScreen(Type nextControllerClass, bool animated, params object[] extraValues) {

        // temporarilly disable all screen animation until there is time to add them back again
        animated = false;
        
        if (_ScreenTransitionInProgress) {
            _PendingControllerClasses.Add(nextControllerClass);
            _PendingAnimated.Add(animated);
            _PendingParams.Add(extraValues);
            //Debug.LogWarning("Screen transition in progress, ignoring "+nextControllerClass);
            return;
        }

        if (_CurrentlyVisibleScreenController == nextControllerClass) {
            Debug.LogWarning(nextControllerClass + " is already visible, ignoring");
            return;
        }
        
        _ScreenTransitionInProgress = true;

        MainController
            .Instance
            .StopAllCoroutines();
        
        _PreviouslyVisibleScreenController = _CurrentlyVisibleScreenController;
        _CurrentlyVisibleScreenController = nextControllerClass;

        if (PreviouslyVisibleScreenController != null) {
            
            TinyMessengerHub
                .Instance
                .Publish(
                    Msg.HideScreen.Get(
                        PreviouslyVisibleScreenController,
                        animated,
                        HideScreenCompleted(_CurrentlyVisibleScreenController, animated, extraValues)));
        } else {
            HideScreenCompleted(
                _CurrentlyVisibleScreenController, 
                animated, 
                extraValues)(0.0f);
        }        
    }

    private Action<float> HideScreenCompleted(Type nextController, bool animated, object[] extraValues) {
        return (float remainingAnimation) => {            
            TinyMessengerHub
                .Instance
                .Publish(
                    Msg.ShowScreenWorker.Get(
                        nextController,
                        animated,
                        remainingAnimation,                    
                        extraValues));            

            UtilitiesController
                .Instance
                .CallDelayed(
                    remainingAnimation, 
                    () => {
                        UtilitiesController.Instance.CallDelayedFrames(1, () => {
                            _ScreenTransitionInProgress = false;

                            if (_PendingControllerClasses.Count > 0)
                                ShowScreen(
                                    _PendingControllerClasses.Pop(),
                                    _PendingAnimated.Pop(),
                                    _PendingParams.Pop());
                        });                        
                    });
        };        
    }

    public void ShowScreenOverlay(Type nextController, bool animated, params object[] extraValues) {
        if (_CurrentlyVisibleScreenOverlays.Contains(nextController)) {
            Debug.Log(nextController +" is already visible");
            return;
        }
        
        _CurrentlyVisibleScreenOverlays.Remove(nextController);
        _CurrentlyVisibleScreenOverlays.Add(nextController);

        TinyMessengerHub
            .Instance
            .Publish(
                Msg.ShowScreenWorker.Get(
                    nextController,
                    animated,
                    0.0f,                    
                    extraValues));   
    }

    public void HideScreenOverlay(Type controllerToClose, bool animated) {
        if (!_CurrentlyVisibleScreenOverlays.Contains(controllerToClose)) {
            Debug.LogWarning("No " + controllerToClose +" to close");
            return;
        }
        
        _CurrentlyVisibleScreenOverlays.Remove(controllerToClose);

        TinyMessengerHub
            .Instance
            .Publish(
                Msg.HideScreen.Get(
                    controllerToClose,
                    animated));
    }

    public void HideAllOverlays(bool animated) {
        while (_CurrentlyVisibleScreenOverlays.Count > 0)
            HideScreenOverlay(_CurrentlyVisibleScreenOverlays[0], animated);
    }
    
    public void CloseCurrentScreen(bool animated = false) {
        var prevController = _CurrentlyVisibleScreenController;
        _CurrentlyVisibleScreenController = null;

        if (prevController != null)
            TinyMessengerHub
                .Instance
                .Publish(
                    Msg.HideScreen.Get(
                        prevController,
                        animated));
    }

    public void ElevateToOverlay(Transform overlay) {
        overlay
            .transform
            .SetParent(UISizePreserver.ROOTScreenAdjusted.transform, false);
    }
    
    /*
         * Translates vector from screen position into the canvas scale position
         */
    public Vector2 ToCanvasScalePoint(Vector2 vec) {
        vec = Camera.main.ScreenToViewportPoint(vec);
        float scale = _CanvasScaler.sizeDelta.y / Camera.main.pixelHeight;
        float deltaXVal = ((Camera.main.pixelWidth * scale - _CanvasScaler.sizeDelta.x)) / 2;

        return new Vector2(
            vec.x * Camera.main.pixelWidth * scale - deltaXVal,
            vec.y * Camera.main.pixelHeight * scale);
    }

    /*
     * Scales vec value to canvas scale
     */
    public Vector2 ToCanvasScale(Vector2 vec) {
        float scale = _CanvasScaler.sizeDelta.y / Camera.main.pixelHeight;

        return new Vector2(
            vec.x * scale,
            vec.y * scale);
    }
    
    [Serializable]
    public enum ScreenType {
        NONE                     = 0,
        Intro_SCREEN           = 2,
        Login_Screen = 4
    }
    
    public static System.Type GetScreenType(ScreenType type) {
        switch (type) {
            case ScreenType.Intro_SCREEN:        return typeof(introScreenController);
            case ScreenType.Login_Screen:        return typeof(LoginScreenViewController);

            default: return null;
        }
    }
}
