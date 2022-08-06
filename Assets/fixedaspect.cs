using UnityEngine;

public class fixedaspect : MonoBehaviour
{

    float ratio = 0;
    public RectTransform property;
    public bool inable;
    private void Start()
    {
        inable = true;
        property = GetComponent<RectTransform>();
        fixaspect();
    }
    public void fixaspect()
    {
        ratio = property.sizeDelta.y / property.sizeDelta.x;
    }

    private void FixedUpdate()
    {
        if (inable)
        {
            var size = property.sizeDelta;

            size.y = size.x * ratio;


            property.sizeDelta = size;
        }
    }
}
