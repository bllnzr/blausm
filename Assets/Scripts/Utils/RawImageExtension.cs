
using UnityEngine;
using UnityEngine.UI;

public static class RawImageExtension
{
    public static bool SafeTextureSet(this RawImage img, Texture texture)
    {
        if (img == null || img.gameObject == null) return false;
        img.texture = texture;
        return true;
    }
}
