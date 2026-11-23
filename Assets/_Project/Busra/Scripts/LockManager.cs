using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class LockData
{
    public int row;
    public int col;
    public ShapeType keyShape;
    public ColorType keyColor;
}

public class LockManager : MonoBehaviour
{
    [SerializeField] private GridManager grid;
    [SerializeField] private GameObject lockedCellPrefab;
    [SerializeField] private List<LockData> locks = new List<LockData>();

    private readonly Dictionary<Vector2Int, LockData> lockMap = new Dictionary<Vector2Int, LockData>();
    private readonly Dictionary<Vector2Int, GameObject> lockVisuals = new Dictionary<Vector2Int, GameObject>();
    private readonly HashSet<Vector2Int> unlocked = new HashSet<Vector2Int>();

    private void Start()
    {
        foreach (LockData data in locks)
        {
            Vector2Int pos = new Vector2Int(data.col, data.row);
            GameObject visual = Instantiate(lockedCellPrefab, grid.GridToWorld(pos), Quaternion.identity, transform);
            visual.name = $"Lock_{data.row}_{data.col}";

            lockMap[pos] = data;
            lockVisuals[pos] = visual;
        }
    }

    public bool IsLocked(Vector2Int pos)
    {
        return lockMap.ContainsKey(pos) && !unlocked.Contains(pos);
    }

    public List<Vector2Int> Refresh(List<MatchPoint> connectedStarts)
    {
        List<Vector2Int> relocked = new List<Vector2Int>();

        foreach (KeyValuePair<Vector2Int, LockData> pair in lockMap)
        {
            LockData data = pair.Value;
            Color keyColor = LevelSpawner.GetColor(data.keyColor);

            bool keyConnected = connectedStarts.Exists(p => p.Shape == data.keyShape && p.PointColor == keyColor);
            bool wasUnlocked = unlocked.Contains(pair.Key);

            if (keyConnected && !wasUnlocked)
            {
                unlocked.Add(pair.Key);
                lockVisuals[pair.Key].SetActive(false);
                Debug.Log("Kilit açıldı!");
            }
            else if (!keyConnected && wasUnlocked)
            {
                unlocked.Remove(pair.Key);
                lockVisuals[pair.Key].SetActive(true);
                relocked.Add(pair.Key);
                Debug.Log("Kilit tekrar kapandı!");
            }
        }

        return relocked;
    }
}