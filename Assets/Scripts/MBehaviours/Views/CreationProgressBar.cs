using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class CreationProgressBar : MonoBehaviour
{

    [SerializeField]
    protected List<CanvasGroup> _ProgressIcons = new List<CanvasGroup>();

    [SerializeField]
    protected List<GameObject> _Checkmarks = new List<GameObject>();

 

    [Inject]
    protected void Inject()
    {
        SetProgress(0);
    }

    public void SetProgress(int progress)
    {
        for (var i = 0; i < _ProgressIcons.Count; i++)
        {
            var icon = _ProgressIcons[i];

            if (i == progress)
            {
                icon.alpha = 1.0f;
            }
            else
            {
                icon.alpha = 0.5f;
            }
        }

        // Update check-marks status
     
    
    }

    int stype;
    public void SkipToScreen(int sType)
    {
        stype = sType;
        if (WindowController.Instance.CurrentlyVisibleScreenController.ToString() == "RecordScreenController")
        {
          
        }

        WindowController
            .Instance
            .ShowScreen(
                WindowController
                    .GetScreenType(
                        (WindowController.ScreenType)sType),
                        false);
    }

    private void onClosed()
    {
        WindowController
         .Instance
         .ShowScreen(
             WindowController
                 .GetScreenType(
                     (WindowController.ScreenType)stype),
                     false);

    }
    public class Factory : Factory<CreationProgressBar> { }
}
