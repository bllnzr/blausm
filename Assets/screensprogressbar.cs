using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class screensprogressbar : MonoBehaviour
{
   public GameObject[] sccreens;

    Slider prog_bar;

    private void Start()
    {
        prog_bar = GetComponent<Slider>();

        prog_bar.maxValue = sccreens.Length;
        prog_bar.value = 0;
    }

    public void  updateprogress()
    {
        int ind = 0;
          foreach(var screen in sccreens)
        {
            scroll2center pos = screen.GetComponent<scroll2center>();

            if( pos.called )
            {
                prog_bar.value = ind + 1;

            }

            ind++;
        }

    }
}
