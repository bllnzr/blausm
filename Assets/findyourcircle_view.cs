using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Zenject;
using Firebase;
using PolyAndCode.UI;

public class findyourcircle_view : MonoBehaviour, IRecyclableScrollRectDataSource
{
    Firebase_Provider firebase;

    [SerializeField]
    RecyclableScrollRect _recyclableScrollRect;

    public RectTransform outercircle;
    public GameObject democircle;

    public GameObject loding;
    public Text lodingtext;
    private List<string> _idList = new List<string>();
    void Start()
    {

        firebase = GetComponentInParent<Firebase_Provider>();

        Debug.Log("distamce is " + getdistancebetwin(28.618340f, 77.078447f, 28.625379f, 77.067175f));

        StartCoroutine(getlocation());

        GetComponentInParent<common_assests>().inable_bottombar(true);

        loding.SetActive(true);

# if UNITY_EDITOR
        test();
#endif
    }

    void test()
    {
        _idList.Add("D5WTMlz1pYOfJX7IftFkCyF27Qz1");

        _recyclableScrollRect.DataSource = this;
    }

    public void addcircle(float lat , float lon , string id)
    {
     GameObject circ =   Instantiate(democircle, plot(lat, lon),transform.rotation,outercircle);
        circ.SetActive(true);
        circ.GetComponent<RectTransform>().anchoredPosition = new Vector2(plot(lat, lon).x, plot(lat, lon).y);
        
        circ.GetComponent<profilecircle>().firebase = firebase;
        circ.GetComponent<profilecircle>().setup(id);
    }
    public Vector3 plot(float lat , float lon)
    {
        var maxboundx = outercircle.rect.xMax;
        var minboundx = outercircle.rect.xMin;

        Debug.Log("maxboundx " + maxboundx);
        Debug.Log("minboundx" + minboundx);
        var maxboundy = outercircle.rect.yMax;
        var minboundy = outercircle.rect.yMin;

    

        float xdiff = maxboundx - minboundx;
        float ydiff = maxboundy - minboundy;
        float latdiff = maxlat - minlat;
        float londiff = maxlon - minlon;

        
        float plotfactorx = xdiff / latdiff;
        float plotfactory = ydiff / londiff;

        Debug.Log("calc factors " + " xdiff= " + xdiff + " ydiff= " + ydiff + " latdiff " + latdiff + " londiff " + londiff + " plotfatorx " + plotfactorx + " plotfactory= " + plotfactory);

        Debug.Log("lat " + ( (plotfactorx * (maxlat - lat)) + minboundx ) + " lon " + ((plotfactory * (maxlon - lon)) + minboundy) );

        return new Vector3( ((plotfactorx * (maxlat - lat)) + minboundx)  , ((plotfactory * (maxlon - lon))+minboundy) , transform.position.z);

    }

   public  float maxlat;
   public float minlat;
   public float maxlon;
   public float minlon;
    public float currentlat;
    public float currentlon;
    public void  setmaxlat()
    {
      
     currentlat =   Input.location.lastData.latitude;
        currentlon = Input.location.lastData.longitude;
#if UNITY_EDITOR

        currentlat = 40.123f;
        currentlon = 122.123f;

#endif
        maxlat = currentlat;
         maxlon = currentlon;

        Debug.Log("init distance " + getdistancebetwin(currentlat, currentlon, maxlat, currentlon));

        while (getdistancebetwin( currentlat , currentlon , maxlat , currentlon)<1.25f)
        {
            maxlat = maxlat + .001f;
        }

        minlat = (2*currentlat) - maxlat ;
        

        while (getdistancebetwin(currentlat, currentlon, currentlat , maxlon) < 1.25f)
        {
            maxlon = maxlon + .001f;
        }

        minlon = (2 * currentlon) - maxlon;

        Debug.Log("Calculated alt values are " + " maxlat= " + maxlat + " minlat= " + minlat + " maxlon= " + maxlon + " minlon= " + minlon);

    }
    public void updatelocation(float lat , float lon)
    {

        firebase.upoad_location(lat, lon ,
            
            () => { Debug.Log("Location data is on cloud"); }, (error) => { Debug.Log("Error uploading loc data " + error); });




    }

