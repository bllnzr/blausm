using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BayatGames.SaveGameFree;
using UnityEngine.UI;
public class custom_colors : MonoBehaviour
{

    Lean.Gui.LeanWindow window;

    private void Start()
    {
        window = GetComponent<Lean.Gui.LeanWindow>();
    }

    public void on_backcolorstart_change(Color col)
    {
        if (!window.on) return;
        UIData.defaultTheme custom = SaveGame.Load<UIData.defaultTheme>("saved_uidata");
        custom.Back_Grad_Start = col.ToHex();
       
        SaveGame.Save<UIData.defaultTheme>("saved_uidata", custom);
    }

   

  
    public void on_backcolorebd_change(Color col)
    {
        if (!window.on) return;
        UIData.defaultTheme custom = SaveGame.Load<UIData.defaultTheme>("saved_uidata");
        custom.Back_Grad_End = col.ToHex();

        SaveGame.Save<UIData.defaultTheme>("saved_uidata", custom);
    }


  
    public void on_forecolor_change(Color col)
    {
        if (!window.on) return;
        UIData.defaultTheme custom = SaveGame.Load<UIData.defaultTheme>("saved_uidata");
        custom.Button_Color = col.ToHex();

        SaveGame.Save<UIData.defaultTheme>("saved_uidata", custom);
    }

  
    public void on_textcolor_change(Color col)
    {
        if (!window.on) return;
        UIData.defaultTheme custom = SaveGame.Load<UIData.defaultTheme>("saved_uidata");
        custom.Text_Color = col.ToHex();

        SaveGame.Save<UIData.defaultTheme>("saved_uidata", custom);
    }


   
    public void on_butttextcolor_change(Color col)
    {
        if (!window.on) return;
        UIData.defaultTheme custom = SaveGame.Load<UIData.defaultTheme>("saved_uidata");
        custom.Button_Text_Color = col.ToHex();

        SaveGame.Save<UIData.defaultTheme>("saved_uidata", custom);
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
   
}
