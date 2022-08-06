using UnityEngine;
using UnityEngine.EventSystems;
public class UI_elemet_rotate : MonoBehaviour, IPointerDownHandler, IDragHandler
{
    private Vector2 centerPoint;
    private float wheelAngle = 0f;
    private float wheelPrevAngle = 0f;
    public RectTransform wheelTR;

    public void OnPointerDown(PointerEventData eventData)
    {

        centerPoint = RectTransformUtility.WorldToScreenPoint(eventData.pressEventCamera, wheelTR.position);
        wheelPrevAngle = Vector2.Angle(Vector2.up, eventData.position - centerPoint);
    }

    public void OnDrag(PointerEventData eventData)
    {

        Vector2 pointerPos = eventData.position;

        float wheelNewAngle = Vector2.Angle(Vector2.up, pointerPos - centerPoint);


        if ((pointerPos - centerPoint).sqrMagnitude >= 400f)
        {
            if (pointerPos.x > centerPoint.x)
                wheelAngle += wheelNewAngle - wheelPrevAngle;
            else
                wheelAngle -= wheelNewAngle - wheelPrevAngle;
        }

        Debug.Log(wheelAngle);
        wheelTR.eulerAngles = new Vector3(0, 0, -wheelAngle);
        wheelPrevAngle = wheelNewAngle;
    }
}
