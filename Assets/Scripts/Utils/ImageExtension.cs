using UnityEngine;
using UnityEngine.UI;

static class ImageExtension
{
    public static void SafeSpriteSet(this Image img, Sprite sprite)
    {
        if (img == null || img.gameObject == null) return;
        img.sprite = sprite;
    }
}
