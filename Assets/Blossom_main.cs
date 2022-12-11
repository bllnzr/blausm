using UnityEngine;
using Zenject;
using System;
using BayatGames.SaveGameFree;









public class Blossom_main : MonoBehaviour
{
    [Inject]
    public IDataProvider Provider;

    public Firebase_Provider firebase;
    void Start()
    {
#if UNITY_EDITOR

#endif
        // introScreenController
        Debug.Log("entering main loop");
        Application.targetFrameRate = 60;
                    WindowController
                          .Instance
                          .ShowScreen(typeof(introScreenController), true);
                
       
    }

    public void open_chat()
    {
        Application.targetFrameRate = 60;
        WindowController
              .Instance
              .ShowScreen(typeof(chat_controller), true);
    }

    public void open_circle()
    {
        Application.targetFrameRate = 60;
        WindowController
              .Instance
              .ShowScreen(typeof(findyourcircle_controller), true);
    }


    void Update()
    {

    }
}
