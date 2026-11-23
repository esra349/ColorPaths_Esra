using UnityEngine;

public class GridManager : MonoBehaviour
{
    [SerializeField] private int width = 5;
    [SerializeField] private int height = 5;
    [SerializeField] private float cellSize = 1f;
    [SerializeField] private GameObject cellPrefab;

    private GameObject[,] cells;

    public int Width => width;
    public int Height => height;

    private void Awake()
    {
        CreateGrid();
    }

    private void CreateGrid()
    {
        cells = new GameObject[width, height];

        for (int col = 0; col < width; col++)
        {
            for (int row = 0; row < height; row++)
            {
                Vector3 position = GridToWorld(new Vector2Int(col, row));
                GameObject cell = Instantiate(cellPrefab, position, Quaternion.identity, transform);
                cell.name = $"Cell_{row}_{col}";
                cells[col, row] = cell;
            }
        }
    }

    public Vector3 GridToWorld(Vector2Int gridPos)
    {
        float offsetX = (width - 1) * cellSize / 2f;
        float offsetY = (height - 1) * cellSize / 2f;
        float x = gridPos.x * cellSize - offsetX;
        float y = offsetY - gridPos.y * cellSize;
        return new Vector3(x, y, 0f);
    }

    public Vector2Int WorldToGrid(Vector3 worldPos)
    {
        float offsetX = (width - 1) * cellSize / 2f;
        float offsetY = (height - 1) * cellSize / 2f;
        int col = Mathf.RoundToInt((worldPos.x + offsetX) / cellSize);
        int row = Mathf.RoundToInt((offsetY - worldPos.y) / cellSize);
        return new Vector2Int(col, row);
    }

    public bool IsInside(Vector2Int gridPos)
    {
        return gridPos.x >= 0 && gridPos.x < width && gridPos.y >= 0 && gridPos.y < height;
    }
}