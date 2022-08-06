using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class multiselecter : MonoBehaviour
{
    public Text[] elements;
    public GameObject[] screens;

    private void Start()
    {
        elementselected(0);
    }
    public void elementselected(int index)
    {
        int i = 0;
        foreach( var el in elements )
        {
            if (i == index)
            {
                el.fontStyle = FontStyle.Bold;
                screens[i].SetActive(true);
            }
            else
            {
                el.fontStyle = FontStyle.Normal;
                screens[i].SetActive(false);
            }
            i++;
        }
    }

     
}
