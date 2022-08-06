using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class move_UI : MonoBehaviour
{
    RectTransform panel;
    void Start()
    {
        panel = GetComponent<RectTransform>();
    }

   public void move_X(float val)
    {
        panel.position = new Vector3(panel.position.x + val, panel.position.y, panel.position.z);
    }


}
