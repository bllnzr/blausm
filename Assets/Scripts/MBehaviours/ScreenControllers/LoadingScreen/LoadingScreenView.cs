using System;
using DG.Tweening;
using TinyMessenger;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;
using Zenject;
using BayatGames.SaveGameFree;

using System.Collections;

public class LoadingScreenView : MonoBehaviour {


    Firebase_Provider provider;
    public GameObject underverif;
    public GameObject lodingprofile;
    private void Start()
    {
        
        underverif.SetActive(false);
        lodingprofile.SetActive(false);
        Debug.Log("checking signin");
        SaveGame.Delete("bac2profile");
        provider = GetComponentInParent<Firebase_Provider>();
      if(  provider.islogeedin()) profilenpage() ;
    }
    public void Loginpage() {

       
        
        DOTween
           .Sequence().AppendCallback(() => {
               WindowController
                   .Instance
                   .ShowScreen(typeof(LoginScreenViewController), true);
           });


    }

    bool status = false;
    bool donecheckin = false;
    public void profilenpage()
    {
        Input.location.Start(500f, 500f);
        lodingprofile.SetActive(true);
        StartCoroutine(openfindcircle());

        provider.getuserdata(
           
            (data) =>
            {
                Debug.Log("found user");
                 status = bool.Parse( data["verification"].ToString());

                donecheckin = true;
            }
            ,
            (error) =>
            {

                if(error == "User not found")
                {
                    DOTween
         .Sequence().AppendCallback(() => {
             WindowController
                 .Instance
                 .ShowScreen(typeof(profilesetupcontroller), true);
         });
                }


            }

            );


     

    }

    IEnumerator openfindcircle()
    {
        while (true)
        {
            Debug.Log(donecheckin);
            if (donecheckin)
            {
                if (status)
                {
                    Debug.Log("status " + status);

                    WindowController
                         .Instance
                         .ShowScreen(typeof(findyourcircle_controller), true);

                }
                else
                {
                    lodingprofile.SetActive(false);
                    underverif.SetActive(true);
                }
            }
            yield return new WaitForSeconds(.1f);
        }
     
    }

    public class Factory : Factory<LoadingScreenView> { }
}
