using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header("Bağlantılar")]
    [SerializeField] private PathController pathController;
    [SerializeField] private LevelSpawner levelSpawner;
    [SerializeField] private GameUI gameUI;
    [SerializeField] private TMP_Text moveText;

    private int moveCount;
    private bool levelCompleted;

    private void OnEnable()
    {
        pathController.OnMoveMade += HandleMoveMade;
        pathController.OnConnectionsChanged += HandleConnectionsChanged;
    }

    private void OnDisable()
    {
        pathController.OnMoveMade -= HandleMoveMade;
        pathController.OnConnectionsChanged -= HandleConnectionsChanged;
    }

    private void Start()
    {
        moveCount = 0;
        levelCompleted = false;
        UpdateMoveText();
    }

    private void HandleMoveMade()
    {
        if (levelCompleted) return;

        moveCount++;
        UpdateMoveText();
    }

    private void HandleConnectionsChanged(int connectedCount)
    {
        if (levelCompleted) return;

        if (connectedCount >= levelSpawner.PairCount)
        {
            levelCompleted = true;
            Debug.Log($"Bölüm tamamlandı! Toplam hamle: {moveCount}");
            gameUI.ShowWinPanel();
        }
    }

    private void UpdateMoveText()
    {
        moveText.text = $"Hamle: {moveCount}";
    }
}