using UnityEngine;
using UnityEngine.UI;
using PolyAndCode.UI;

//Cell class for demo. A cell in Recyclable Scroll Rect must have a cell class inheriting from ICell.
//The class is required to configure the cell(updating UI elements etc) according to the data during recycling of cells.
//The configuration of a cell is done through the DataSource SetCellData method.
//Check RecyclableScrollerDemo class
public class themedemo : MonoBehaviour, ICell
{
  

    //Model
    public ThemeInfo _themeInfo;
    private int _cellIndex;
    public RawImage background;
    public RawImage[] button;
    public Text heading;
    public Text[] alltexts;
    public Button butt;
   public UIData ui;
    public themeloader parent;
    private void Start()
    {
        //Can also be done in the inspector
        ui = GetComponent<UIData>();
       
       
    }


    //This is called from the SetCell method in DataSource
    public void ConfigureCell(ThemeInfo themeInfo, int cellIndex)
    {
        _cellIndex = cellIndex;
        _themeInfo = themeInfo;

        heading.text = themeInfo.name;
        heading.color =  getfromhex(themeInfo.textcolor);

        foreach(var txt in alltexts)
        {
            txt.color = getfromhex(themeInfo.textcolor);
        }
        Gradient grad = new Gradient();
      
        GradientColorKey[] DARKNESS_COLOR_KEY = { new GradientColorKey(getfromhex(themeInfo.backcolorstart), 0), new GradientColorKey(getfromhex(themeInfo.backcolorend), 1) };
        GradientAlphaKey[] DARKNESS_ALPHA_KEY = { new GradientAlphaKey(1, 1), new GradientAlphaKey(1, 1) };

        grad.SetKeys(DARKNESS_COLOR_KEY, DARKNESS_ALPHA_KEY);


        background.texture = Create(grad);

        foreach(var butt in button)
        butt.color = getfromhex(themeInfo.buttoncolor);
        Debug.Log(_themeInfo.backcolorstart);
        var cols = butt.colors;
        cols.normalColor = getfromhex(_themeInfo.buttoncolor);
        butt.colors = cols;
        GetComponent<Button>().onClick.AddListener(ButtonListener);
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
    public static Texture2D Create(Gradient grad, int width = 32, int height = 2)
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

    public void ButtonListener()
    {
        Debug.Log(_themeInfo.backcolorstart);
        Debug.Log(_themeInfo.backcolorend);
        Debug.Log(_themeInfo.textcolor);
        Debug.Log(_themeInfo.buttoncolor);
        Debug.Log(_themeInfo.butttextcolor);
      ui.settheme(_themeInfo.backcolorstart,_themeInfo.backcolorend,_themeInfo.textcolor,_themeInfo.buttoncolor,_themeInfo.butttextcolor);
        parent.onthemeselect();
    }
}
