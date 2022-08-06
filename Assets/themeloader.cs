using System.Collections.Generic;
using UnityEngine;
using PolyAndCode.UI;
using System.Collections;
using BayatGames.SaveGameFree;
/// <summary>
/// Demo controller class for Recyclable Scroll Rect. 
/// A controller class is responsible for providing the scroll rect with datasource. Any class can be a controller class. 
/// The only requirement is to inherit from IRecyclableScrollRectDataSource and implement the interface methods
/// </summary>

//Dummy Data model for demostraion
public struct ThemeInfo
{
    public string backcolorstart;
    public string backcolorend;
    public string buttoncolor;
    public string name;
    public string textcolor;
    public string butttextcolor;
}

public class themeloader : MonoBehaviour, IRecyclableScrollRectDataSource
{
    [SerializeField]
    RecyclableScrollRect _recyclableScrollRect;

    [SerializeField]
    private int _dataLength;

    Firebase_Provider _provider;

    public GameObject listbase;

    //Dummy data List
    private List<ThemeInfo> _themeList = new List<ThemeInfo>();

    //Recyclable scroll rect's data source must be assigned in Awake.


    private void Start()
    {
        listbase.SetActive(false);
        _provider = GetComponentInParent<Firebase_Provider>();
       
       
    }

   public void themesgetter(bool getdark)
    {
        _themeList.Clear();
       
        _provider.getthemes( getdark ,(data) => 
        
        {


        foreach( var theme in data )
            {

                InitData(theme.Key, theme.Value);

            }

            listbase.SetActive(true);
            _recyclableScrollRect.DataSource = this;
            _recyclableScrollRect.ReloadData();
        });
      
    }
    private void Awake()
    { 
        
    }

    //Initialising _contactList with dummy data 
    private void InitData(string themename, Dictionary<string, object> themedata)
    {

        UIData.UIdataParams pramas = new UIData.UIdataParams();


        ThemeInfo obj = new ThemeInfo();
        obj.backcolorstart = themedata[pramas.Back_Grad_Start].ToString();
        obj.backcolorend = themedata[pramas.Back_Grad_End].ToString();
        obj.buttoncolor = themedata[pramas.Button_Color].ToString();
        obj.name = themename;
        obj.textcolor = themedata[pramas.Text_Color].ToString();
        obj.butttextcolor = themedata[pramas.Button_Text_Color].ToString();
        _themeList.Add(obj);
       
       
       
       

    }

    #region DATA-SOURCE

    /// <summary>
    /// Data source method. return the list length.
    /// </summary>
    public int GetItemCount()
    {
        return _themeList.Count;
    }

    public scroll2center nextscreen;
    public void onthemeselect()
    {
        nextscreen.bring();
    }

    /// <summary>
    /// Data source method. Called for a cell every time it is recycled.
    /// Implement this method to do the necessary cell configuration.
    /// </summary>
    public void SetCell(ICell cell, int index)
    {
        //Casting to the implemented Cell
        var item = cell as themedemo;
        item.parent = this;
        item.ConfigureCell(_themeList[index], index);
Debug.Log( _themeList[index].backcolorstart);

    }

    #endregion
}