using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class scroll2center : MonoBehaviour
{
    public GameObject screencenter;

    public Vector3 initpos;

    public Vector3 pos2move;

    public bool called = false;
    private void Start()
    {
        initpos = transform.position;
        pos2move = initpos;
       
    }
    public void bring()
    {
        pos2move = screencenter.transform.position;
        called = true;
        
    }

    public void send()
    {

        pos2move = initpos;
        called = false;
    }

    private void FixedUpdate()
    {
        this.transform.position = Vector3.Lerp(this.transform.position, pos2move, Time.deltaTime * 5);
    }
}
