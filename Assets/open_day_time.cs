using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;
public class open_day_time : MonoBehaviour
{

    public RawImage[] daybubbles;
    public Color slectedcol;
    public Color defcolor;
    int selectedday = 0;
    List<open_time_settings> day_prop = new List<open_time_settings>();



    public Toggle open24;
    public Toggle closed;
    public Text opentime;
    public Text closetime;

    public void set_open24(bool val)
    {
         day_prop[selectedday].open24 = val;
        
    }

    public void set_closed(bool val)
    {
         day_prop[selectedday].closed = val;
     
    }

    public void set_open_time(string time)
    {
         day_prop[selectedday].opentime = time;
         update_day_vals();
    }

    public void set_close_time(string time)
    {
        day_prop[selectedday].closetime = time;
        update_day_vals();

    }
    public class open_time_settings
    {
        public bool open24;
        public bool closed;
        public string opentime;
        public string closetime;
    }

    public void update_day_vals()
    {
        Debug.Log(selectedday);
        Debug.Log(day_prop.Count);
        open24.isOn = day_prop[selectedday].open24;
        closed.isOn = day_prop[selectedday].closed;
        opentime.text = day_prop[selectedday].opentime;
        closetime.text = day_prop[selectedday].closetime;

    }

    
    void init_dayprop()
    {
        for(int i=0; i<7;  i++)
        {
            Debug.Log("adding");
            Debug.Log(day_prop.Count);
            open_time_settings tmp = new open_time_settings();
            tmp.closed = false;
            tmp.open24 = false;
            tmp.opentime = "Tap to set";
            tmp.closetime = "Tap to set";
            day_prop.Add(tmp);
        }
    }

    public void onDay_select(int ind)
    {
        int i = 0;
        foreach(var img in daybubbles)
        {
            if (i == ind) img.color = slectedcol;
            else img.color = defcolor;
            i++;
           
        }
        selectedday = ind;
        update_day_vals();
    }


    private void Start()
    {
        init_dayprop();
        update_day_vals();
        daybubbles[selectedday].color = slectedcol;
    }

}
