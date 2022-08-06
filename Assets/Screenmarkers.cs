using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Screenmarkers : MonoBehaviour
{
    public GameObject screen;
    public int numberofscreens;
    public GameObject startmarker;
    public float gap;
    public List<GameObject> markers = new List<GameObject>();
    public float posthresh;
    RectTransform screenpos;
    float screenstart;
    public Color dark;
    public Color lite;
    public float pos = 2;
    public GameObject disabledonlast;
    void Start()
    {
        numberofscreens = screen.transform.childCount;
        gap = startmarker.GetComponent<RectTransform>().sizeDelta.x;
        makemarkers();
        screenstart = screen.transform.position.x;
        posthresh = screen.GetComponentInChildren<RectTransform>().rect.width/(numberofscreens-4.65f);
        updatemarker();
    }

    public void makemarkers()
    {
        markers.Add(startmarker);

        for(int i=0 ; i< (numberofscreens - 1) ; i++)
        {
        markers.Add(  Instantiate(startmarker, this.transform));
            RectTransform curmaker = markers[i + 1].GetComponent<RectTransform>();
            RectTransform prevmaker = markers[i].GetComponent<RectTransform>();
            curmaker.anchoredPosition = new Vector2( prevmaker.anchoredPosition.x + gap, prevmaker.anchoredPosition.y );
        }
    }
    // Update is called once per frame
    public void updatemarker()
    {

        for (int i = 0; i < markers.Count; i++)
        {
            if (i == pos) markers[i].GetComponent<Image>().color = dark;
            else markers[i].GetComponent<Image>().color = lite;
        }


    }

    public void movemarkerup()
    {
        pos++;
        updatemarker();
    }

    public void movemarker2last()
    {
        float tmp = pos;
        pos = markers.Count-1;
        updatemarker();
        pos = tmp+1;
        disabledonlast.SetActive(false);
    }
    public void movemarkerdown()
    {
        pos--;
        updatemarker();
        disabledonlast.SetActive(true);
    }

   
   
}
