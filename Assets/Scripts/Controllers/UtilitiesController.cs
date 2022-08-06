using System;
using System.Collections;
using UnityEngine;
using Zenject;

[Serializable]
public class UtilitiesController : Singleton<UtilitiesController>
{

  

    public void CallDelayed(float duration, Action callback)
    {
        if (callback == null) return;
        if (duration == 0.0f)
        {
            callback();
            return;
        }

        StartCoroutine(DelayCallbackCalling(duration, callback));
    }

    public void CallDelayedFrames(int framesNum, Action callback)
    {
        if (callback == null) return;
        if (framesNum == 0)
        {
            callback();
            return;
        }

        StartCoroutine(DelayCallbackCallingFrames(framesNum, callback));
    }

    public void CallWhenEndOfFrame(Action callback)
    {
        if (callback == null) return;
        StartCoroutine(DelayCallbackEndOfFrame(callback));
    }

    public IEnumerator DelayCallbackCalling(float duration, Action callback)
    {
        yield return new WaitForSeconds(duration);
        callback();
    }

    private IEnumerator DelayCallbackCallingFrames(int frames, Action callback)
    {
        while (frames-- > 0)
            yield return new WaitForEndOfFrame();
        callback();
    }

    private IEnumerator DelayCallbackEndOfFrame(Action callback)
    {
        yield return new WaitForEndOfFrame();
        callback();
    }

}
