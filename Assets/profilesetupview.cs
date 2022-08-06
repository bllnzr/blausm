using System;
using DG.Tweening;
using TinyMessenger;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;
using Zenject;
using BayatGames.SaveGameFree;
using System.Collections;
public class profilesetupview : MonoBehaviour
{
    public String[] types;
    int type_selected;
    public scroll2center[] lasst;
    public void setusertype(int type)
    {
        SaveGame.Save<string>("autismtype",types[type]);
        type_selected = type;
       if(type==0)
        {
            WindowController
          .Instance
          .ShowScreen(typeof(profileQuestions_nuroparent_controller), true);
        }
      
    }

    public void openurl(string url)
    {
        Debug.Log("privacy opened");
        Application.OpenURL(url);
    }
    private void Start()
    {
        int ind = 0;
        foreach(var typ in types)
        {
            if (typ == SaveGame.Load<string>("autismtype"))
            {
                type_selected = ind;
            }
            ind++;

        }
       
        if(SaveGame.Exists("bac2profile"))
        {

          StartCoroutine(  WaitAndUpdate(.1f)); 
        }
    }

    private IEnumerator WaitAndUpdate(float waitTime)
    {
       
            yield return new WaitForSeconds(waitTime);

        foreach (scroll2center sc in lasst)
        {
            sc.bring();
            Debug.Log("came back");
        }
        SaveGame.Delete("bac2profile");
    }

    public void startloc()
    {
        Input.location.Start(500f, 500f);
    }
    public void nextscrene()
    {
        if (type_selected == 1)
        {
            WindowController
                .Instance
                .ShowScreen(typeof(profilequetions_nuro_diverse_parent_controller), true);
        }
        if (type_selected == 2)
        {
            WindowController
                .Instance
                .ShowScreen(typeof(profilequetions_neruodiverse_adult_controller), true);
        }
    }
    public class Factory : Factory<profilesetupview> { }
}
