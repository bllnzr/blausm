using System;
using UnityEngine;


class Lambda
{
    public static Action<GameObject> SetGameObjectActive(Boolean active)
    {
        return (GameObject obj) => { obj.SetActive(active); };
    }

    public static bool CallIfNotNull(Action callback)
    {
        bool result = true;

        try
        {
            callback?.Invoke();
        }
        catch (Exception e)
        {
            Debug.Log($"Exception while calling lambdas: {e.ToString()}");
            result = false;
        }

        return result;
    }

    public static Action GetCallIfNotNull(Action callback)
    {
        return () => { CallIfNotNull(callback); };
    }
}
