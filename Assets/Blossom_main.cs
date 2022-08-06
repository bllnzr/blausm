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
        SaveGame.DeleteAll();
        Debug.Log("Deleting all saved daata");
#endif
        // introScreenController
        Application.targetFrameRate = 60;
                    WindowController
                          .Instance
                          .ShowScreen(typeof(introScreenController), true);
                
       
    }


    void Update()
    {

    }
}
