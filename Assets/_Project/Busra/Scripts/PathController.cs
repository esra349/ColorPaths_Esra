using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PathController : MonoBehaviour
{
    [SerializeField] private GridManager grid;
    [SerializeField] private LevelSpawner spawner;
    [SerializeField] private LockManager lockManager;
    [SerializeField] private Sprite pathSprite;
    [SerializeField] private float pathWidth = 0.3f;

    public event Action OnMoveMade;
    public event Action<int> OnConnectionsChanged;

    public int ConnectedCount => completedPaths.Count;

    private class PathData
    {
        public MatchPoint start;
        public List<Vector2Int> cells = new List<Vector2Int>();
        public GameObject visual;
    }

    private readonly List<PathData> completedPaths = new List<PathData>();
    private readonly Dictionary<Vector2Int, PathData> occupied = new Dictionary<Vector2Int, PathData>();
    private PathData current;

    private void Update()
    {
        Mouse mouse = Mouse.current;
        if (mouse == null) return;

        Vector2Int gridPos = GetMouseGridPos(mouse);

        if (mouse.leftButton.wasPressedThisFrame)
        {
            StartPath(gridPos);
        }
        else if (mouse.leftButton.isPressed && current != null)
        {
            ContinuePath(gridPos);
        }
        else if (mouse.leftButton.wasReleasedThisFrame && current != null)
        {
            CancelPath();
        }
    }

    private Vector2Int GetMouseGridPos(Mouse mouse)
    {
        Vector2 screenPos = mouse.position.ReadValue();
        Vector3 worldPos = Camera.main.ScreenToWorldPoint(screenPos);
        return grid.WorldToGrid(worldPos);
    }

    private void StartPath(Vector2Int pos)
    {
                if (!grid.IsInside(pos)) return;

        MatchPoint point = spawner.GetPointAt(pos);

        if (point == null)
        {
            if (occupied.TryGetValue(pos, out PathData clickedPath))
            {
                RemovePath(clickedPath);
            }
            return;
        }

        if (occupied.TryGetValue(pos, out PathData existing))
        {
            RemovePath(existing);
        }

        current = new PathData { start = point };
        current.cells.Add(pos);
        current.visual = new GameObject("Path");
        current.visual.transform.SetParent(transform);
        Redraw(current);
    }

    private void ContinuePath(Vector2Int pos)
    {
        Vector2Int last = current.cells[current.cells.Count - 1];
        if (pos == last || !grid.IsInside(pos)) return;

        int distance = Mathf.Abs(pos.x - last.x) + Mathf.Abs(pos.y - last.y);
        if (distance != 1) return;

        if (current.cells.Count >= 2 && pos == current.cells[current.cells.Count - 2])
        {
            current.cells.RemoveAt(current.cells.Count - 1);
            Redraw(current);
            return;
        }

        if (current.cells.Contains(pos) || occupied.ContainsKey(pos)) return;
        if (lockManager != null && lockManager.IsLocked(pos)) return;

        MatchPoint point = spawner.GetPointAt(pos);
        if (point != null)
        {
            if (!point.Matches(current.start)) return;

            current.cells.Add(pos);
            CompletePath();
            return;
        }

        current.cells.Add(pos);
        Redraw(current);
    }

    private void CompletePath()
    {
        Redraw(current);

        foreach (Vector2Int cell in current.cells)
        {
            occupied[cell] = current;
        }

        completedPaths.Add(current);
        current = null;

        RefreshLocks();

        Debug.Log($"Çift bağlandı! {completedPaths.Count}/{spawner.PairCount}");
        OnMoveMade?.Invoke();
        OnConnectionsChanged?.Invoke(completedPaths.Count);
    }

    private void CancelPath()
    {
        Destroy(current.visual);
        current = null;
    }

    private void RemovePath(PathData path)
    {
        if (!completedPaths.Contains(path)) return;

        foreach (Vector2Int cell in path.cells)
        {
            occupied.Remove(cell);
        }

        completedPaths.Remove(path);
        Destroy(path.visual);

        RefreshLocks();
        OnConnectionsChanged?.Invoke(completedPaths.Count);
    }

    public void UndoLastPath()
    {
        if (completedPaths.Count == 0) return;
        RemovePath(completedPaths[completedPaths.Count - 1]);
    }

    private void RefreshLocks()
    {
        if (lockManager == null) return;

        List<MatchPoint> starts = completedPaths.ConvertAll(p => p.start);
        List<Vector2Int> relocked = lockManager.Refresh(starts);

        foreach (Vector2Int cell in relocked)
        {
            if (occupied.TryGetValue(cell, out PathData blockedPath))
            {
                RemovePath(blockedPath);
            }
        }
    }

    private void Redraw(PathData path)
    {
        foreach (Transform child in path.visual.transform)
        {
            Destroy(child.gameObject);
        }

        Color color = path.start.PointColor;

        for (int i = 0; i < path.cells.Count; i++)
        {
            Vector3 current = grid.GridToWorld(path.cells[i]);
            CreatePiece(path.visual.transform, current, new Vector3(pathWidth, pathWidth, 1f), color);

            if (i > 0)
            {
                Vector3 previous = grid.GridToWorld(path.cells[i - 1]);
                bool horizontal = path.cells[i].y == path.cells[i - 1].y;
                Vector3 scale = horizontal ? new Vector3(1f, pathWidth, 1f) : new Vector3(pathWidth, 1f, 1f);
                CreatePiece(path.visual.transform, (current + previous) / 2f, scale, color);
            }
        }
    }

    private void CreatePiece(Transform parent, Vector3 position, Vector3 scale, Color color)
    {
        GameObject piece = new GameObject("Piece");
        piece.transform.SetParent(parent);
        piece.transform.position = position;
        piece.transform.localScale = scale;

        SpriteRenderer sr = piece.AddComponent<SpriteRenderer>();
        sr.sprite = pathSprite;
        sr.color = color;
        sr.sortingOrder = 1;
    }
}