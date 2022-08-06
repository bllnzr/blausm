using UnityEngine;

public class MakeFirstChild : MonoBehaviour
{


    protected void Update()
    {
        if (transform.GetSiblingIndex() != 0)
            transform.SetSiblingIndex(0);
    }
}
