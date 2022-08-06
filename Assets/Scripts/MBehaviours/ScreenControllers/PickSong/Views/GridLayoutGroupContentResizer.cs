using UnityEngine;
using UnityEngine.UI;

public class GridLayoutGroupContentResizer : MonoBehaviour
{
    [SerializeField]
    protected int _ColumnCount;

    private RectTransform _RTransform;

    private GridLayoutGroup _LayoutGroup;

    private float lastSizeDelta = -1;

    public RectTransform RTransform
    {
        get
        {
            if (_RTransform == null)
                _RTransform = GetComponent<RectTransform>();

            return _RTransform;
        }
    }

    public GridLayoutGroup GridLayoutGroup
    {
        get
        {
            if (_LayoutGroup == null)
                _LayoutGroup = GetComponent<GridLayoutGroup>();

            return _LayoutGroup;
        }
    }

    protected void Update()
    {
        if (RTransform.rect.width != lastSizeDelta)
        {
            var sizeD = (float)RTransform.rect.width;

            GridLayoutGroup.cellSize = new Vector2(
                sizeD / _ColumnCount - GridLayoutGroup.spacing.x * 0.85f,
                GridLayoutGroup.cellSize.y);

            lastSizeDelta = sizeD;
        }
    }
}
