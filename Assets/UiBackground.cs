using BayatGames.SaveGameFree;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
public class UiBackground : MonoBehaviour
{
    public static Texture2D rotate(Texture2D t)
    {
        Texture2D newTexture = new Texture2D(t.height, t.width, t.format, false);

        for (int i = 0; i < t.width; i++)
        {
            for (int j = 0; j < t.height; j++)
            {
                newTexture.SetPixel(j, i, t.GetPixel(t.width - i, j));
            }
        }
        newTexture.Apply();
        return newTexture;
    }


    public static Texture2D Create(Gradient grad, int width = 32, int height = 1)
    {
        var gradTex = new Texture2D(width, height, TextureFormat.ARGB32, false);
        gradTex.filterMode = FilterMode.Bilinear;
        float inv = 1f / (width);
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                var t = x * inv;
                Color col = grad.Evaluate(t);
                gradTex.SetPixel(x, y, col);
            }
        }
        gradTex.Apply();
        gradTex = rotate(gradTex);
        return gradTex;
    }


    string color;
    string color2;
    RawImage img;
    private void Start()
    {
        img = GetComponent<RawImage>();
        updatefromprefs();

        StartCoroutine(WaitAndUpdate(Random.Range(.1f, .5f)));
    }

    private IEnumerator WaitAndUpdate(float waitTime)
    {
        while (true)
        {
            
            update();
            yield return new WaitForSeconds(waitTime);
        }
    }

    public void update()
    {
        if (color != SaveGame.Load<UIData.defaultTheme>("saved_uidata").Back_Grad_Start || color2 != SaveGame.Load<UIData.defaultTheme>("saved_uidata").Back_Grad_End)

        {
            updatefromprefs();
        }
    }
    public Color getfromhex(string col)
    {
        Color color;
        if (ColorUtility.TryParseHtmlString(col, out color))
        { return color; }
        else
        {
            return Color.white;
        }
    }

    public void updatefromprefs()
    {
        Gradient grad = new Gradient();
        color = SaveGame.Load<UIData.defaultTheme>("saved_uidata").Back_Grad_Start;
        color2 = SaveGame.Load<UIData.defaultTheme>("saved_uidata").Back_Grad_End;
        GradientColorKey[] DARKNESS_COLOR_KEY = { new GradientColorKey(getfromhex(color), 0), new GradientColorKey(getfromhex(color2), 1) };
        GradientAlphaKey[] DARKNESS_ALPHA_KEY = { new GradientAlphaKey(1, 1), new GradientAlphaKey(1, 1) };

        grad.SetKeys(DARKNESS_COLOR_KEY, DARKNESS_ALPHA_KEY);


        img.texture = Create(grad);
    }

}
