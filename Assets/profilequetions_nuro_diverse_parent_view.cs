using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class profilequetions_nuro_diverse_parent_view : MonoBehaviour
{


    public formdataplug[] forms;

    Firebase_Provider firebase;

    void Start()
    {

        firebase = GetComponentInParent<Firebase_Provider>();

    }

    public void prevscreen()
    {
        Application.targetFrameRate = 60;
        WindowController
              .Instance
              .ShowScreen(typeof(profilesetupcontroller), true);
    }


    public Dictionary<string, object> getdata()
    {
        Dictionary<string, object> obj = new Dictionary<string, object>();

        Debug.Log("getting data");

        foreach (var form in forms)
        {

            if (form.question == formdataplug.Type1Question.image_vidio_upload)
            {
                int img = 0;
                foreach (var val in form.images_names)
                {
                    obj.Add("image" + img.ToString(), val);
                    img++;
                }
                int vid = 0;
                foreach (var val in form.vids_names)
                {
                    obj.Add("video" + vid.ToString(), val);
                    vid++;
                }
            }
            else
            {
                obj.Add(form.getdata().Key, form.getdata().Value);
                Debug.Log("got data " + form.getdata().Key + " is " + form.getdata().Value);
            }


        }
        obj.Add("verification", false);
        obj.Add("Type", "neurodiverse parent");

        return obj;
    }


    public void upload_profile()
    {

        firebase.upload_userprofile_nuroparent(getdata(), () =>
        {
            MobileUtils.ShowNativeNotification("Profile created", "Your profile is created please wait for verification", "ok");
        },
        (fail) =>
        {
            MobileUtils.ShowNativeNotification("Error while creating profile", fail, "ok");
        });
    }

    public class Factory : Factory<profilequetions_nuro_diverse_parent_view> { }



}
