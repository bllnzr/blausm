using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class changeview : MonoBehaviour
{
    public GameObject view1;
    public GameObject view2;
   public void toggle()
    {
        view1.SetActive(!view1.activeSelf);
        view2.SetActive(!view1.activeSelf);
    }
}
