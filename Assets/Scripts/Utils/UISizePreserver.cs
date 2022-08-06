
using System;
using UnityEngine;
using UnityEngine.UI;
public class UISizePreserver : MonoBehaviour
{
    public static int OHEIGHT;

    public static int SHEIGHT;

    public static int DHEIGHT;

    public static float FSCALE;

    public static GameObject ROOTScreenAdjusted;

    [SerializeField]
    protected RectTransform _TargetRect;

    private bool _Inited;

    private int _Counter = 3;

    private int _DisableScaller = 0;

    protected void Start()
    {
        DHEIGHT = Display.main.systemHeight;
        SHEIGHT = Screen.height;
        OHEIGHT = Screen.height;

#if UNITY_ANDROID && !UNITY_EDITOR
#else
        FSCALE = 1.0f;
        ROOTScreenAdjusted = this.gameObject;
#endif
    }

    protected void Update()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        if (_Counter > 0){
            _Counter--;
            return;
        }

        if (_DisableScaller > 0){
            _DisableScaller--;
            if (_DisableScaller <= 0){
              _TargetRect.GetComponent<CanvasScaler>().enabled = false;
            }
        }

        if (!_Inited) {
            _Inited = true;

            var container = new GameObject("ROOTScreenAdjusted");
            ROOTScreenAdjusted = container;
            container.AddComponent<RectTransform>();
            container.transform.SetParent(transform, false);

            var rTrans = container.GetComponent<RectTransform>();
            rTrans.anchorMin = new Vector2(0.5f, 1.0f);
            rTrans.anchorMax = new Vector2(0.5f, 1.0f);
            rTrans.pivot = new Vector2(0.5f, 1.0f);
            
            rTrans.sizeDelta = new Vector2(_TargetRect.rect.width, _TargetRect.rect.height);
            rTrans.anchoredPosition = Vector2.zero;

            var len = _TargetRect.transform.childCount;
            while (len > 0){
                var child = _TargetRect.transform.GetChild(len - 1);
                if (child != container.transform){
                    child.transform.SetParent(container.transform, false);
                }

                len--;
            }

            container.transform.localScale = _TargetRect.transform.localScale;

            
            
            FSCALE = container.transform.localScale.x;
            SHEIGHT = Mathf.FloorToInt(SHEIGHT / FSCALE); 
            
            _DisableScaller = 3;
        }
#endif
    }
}
