using DG.Tweening;
using Mopsicus.Plugins;
using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class AdjustForKeyboard : MonoBehaviour
{
    [SerializeField]
    protected List<InputField> _InputField;

    [SerializeField]
    protected RectTransform _TranslateContainer;

    [SerializeField]
    //   protected float _MaxMoveY = -1;

    protected float _AdditionalMoveY
#if UNITY_ANDROID
        = 150;
#else
        = 120;
#endif

    public Action<bool> OnFocusChanged;

    private Dictionary<InputField, bool> _IsFocused = new Dictionary<InputField, bool>();

    private List<float> _YPos;

    private bool _WasKeyboardVisible;

    private float _PrevKeyboardHeightRatio = -1;

    private float _OrigYPos;

    private float _MoveYDelta;

    private float _StartingYPos;

    private bool _InFocus = false;

    private int _PendngPosChange = 0;

    private float _PendingNewYPos = 0;

    private float _w8 = 1.0f;

    protected void Awake()
    {
        foreach (var i in _InputField)
        {
            if (i == null) continue;

            var field = i;
            _IsFocused[field] = false;

            // if android
#if UNITY_ANDROID
            //OnFocusChanged
            var mobileInputField = i.GetComponent<MobileInputField>();
            if (mobileInputField == null)
            {
                Debug.LogWarning($"{i.name} has missing mobile input field component!", i.gameObject);
                continue;
            }

            mobileInputField.OnFocusChanged = (bool focusChanged) =>
            {
                _IsFocused[field] = focusChanged;
            };
#else
            field
                .onTouchScreenKeyboardStatusChanged
                .AddListener(status => {
            
                    switch (status) {
                        case TouchScreenKeyboard.Status.Visible:
                            _IsFocused[field] = true;
                            break;

                        case TouchScreenKeyboard.Status.Done:
                        case TouchScreenKeyboard.Status.Canceled:
                        case TouchScreenKeyboard.Status.LostFocus:
                            _IsFocused[field] = false;
                            break;
                    }
                });
#endif
        }
    }

    protected void OnEnable()
    {
        _OrigYPos = _TranslateContainer.anchoredPosition.y;
    }


    public void shake()
    {
        _TranslateContainer
                  .DOAnchorPosY(_OrigYPos + 20, 0.01f);
        _TranslateContainer
      .DOAnchorPosY(_OrigYPos, 0.01f);
    }

    protected void Update()
    {
        if (_InputField == null) return;

        if (_w8 > 0)
        {
            _w8 -= Time.deltaTime;
            return;
        }

        if (_YPos == null)
        {
            _YPos = new List<float>();

            foreach (var i in _InputField)
            {
                if (i == null)
                {
                    _YPos.Add(0);
                }
                else
                {
                    _YPos.Add(WindowController.Instance.Canvas.transform.InverseTransformPoint(i.transform.position).y);
                }
            }
        }

        SetFocus(_InputField.Any(x => x != null && IsFocused(x)));

        var keyboardHeightRatio = MobileUtils.GetKeyboardHeightRatio();
        if (keyboardHeightRatio != _PrevKeyboardHeightRatio && keyboardHeightRatio <= 0.05f)
        {
            // force update
            if (OnFocusChanged != null)
                OnFocusChanged(false);
        }
        _PrevKeyboardHeightRatio = keyboardHeightRatio;
    }

    protected void LateUpdate()
    {
        if (_PendngPosChange > 0)
        {
            _PendngPosChange--;

            if (_PendngPosChange <= 0)
            {
                DOTween.Kill(_TranslateContainer, false);
                _TranslateContainer
                    .DOAnchorPosY(_PendingNewYPos, 0.1f)
                    .SetEase(Ease.OutSine);
            }
        }
    }

    private void SetFocus(bool enabled)
    {
        var keyboardHeightRatio = MobileUtils.GetKeyboardHeightRatio();
        InputFieldPositionHolder info = null;

        if (enabled)
        {
            var pos = _InputField
                .FindIndex(IsFocused);
            var calcFor = _InputField[pos].GetComponent<RectTransform>();
            var origPOsY = _YPos[pos];
            info = _InputField[pos].GetComponent<InputFieldPositionHolder>();

#if UNITY_ANDROID && !UNITY_EDITOR
            _MoveYDelta =
                keyboardHeightRatio *
                (float)UISizePreserver.SHEIGHT;
#else
            _MoveYDelta =
                keyboardHeightRatio *
                1136.0f;
#endif

            // calc only once!
            if (info == null && !_WasKeyboardVisible && _WasKeyboardVisible != enabled)
            {
                // count current Y pos
                _StartingYPos =
                    origPOsY / UISizePreserver.FSCALE
                    + ((float)UISizePreserver.SHEIGHT)
                    / 2.0f;

                if (BuildConfig.Instance.KeyboardHeightDebug)
                    Debug.Log($"Current YPos : {_StartingYPos}");
            }

            if (info != null)
            {
                _StartingYPos = info.OrigPosY;
            }

            _MoveYDelta =
                Math.Max(0.0f,
                    _MoveYDelta - _StartingYPos
                    // additional space will make it easier to click next form field
                    + _AdditionalMoveY);

            if (!_WasKeyboardVisible && _WasKeyboardVisible != enabled && BuildConfig.Instance.KeyboardHeightDebug)
            {
                Debug.Log($"Height ratio {keyboardHeightRatio} rect height {UISizePreserver.SHEIGHT} moveY {_MoveYDelta} origY {_OrigYPos}");
            }
        }

        var newTargetPos = enabled ? _OrigYPos + _MoveYDelta : _OrigYPos;

        if (_WasKeyboardVisible != enabled || Math.Abs(_PendingNewYPos - newTargetPos) > 0.01f)
        {
            if (info != null)
                _PendngPosChange = 1;
            else
                _PendngPosChange = 5;

            _PendingNewYPos = newTargetPos;

            if (_WasKeyboardVisible != enabled && OnFocusChanged != null)
            {
                OnFocusChanged(enabled);
            }
        }

        _WasKeyboardVisible = enabled;
    }

    private bool IsFocused(InputField field)
    {
#if UNITY_ANDROID
        return _IsFocused.ContainsKey(field) && _IsFocused[field];
#else
        return field.isFocused;
#endif
    }
}

