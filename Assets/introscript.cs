using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class introscript : MonoBehaviour
{
    [SerializeField]
    public GameObject[] instructions;

    Transform defaultparent;
    public GameObject text;

    public void start()
    {
        defaultparent = instructions[0].transform.parent.transform.parent;
        bring2front(instructions[0].transform.parent);
        instructions[0].SetActive(true);
        i = 0;
        text.SetActive(false);

        StartCoroutine(payintro());
    }

    private void OnEnable()
    {
        start();
    }

   
    public void skip()
    {
        foreach(GameObject obj in instructions)
        {
            obj.SetActive(false);
        }
        PlayerPrefs.SetInt("instructions", 1);
        send2back(instructions[i].transform.parent);
        gameObject.SetActive(false);
       
    }

    int i = 0;
   public void nextinstruction()
    {

       

        if (i < instructions.Length - 1)
        {
            instructions[i].SetActive(false);
            send2back(instructions[i].transform.parent);
            i++;

            instructions[i].SetActive(true);
            defaultparent = instructions[i].transform.parent.parent;
            bring2front(instructions[i].transform.parent);
            StartCoroutine(payintro());
        }
        else
        {
           
            skip();
        }
        if (i >= 4 && i<=9) text.SetActive(true);
        else text.SetActive(false);

    }

   

     void bring2front(Transform obj)
    {
        obj.parent = transform;
    }

    void send2back(Transform obj)
    {
        obj.parent = defaultparent;
    }
    IEnumerator payintro()
    {


        
        yield return new WaitForSeconds(2);
        nextinstruction();
        
    }
}
