
using UnityEngine;

public static class RenderTextureExtension
{
    public static void Clear(this RenderTexture renderTexture)
    {
        var rt = RenderTexture.active;
        RenderTexture.active = renderTexture;
        GL.Clear(true, true, Color.clear);
        RenderTexture.active = rt;
    }
}