    public int GetItemCount()
    {
        return _idList.Count;
    }

    /// <summary>
    /// Data source method. Called for a cell every time it is recycled.
    /// Implement this method to do the necessary cell configuration.
    /// </summary>
    public void SetCell(ICell cell, int index)
    {
        //Casting to the implemented Cell
        var item = cell as profilecell;
        item.ConfigureCell(_idList[index], index , firebase);
        Debug.Log( "added id " + _idList[index].ToString());

    }

    public List< string > plotlocations()
    {

        var locationdata = new List<string>();
       
        firebase
       .getlocations
       ( 
          (data) =>
          {

              foreach(var prof in data)
              {
                  var lat = prof.Value["latitude"];

                  var lon = prof.Value["longitude"];

                float distance =   getdistance( float.Parse( lat.ToString()) , float.Parse(lon.ToString()));

              

                  if (distance <= 1.25&& prof.Key!= firebase.auth.CurrentUser.UserId)
                  {
                      locationdata.Add(prof.Key);
                      

                      addcircle(float.Parse(lat.ToString()), float.Parse(lon.ToString()),prof.Key);



                  }
                  _idList = locationdata;

                  _recyclableScrollRect.DataSource = this;


              }


          }
           
           
           
       );

        loding.SetActive(false);
        return locationdata;


    }

    public float getdistance(float lat , float lon)
    {

        

        var radlat1 = Mathf.PI * lat / 180;
        var radlat2 = Mathf.PI * Input.location.lastData.latitude / 180;

        var theta = lon - Input.location.lastData.longitude;

        var radtheta = Mathf.PI * theta / 180;
        var dist = Mathf.Sin(radlat1) * Mathf.Sin(radlat2) + Mathf.Cos(radlat1) * Mathf.Cos(radlat2) * Mathf.Cos(radtheta);

        dist = Mathf.Acos(dist);

        dist = dist * 180 / Mathf.PI;
        dist = dist * 60 * 1.1515f;

        return dist;

    }

    public float getdistancebetwin(float lat, float lon , float lat1 , float lon1)
    {



        var radlat1 = Mathf.PI * lat / 180;
        var radlat2 = Mathf.PI * lat1 / 180;

        var theta = lon - lon1;

        var radtheta = Mathf.PI * theta / 180;
        var dist = Mathf.Sin(radlat1) * Mathf.Sin(radlat2) + Mathf.Cos(radlat1) * Mathf.Cos(radlat2) * Mathf.Cos(radtheta);

        dist = Mathf.Acos(dist);

        dist = dist * 180 / Mathf.PI;
        dist = dist * 60 * 1.1515f;

        return dist;

    }
    IEnumerator getlocation()
    {

#if UNITY_EDITOR

        setmaxlat();
       
        yield return null;

#endif
        lodingtext.text = "determinig your location";
        Input.location.Start(500f,500f);
        
        
        int Maxwait = 5;

      //  yield return new WaitForSeconds(10);

        while (Input.location.status != LocationServiceStatus.Running && Maxwait > 0)
        {
            yield return new WaitForSeconds(1);
            Maxwait--;
            
        }
        Debug.Log("Location status " + Input.location.status);

        if (Maxwait<1)
        {
            lodingtext.text = "Failed to initialize location services please try again" ;
           
        }

        if(Input.location.status == LocationServiceStatus.Failed)
        {
            lodingtext.text =  "Failed to determine your location" ;
            yield break;
        }
        else
        {
            lodingtext.text = "finding users near you";
            updatelocation(Input.location.lastData.latitude, Input.location.lastData.longitude);
            setmaxlat();
            plotlocations();
            Input.location.Stop();
            yield return null;
            StopCoroutine(getlocation());
        }
       
    }

   
    public class Factory : Factory<findyourcircle_view> { }

}
