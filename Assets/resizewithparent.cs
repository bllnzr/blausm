using UnityEngine;

public class resizewithparent : MonoBehaviour
{
    public RectTransform parent;
    public RectTransform child;
    Vector2 oldsize;
    public float resizefactor;
    private void Start()
    {
        oldsize = parent.sizeDelta;
    }
    // Update is called once per frame
    void Update()
    {
        if (parent.sizeDelta != oldsize)
        {
            child.sizeDelta = new Vector2(child.sizeDelta.x + (parent.sizeDelta.x - oldsize.x) * resizefactor, child.sizeDelta.y + (parent.sizeDelta.y - oldsize.y) * resizefactor);
            oldsize = parent.sizeDelta;

        }

    }
}
