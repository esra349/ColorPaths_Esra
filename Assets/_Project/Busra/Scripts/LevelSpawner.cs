using System.Collections.Generic;
using UnityEngine;

public enum ColorType
{
    Red,
    Blue,
    Yellow,
    Green,
    Purple
}

[System.Serializable]
public class PointData
{
    public int row;
    public int col;
    public ShapeType shape;
    public ColorType color;
}

public class LevelSpawner : MonoBehaviour
{
    [SerializeField] private GridManager grid;
    [SerializeField] private MatchPoint matchPointPrefab;
    [SerializeField] private Sprite circleSprite;
    [SerializeField] private Sprite squareSprite;
    [SerializeField] private Sprite triangleSprite;
    [SerializeField] private List<PointData> points = new List<PointData>();

    private readonly Dictionary<Vector2Int, MatchPoint> spawnedPoints = new Dictionary<Vector2Int, MatchPoint>();

    private void Start()
    {
        SpawnPoints();
    }

    private void SpawnPoints()
    {
        foreach (PointData data in points)
        {
            Vector2Int gridPos = new Vector2Int(data.col, data.row);
            Vector3 worldPos = grid.GridToWorld(gridPos);

            MatchPoint point = Instantiate(matchPointPrefab, worldPos, Quaternion.identity, transform);
            point.Setup(data.shape, GetColor(data.color), gridPos, GetSprite(data.shape));
            point.name = $"{data.color}_{data.shape}_{data.row}_{data.col}";

            spawnedPoints[gridPos] = point;
        }
    }

    public MatchPoint GetPointAt(Vector2Int gridPos)
    {
        spawnedPoints.TryGetValue(gridPos, out MatchPoint point);
        return point;
    }

    public int PairCount => points.Count / 2;

    private Sprite GetSprite(ShapeType shape)
    {
        switch (shape)
        {
            case ShapeType.Square: return squareSprite;
            case ShapeType.Triangle: return triangleSprite;
            default: return circleSprite;
        }
    }

    public static Color GetColor(ColorType color)
    {
        switch (color)
        {
            case ColorType.Red: return new Color32(226, 75, 74, 255);
            case ColorType.Blue: return new Color32(55, 138, 221, 255);
            case ColorType.Yellow: return new Color32(239, 159, 39, 255);
            case ColorType.Green: return new Color32(29, 158, 117, 255);
            default: return new Color32(127, 119, 221, 255);
        }
    }
}