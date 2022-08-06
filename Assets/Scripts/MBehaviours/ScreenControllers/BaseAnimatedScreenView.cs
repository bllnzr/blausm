using DG.Tweening;
using SRF;
using System;
using System.Collections.Generic;
using UnityEngine;

public abstract class BaseAnimatedScreenView : MonoBehaviour
{
    public enum SCREEN_ANIM_TYPE
    {
        SLIDE_FROM_RIGHT_SIDE = 0,
        SLIDE_FROM_BOTTOM = 1,
        SCREEN_SLIDE = 2,
        SLIDE_FROM_LEFT_SIDE = 3,

        NONE = 999
    }

    public enum NAVIGATION_DIRECTION
    {
        NONE,
        FORWARD,
        BACKWARD,
    }

    #region Animation Definitions
    public static List<Action<RectTransform, float, NAVIGATION_DIRECTION>[]> SCREEN_ANIMATIONS =
        new List<Action<RectTransform, float, NAVIGATION_DIRECTION>[]> {
            
            #region SLIDE_FROM_RIGHT_SIDE
            new Action<RectTransform, float, NAVIGATION_DIRECTION>[] {
                // entrance
                (RectTransform rTransform,  float duration, NAVIGATION_DIRECTION dir) => {
                    DOTween.Kill(rTransform);

                    var canvasGroup =
                        rTransform
                            .gameObject
                            .GetComponentOrAdd<CanvasGroup>();
                    canvasGroup.alpha = 0.0f;
                    canvasGroup.interactable = false;
                    
                    // Wait for measurements to finish
                    UtilitiesController.Instance.CallDelayedFrames(
                        1,
                        () => {
                            canvasGroup.alpha = 1.0f;
                            var width = rTransform.rect.width;

                            rTransform.anchoredPosition = new Vector2(width, 0);
                            rTransform
                                .DOAnchorPosX(0.0f, duration)
                                .SetEase(Ease.OutExpo)
                                .OnComplete(() => {});
                                    canvasGroup.interactable = true;
                                });
                },
                // departure
                (RectTransform rTransform, float duration, NAVIGATION_DIRECTION dir) => {
                    DOTween.Kill(rTransform);

                    var width = rTransform.rect.width;

                    var canvasGroup =
                        rTransform
                            .gameObject
                            .GetComponentOrAdd<CanvasGroup>();
                    canvasGroup.interactable = false;

                    rTransform.anchoredPosition = new Vector2(0, 0);
                    rTransform
                        .DOAnchorPosX(width, duration)
                        .SetEase(Ease.OutExpo);
                }
            },
            #endregion
            
            #region SLIDE_FROM_BOTTOM
            new Action<RectTransform, float, NAVIGATION_DIRECTION>[] {
                // entrance
                (RectTransform rTransform,  float duration, NAVIGATION_DIRECTION dir) => {
                    DOTween.Kill(rTransform);

                    var canvasGroup =
                        rTransform
                            .gameObject
                            .GetComponentOrAdd<CanvasGroup>();
                    canvasGroup.alpha = 0.0f;
                    canvasGroup.interactable = false;
                    
                    // Wait for measurements to finish
                    UtilitiesController.Instance.CallDelayedFrames(
                        1,
                        () => {
                            var height = rTransform.rect.height;

                            canvasGroup.alpha = 1.0f;

                            rTransform.anchoredPosition = new Vector2(0, -height);
                            rTransform
                                .DOAnchorPosY(0.0f, duration)
                                .SetEase(Ease.OutExpo)
                                .OnComplete(() => {
                                    canvasGroup.interactable = true;
                                });
                        });
                },
                // departure
                (RectTransform rTransform, float duration, NAVIGATION_DIRECTION dir) => {
                    DOTween.Kill(rTransform);

                    var canvasGroup =
                        rTransform
                            .gameObject
                            .GetComponentOrAdd<CanvasGroup>();
                    canvasGroup.interactable = false;

                    var height = rTransform.rect.height;

                    rTransform.anchoredPosition = new Vector2(0, 0);
                    rTransform
                        .DOAnchorPosY(-height, duration)
                        .SetEase(Ease.OutExpo);
                }
            },
            #endregion
            
            #region SCREEN_SLIDE
            new Action<RectTransform, float, NAVIGATION_DIRECTION>[] {
                // entrance
                (RectTransform rTransform,  float duration, NAVIGATION_DIRECTION dir) => {
                    DOTween.Kill(rTransform);

                    switch (dir) {
                        case NAVIGATION_DIRECTION.FORWARD:
                            // ensure it's overlapping other screens
                            rTransform
                                .GetFirstFromParent<ScreenControllerBase>()
                                .transform
                                .SetAsLastSibling();

                            var canvasGroup =
                                rTransform
                                    .gameObject
                                    .GetComponentOrAdd<CanvasGroup>();
                            canvasGroup.alpha = 0.0f;
                            canvasGroup.interactable = false;
                    
                            // Wait for measurements to finish
                            UtilitiesController.Instance.CallDelayedFrames(
                                1,
                                () => {
                                    canvasGroup.alpha = 1.0f;
                                    var width = rTransform.rect.width;

                                    rTransform.anchoredPosition = new Vector2(width, 0);
                                    rTransform
                                        .DOAnchorPosX(0.0f, duration)
                                        .SetEase(Ease.OutExpo)
                                        .OnComplete(() => {});
                                    canvasGroup.interactable = true;
                                });
                            break;
                        default:
                            break;
                    }
                },
                // departure
                (RectTransform rTransform, float duration, NAVIGATION_DIRECTION dir) => {
                    DOTween.Kill(rTransform);

                    var width = rTransform.rect.width;

                    switch (dir) {
                        case NAVIGATION_DIRECTION.BACKWARD:
                            rTransform
                                .GetFirstFromParent<ScreenControllerBase>()
                                .transform
                                .SetAsLastSibling();

                            var canvasGroup =
                                rTransform
                                    .gameObject
                                    .GetComponentOrAdd<CanvasGroup>();
                            canvasGroup.interactable = false;

                            rTransform.anchoredPosition = new Vector2(0, 0);
                            rTransform
                                .DOAnchorPosX(width, duration)
                                .SetEase(Ease.OutExpo);
                            break;
                        default:
                            break;
                    }
                }
            },
            #endregion

            #region SLIDE_FROM_LEFT_SIDE
            new Action<RectTransform, float, NAVIGATION_DIRECTION>[] {
                // entrance
                (RectTransform rTransform,  float duration, NAVIGATION_DIRECTION dir) => {
                    DOTween.Kill(rTransform);

                    var canvasGroup =
                        rTransform
                            .gameObject
                            .GetComponentOrAdd<CanvasGroup>();
                    canvasGroup.alpha = 0.0f;
                    canvasGroup.interactable = false;
                    
                    // Wait for measurements to finish
                    UtilitiesController.Instance.CallDelayedFrames(
                        1,
                        () => {
                            canvasGroup.alpha = 1.0f;
                            var width = rTransform.rect.width;

                            rTransform.anchoredPosition = new Vector2(-width, 0);
                            rTransform
                                .DOAnchorPosX(0.0f, duration)
                                .SetEase(Ease.OutExpo)
                                .OnComplete(() => {});
                                    canvasGroup.interactable = true;
                                });
                },
                // departure
                (RectTransform rTransform, float duration, NAVIGATION_DIRECTION dir) => {
                    DOTween.Kill(rTransform);

                    var width = rTransform.rect.width;

                    var canvasGroup =
                        rTransform
                            .gameObject
                            .GetComponentOrAdd<CanvasGroup>();
                    canvasGroup.interactable = false;

                    rTransform.anchoredPosition = new Vector2(0, 0);
                    rTransform
                        .DOAnchorPosX(-width, duration)
                        .SetEase(Ease.OutExpo);
                }
            },
            #endregion
        };
    #endregion

    [Header("Screen Animation Properties"),
     SerializeField]
    protected SCREEN_ANIM_TYPE _AnimType = SCREEN_ANIM_TYPE.NONE;

    [SerializeField]
    protected GameObject _Container;

    public virtual void AnimateEntrance(float duration = 0.5f, NAVIGATION_DIRECTION direction = NAVIGATION_DIRECTION.NONE)
    {
        if (_AnimType == SCREEN_ANIM_TYPE.NONE) return;

        SCREEN_ANIMATIONS[(int)_AnimType][0](
            _Container.GetComponent<RectTransform>(),
            duration,
            direction);
    }

    public virtual void AnimateDeparture(float duration = 0.5f, NAVIGATION_DIRECTION direction = NAVIGATION_DIRECTION.NONE)
    {
        if (_AnimType == SCREEN_ANIM_TYPE.NONE) return;

        SCREEN_ANIMATIONS[(int)_AnimType][1](
            _Container.GetComponent<RectTransform>(),
            duration,
            direction);
    }
}