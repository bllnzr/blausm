using System;
using UnityEngine;

public static class TransformUtils
{
    public static String GetFullPath(this Transform transform)
    {
        String result = "";

        while (transform != null)
        {
            result = transform.name + "/" + result;
            transform = transform.parent;
        }

        return result;
    }

    public static T GetFirstFromParent<T>(this Transform transform) where T : MonoBehaviour
    {
        Transform t = transform;
        do
        {
            if (t == null) return default(T);

            T result = t.GetComponent<T>();

            if (result != null)
                return result;

            t = t.parent;
        } while (true);
    }

}
