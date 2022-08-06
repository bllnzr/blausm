using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class profilecircle : MonoBehaviour
{
    public string desig_id;
    public RawImage profileimage;
    public Firebase_Provider firebase;
    public Text user_name;
    public Text relation;
    public Text age;
    public Text interests;

    public GameObject box;


    private void Start()
    {
      var trans =  GetComponent<RectTransform>();

        if(trans.position.x<0)
        {
            box.GetComponent<RectTransform>().position.Set(140,0,0);
        }
        else
        {
            box.GetComponent<RectTransform>().position.Set(-140, 0,0);
        }
    }
    public void setup(string id)
    {
        desig_id = id;

        firebase.get_userselfie(id,

            (path) =>
            {

                Texture2D texture = NativeCamera.LoadImageAtPath(path);
                profileimage.texture = texture;

            }
            ,

             (error) =>
             {

                 MobileUtils.ShowNativeNotification("Error loding profile", "Cant load profile image","ok");

             }
            );
        firebase.getotheruserdata(id,

            (data) =>
            {

               user_name.text = data["name"].ToString();

                if(data.ContainsKey("child_name"))
                {

                    if(data["gender"].ToString()== "male")
                    {
                        relation.text = "Dad of " + data["child_name"].ToString();
                    }
                    else
                    {
                        relation.text = "Mom of " + data["child_name"].ToString();
                    }

                    var birthday = System.DateTime.Parse(data["child_birthday"].ToString());
                    int cal_age = System.DateTime.Now.Year - birthday.Year;
                    age.text = cal_age + " yrs ";

                }
                else
                {
                    relation.text = "";
                    var birthday = System.DateTime.Parse(data["birthday"].ToString());
                    int cal_age = System.DateTime.Now.Year - birthday.Year;
                    age.text = cal_age + " yrs ";
                }

               interests.text = data["intrests"].ToString();
                

            }
            ,
            (error) =>
            {
                Debug.Log("error  getting user data with uid " + id);
            }




            );

    }
}
