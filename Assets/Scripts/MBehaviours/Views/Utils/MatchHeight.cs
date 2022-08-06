using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public class MatchHeight : MonoBehaviour
{
    public RectTransform _CopyFrom;

    private RectTransform _RTransform;

    protected void Awake()
    {
        _RTransform = GetComponent<RectTransform>();
    }

    public void Update()
    {
        _RTransform.sizeDelta =
            new Vector2(
                _RTransform.sizeDelta.x,
                _CopyFrom.rect.height);

    }
}
