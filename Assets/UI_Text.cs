using BayatGames.SaveGameFree;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class UI_Text : MonoBehaviour
{
    Text text;
    string color = "#000000";
    string ogtext;
    void Start()
    {

        text = GetComponent<Text>();
        ogtext = text.text;
        updatefromprefs();

        StartCoroutine(WaitAndUpdate(Random.Range(.1f, .5f)));
    }

    private IEnumerator WaitAndUpdate(float waitTime)
    {
        while ( SaveGame.Exists("saved_uidata"))
        {
            update();
            yield return new WaitForSeconds(waitTime);
           
        }
    }
    public void updatefromprefs()
    {

        color = SaveGame.Load<UIData.defaultTheme>("saved_uidata").Text_Color;
        text.color = getfromhex(color);
       
    }

    public string spacedtext(string otext)
    {
        string spaced = "" ;

        foreach(char c in otext)
        {
            spaced = spaced + c + " ";
        }


        return spaced;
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

   
   

   public void update()
    {

        if (color != SaveGame.Load<UIData.defaultTheme>("saved_uidata").Text_Color)
        {
            updatefromprefs();
        }
        if (SaveGame.Load<UIData.defaultTheme>("saved_uidata").Textspacing) text.text = spacedtext(ogtext);
        else text.text = ogtext;
    }
}
