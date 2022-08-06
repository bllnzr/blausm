using UnityEngine;

public class DebugDisplayer : MonoBehaviour
{

    [SerializeField]
    protected GameObject _Marker;

    // Update is called once per frame
    void Update()
    {
        if (BuildConfig.Instance.Version == BuildConfig.Instance.DebugDefVersion &&
            BuildConfig.Instance.Server == BuildConfig.Instance.DebugDefServer)
        {
            _Marker.gameObject.SetActive(true);
            transform.SetAsLastSibling();
        }
        else
        {
            _Marker.gameObject.SetActive(false);
        }
    }
}
