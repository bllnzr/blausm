using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;

public class Resource_formdataplug : MonoBehaviour
{
    public enum Resource_Questions
    {
        name,
       type,
       adress,
       openhours
    }

    public Resource_Questions question;

    public InputField field;
    public Dropdown dropdown;
    public string dropdownoption;
    private void Start()
    {
        dropdownoption = null;
      
        if (question == Resource_Questions.type) initdropdown();
        
        

    }

    public void initdropdown()
    {

        dropdown.ClearOptions();
        List<string> interests = new List<string>()
       {
         "Singing"
       };
        dropdown.AddOptions(interests);



    }

    public void dropdownval(int val)
    {
        
        dropdownoption = dropdown.options.GetByIndexModulo(val).text;

    }
}
