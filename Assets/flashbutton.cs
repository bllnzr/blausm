using UnityEngine;
using UnityEngine.UI;

public class flashbutton : MonoBehaviour
{
    Color defaultcol;
    Image img;
    public float speed;
    public Color flashcolor;
    Color temp;
    void Start()
    {
        img = GetComponent<Image>();
        defaultcol = img.color;
    }

    private void FixedUpdate()
    {
        if (img.color == flashcolor) temp = defaultcol;
        if (img.color == defaultcol) temp = flashcolor;

        img.color = Color.Lerp(img.color, temp, Time.deltaTime * speed);

    }
}
