using System;
#if UNITY_IOS
using DeadMosquito.IosGoodies;
#endif
#if UNITY_ANDROID
using DeadMosquito.AndroidGoodies;
#endif
using UnityEngine;

public class MobileUtils
{
    private static int _ActionBarHeight = -1;

    public static float GetKeyboardHeightRatio()
    {
        if (Application.isEditor)
            return 0.5f;

#if UNITY_ANDROID
        using (var unityClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
        {
            var unityPlayer = unityClass
                .GetStatic<AndroidJavaObject>("currentActivity")
                .Get<AndroidJavaObject>("mUnityPlayer");
            var view = unityPlayer.Call<AndroidJavaObject>("getView");
            var result = 0;

            if (view != null)
            {
                using (var rect = new AndroidJavaObject("android.graphics.Rect"))
                {
                    view.Call("getWindowVisibleDisplayFrame", rect);
                    result = UISizePreserver.DHEIGHT - rect.Call<int>("height");
                }

                var dialog = unityPlayer.Get<AndroidJavaObject>("mSoftInputDialog");
                if (dialog != null)
                {
                    var window = dialog.Call<AndroidJavaObject>("getWindow");

                    if (window != null)
                    {
                        var decorView = window.Call<AndroidJavaObject>("getDecorView");

                        if (decorView != null)
                        {
                            var decorHeight = decorView.Call<int>("getHeight");
                            result += decorHeight;
                        }
                    }
                }
            }

            if (_ActionBarHeight == -1)
            {
                _ActionBarHeight = result;
            }

            result -= _ActionBarHeight;

            return (float)result / UISizePreserver.OHEIGHT;
        }
#elif UNITY_IOS
        return (float) TouchScreenKeyboard.area.height / UISizePreserver.SHEIGHT;
#endif

        return 0.4f;
    }

    public static void ShowNativeNotification(
            string title,
            string message,
            string button,
            Action onClosed = null)
    {
        Debug.Log($"Native notification: {title} - {message} ({button})");

#if UNITY_ANDROID
        AndroidAlertDialog.ShowMessageDialog(
            title,
            message,
            button,
            () => Lambda.CallIfNotNull(onClosed),
            () => Lambda.CallIfNotNull(onClosed));
#elif UNITY_IOS
        IGDialogs.ShowOneBtnDialog(
            title, 
            message, 
            button, 
            () => { Lambda.CallIfNotNull(onClosed); });
#else
        //TODO: handle somehow in PC / Web builds
#endif
    }
}