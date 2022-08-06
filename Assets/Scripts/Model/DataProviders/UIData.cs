using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BayatGames.SaveGameFree;
using Lean.Gui;
using UnityEngine.SceneManagement;
public class UIData : MonoBehaviour

{
    Firebase_Provider cloud_provider;
    public class UIdataParams
    {
     

        public string Back_Grad_Start { get; set; } = "bgstartgrad";
        public string Back_Grad_End { get; set; } = "bgendgrad";
        public string Text_Color { get; set; } = "textcol";
        public string Button_Color { get; set; } = "buttcol";
        public string Button_Text_Color { get; set; } = "butttextcol";
        public string Textspacing { get; set; } = "spacedtext";

       
        public UIdataParams()
        {
      Back_Grad_Start = "bgstartgrad";
        Back_Grad_End  = "bgendgrad";
       Text_Color  = "textcol";
         Button_Color  = "buttcol";
        Button_Text_Color  = "butttextcol";
        Textspacing = "spacedtext";
          
        }

}


    public class defaultTheme
        {


    public string Back_Grad_Start { get; set; } = "#FFFFFF";
    public string Back_Grad_End { get; set; } = "#908BAA";
    public string Text_Color { get; set; } = "#000000";
    public string Button_Color { get; set; } = "#C7BDF5";
    public string Button_Text_Color { get; set; } = "#000000";
    public bool Textspacing { get; set; } = false;
    public string current_theme { get; set; } = "light";
    }
  
    private void Start()
    {
        if(!SaveGame.Exists("saved_uidata"))
        {
            defaultTheme light =  new defaultTheme();
            light.Back_Grad_Start = "#FFFFFF";
            light.Back_Grad_End = "#FFFFFF";
            light.Text_Color = "#000000";
            light.Button_Color = "#C7BDF5";
            light.Button_Text_Color = "#000000";
            light.current_theme = "light";
            SaveGame.Save<defaultTheme>("saved_uidata", light);

        }


        cloud_provider = GetComponentInParent<Firebase_Provider>();
      
    }

    public void spacedtext(bool val)
    {
        defaultTheme custom = SaveGame.Load<defaultTheme>("saved_uidata");
        custom.Textspacing = val;
         SaveGame.Save<defaultTheme>("saved_uidata", custom);
    }
    public void setDarkMode()
    {

        defaultTheme dark = SaveGame.Load<defaultTheme>("saved_uidata");
        dark.Back_Grad_Start =  "#908BAA";
        dark.Back_Grad_End = "#000000";
        dark.Text_Color = "#FFFFFF";
       dark.Button_Color = "#908BAA";
        dark.Button_Text_Color = "#FFFFFF";
        dark.current_theme = "dark";
        SaveGame.Save<defaultTheme>("saved_uidata", dark);
         
       
    }

    public void setLightMode()
    {
        defaultTheme light = SaveGame.Load<defaultTheme>("saved_uidata");
        light.Back_Grad_Start = "#f9ffd7";
        light.Back_Grad_End = "#908BAA";
       light.Text_Color = "#000000";
       light.Button_Color = "#C7BDF5";
       light.Button_Text_Color = "#000000";
        light.current_theme = "light";
        SaveGame.Save<defaultTheme>("saved_uidata", light);

    }
  
    public void settheme( string backstart , string backend , string textcol , string buttoncol , string buttontextcol)
    {
     defaultTheme custom = SaveGame.Load<defaultTheme>("saved_uidata");
        custom.Back_Grad_Start = backstart;
        custom.Back_Grad_End = backend;
        custom.Text_Color = textcol;
        custom.Button_Color = buttoncol ;
        custom.Button_Text_Color =  buttontextcol;
        SaveGame.Save<defaultTheme>("saved_uidata", custom);

    }

   
}
