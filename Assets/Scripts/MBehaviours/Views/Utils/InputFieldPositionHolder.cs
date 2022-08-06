using Mopsicus.Plugins;
using UnityEngine;
public class InputFieldPositionHolder : MonoBehaviour
{
    public float OrigPosY => savedY;

    public float anchPosY;

    public float savedY;

    public float TmpVal;

    private float Wait = 0.5f;

    public MobileInputField ActivateNext;

    public MobileInputField Unfocus;

    public GameObject textobject;
    protected void Update()
    {
        if (Wait > 0)
        {
            Wait -= Time.deltaTime;
            return;
        }

        if (Wait < -1000) return;

        TmpVal = transform.position.y;

        Wait = -6666666;
    }

    public void ActivateNextField()
    {
        if (ActivateNext != null)
        {
            ActivateNext.SetFocus(true);
        }
    }

    public void UnfocusField()
    {
        if (Unfocus != null)
        {
            Unfocus.SetFocus(false);
        }
    }


}
