using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class common_assests : MonoBehaviour
{
    public GameObject bottombar;

    private void Start()
    {
        bottombar.SetActive(false);
    }
    public void inable_bottombar(bool val)
    {

        bottombar.SetActive(val);
        bottombar.transform.SetAsLastSibling();

    }

}
