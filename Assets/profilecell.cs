using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using PolyAndCode.UI;
using UnityEngine.UI;
public class profilecell : MonoBehaviour , ICell
{
    public Text nameLabel;
    public Text relation;
    public Text distance;
    public RawImage profileimage;
    //Model
    private ContactInfo _contactInfo;
    private int _cellIndex;

    public Firebase_Provider firebase;

    string desig_id;
    private void Start()
    {
        //Can also be done in the inspector
        GetComponent<Button>().onClick.AddListener(ButtonListener);
    }

    //This is called from the SetCell method in DataSource
    public void ConfigureCell(string id, int cellIndex, Firebase_Provider provider)
    {
        _cellIndex = cellIndex;

        firebase = provider;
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

                 MobileUtils.ShowNativeNotification("Error loding profile", "Cant load profile image", "ok");

             }
            );
        firebase.getotheruserdata(id,

            (data) =>
            {

                nameLabel.text = data["name"].ToString();

                if (data.ContainsKey("child_name"))
                {

                    if (data["gender"].ToString() == "male")
                    {
                        nameLabel.text = nameLabel.text + " ,Dad of " + data["child_name"].ToString();
                    }
                    else
                    {
                        nameLabel.text = nameLabel.text +  " ,Mom of " + data["child_name"].ToString();
                    }

                    var birthday = System.DateTime.Parse(data["child_birthday"].ToString());
                    int cal_age = System.DateTime.Now.Year - birthday.Year;
                    distance.text = cal_age + " yrs ";

                }
                else
                {
                  
                    var birthday = System.DateTime.Parse(data["birthday"].ToString());
                    int cal_age = System.DateTime.Now.Year - birthday.Year;
                    distance.text = cal_age + " yrs ";
                }

               // interests.text = data["intrests"].ToString();


            }
            ,
            (error) =>
            {
                Debug.Log("error  getting user data with uid " + id);
            }




            );

    }


    private void ButtonListener()
    {
        Debug.Log("Index : " + _cellIndex + ", Name : " + _contactInfo.Name + ", Gender : " + _contactInfo.Gender);
    }
}
