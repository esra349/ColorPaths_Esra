using UnityEngine;

public enum ShapeType
{
    Circle,
    Square,
    Triangle
}

public class MatchPoint : MonoBehaviour
{
    [SerializeField] private SpriteRenderer spriteRenderer;

    public ShapeType Shape { get; private set; }
    public Color PointColor { get; private set; }
    public Vector2Int GridPos { get; private set; }

    public void Setup(ShapeType shape, Color color, Vector2Int gridPos, Sprite sprite)
    {
        Shape = shape;
        PointColor = color;
        GridPos = gridPos;

        spriteRenderer.sprite = sprite;
        spriteRenderer.color = color;
    }

    public bool Matches(MatchPoint other)
    {
        if (other == null || other == this)
        {
            return false;
        }

        return other.Shape == Shape && other.PointColor == PointColor;
    }
}