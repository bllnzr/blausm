using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using NativeGalleryNamespace;
using UnityEngine.UI;
public class resources_manager : MonoBehaviour
{


    Firebase_Provider firebase;

    private void Start()
    {
        firebase = GetComponentInParent<Firebase_Provider>();
    }

    public void addresources(string name, float rating , float details , string image_url , float lat , float lon  )
    {

        firebase.upoad_resourceedata(name , details.ToString() , rating , lat , lon , image_url , 
            
            () =>
            {

                MobileUtils.ShowNativeNotification("Resource added", "Resource addded successfully", "Ok");


             }
            ,

              (error) =>
              {
                  MobileUtils.ShowNativeNotification("Error uploading resource", "Error " + error , "Ok");
              }

            );
        
    }


    public InputField name_fiels;
    public InputField raint_field;
    public InputField details;
    
    public void getdata()
    {




    }

}
