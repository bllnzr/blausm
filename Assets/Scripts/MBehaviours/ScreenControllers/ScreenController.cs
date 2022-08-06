using System;
using UnityEngine;
using Zenject;

/*
 Screen is always loaded, but can load and unload its prefabs to preserve memory
*/
public abstract class ScreenController<TValue> : ScreenControllerBase where TValue : MonoBehaviour
{

    protected Factory<TValue> _Factory = null;

    protected TValue _View;

    protected TValue _PausedView;

    protected Type _ClassType;

    public TValue View
    {
        get { return _View; }
    }

    public bool IsVisible
    {
        get { return _View != null; }
    }

    public bool IsPaused
    {
        get { return _PausedView; }
    }

    #region MonoBehaviour
    protected virtual void Awake()
    {
        _ClassType = GetType();

        TinyTokenManager.Instance.Register<Msg.ShowScreenWorker>(this, m =>
        {
            if (_ClassType != m.ControllerClass) return;

            // firstly pass params
            PassParameters(m.ExtraValues);
            // then show screen
            ShowScreen(m.Animated, m.RemainingAnimationTime);
        });
        TinyTokenManager.Instance.Register<Msg.HideScreen>(this, (m) =>
        {
            if (_ClassType != m.ControllerClass) return;
            HideScreen(m.Animated, m.FinishedHideAnimation);
        });
    }

    protected virtual void Start() { }

    protected virtual void OnDestroy()
    {
        TinyTokenManager.Instance.UnregisterAll(this);
    }
    #endregion

    #region IScreenController
    protected virtual void ShowScreen(bool animated, float remainingAnimationTime)
    {
        if (_Factory == null)
        {
            Debug.LogError("Factory needs to be set to use screen controller class!", this);
            return;
        }

        if (_View == null)
        {
            _View = _Factory.Create();
            _View
                .transform
                .SetParent(transform, false);
        }

        _View
            .gameObject
            .SetActive(true);
    }

    protected virtual void PassParameters(object[] param) { }

    protected virtual void HideScreen(bool animated, Action<float> animationDone)
    {
        if (_Factory == null)
        {
            Debug.LogError("Factory needs to be set to use screen controller class!", this);
            return;
        }

        HandleScreenExitTransitionAnimation(
            animated,
            (float remainingAnimDuration) =>
            {
                UtilitiesController.Instance.CallDelayed(
                    remainingAnimDuration,
                    () =>
                    {
                        if (_View != null)
                        {
                            DestroyImmediate(_View.gameObject);
                        }

                        _View = null;

                        Resources.UnloadUnusedAssets();
                        GC.Collect();
                    });

                if (animationDone != null)
                    animationDone(remainingAnimDuration);
            });
    }

    protected virtual void HandleScreenExitTransitionAnimation(bool animated, Action<float> showNextScreen)
    {
        showNextScreen(0.0f);
    }
    #endregion

    protected void AnimViewEntrance(bool animated = true)
    {
        var view = _View as BaseAnimatedScreenView;
        if (view == null) return;

        var order = BuildConfig.Instance.GetOrder(
            WindowController.Instance.CurrentlyVisibleScreenController,
            WindowController.Instance.PreviouslyVisibleScreenController);
        var navDir = BaseAnimatedScreenView.NAVIGATION_DIRECTION.NONE;
        if (order > 0) navDir = BaseAnimatedScreenView.NAVIGATION_DIRECTION.FORWARD;
        if (order < 0) navDir = BaseAnimatedScreenView.NAVIGATION_DIRECTION.BACKWARD;

        view.AnimateEntrance(
            0.0f, //animated ? 0.5f : 0.0f, 
            navDir);
    }

    protected float AnimViewDeparture(bool animated = true)
    {
        var view = _View as BaseAnimatedScreenView;
        if (view == null) return 0.0f;

        var order = BuildConfig.Instance.GetOrder(
            WindowController.Instance.CurrentlyVisibleScreenController,
            WindowController.Instance.PreviouslyVisibleScreenController);
        var navDir = BaseAnimatedScreenView.NAVIGATION_DIRECTION.NONE;
        if (order > 0) navDir = BaseAnimatedScreenView.NAVIGATION_DIRECTION.FORWARD;
        if (order < 0) navDir = BaseAnimatedScreenView.NAVIGATION_DIRECTION.BACKWARD;

        var animTime = animated ? 0.5f : 0.0f;
        view.AnimateDeparture(animTime, navDir);
        return animTime;
    }
}

