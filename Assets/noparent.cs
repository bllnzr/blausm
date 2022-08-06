using UnityEngine;

public class noparent : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        UtilitiesController parent = GetComponentInParent<UtilitiesController>();
        gameObject.transform.parent = parent.transform;
        transform.SetAsLastSibling();
    }


}
