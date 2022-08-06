using UnityEngine;

public class makelastchild : MonoBehaviour
{
    // Start is called before the first frame update
    protected void FixedUpdate()
    {

        transform.SetAsLastSibling();
    }
}
