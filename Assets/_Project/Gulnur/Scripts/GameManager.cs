using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("Bağlantılar")]
    [SerializeField] private PathController pathController;
    [SerializeField] private LevelSpawner levelSpawner;
    [SerializeField] private GameUI gameUI;
    [SerializeField] private TMP_Text moveText;
    [SerializeField] private TMP_Text levelText;

    [Header("Bölüm Ayarları")]
    [SerializeField] private int levelNumber = 1;
    [SerializeField] private int moveLimit = 5;
    [SerializeField] private bool isLastLevel = false;

    [Header("Kaybetme")]
    [SerializeField] private GameObject losePanel;

    
    [Header("Oyun Sonu (sadece son bölümde)")]
    [SerializeField] private TMP_Text winTitleText;
    [SerializeField] private TMP_Text nextButtonText;

    private int moveCount;
    private bool levelEnded;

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
        levelEnded = false;

        levelText.text = $"Bölüm {levelNumber}";
        UpdateMoveText();

        if (losePanel != null)
        {
            losePanel.SetActive(false);
        }
    }

    private void HandleMoveMade()
    {
        if (levelEnded) return;

        moveCount++;
        UpdateMoveText();
    }

    private void HandleConnectionsChanged(int connectedCount)
    {
        if (levelEnded) return;

        if (connectedCount >= levelSpawner.PairCount)
        {
            WinLevel();
        }
        else if (moveCount >= moveLimit)
        {
            LoseLevel();
        }
    }

    private void WinLevel()
    {
        EndLevel();
        Debug.Log($"Bölüm {levelNumber} kazanıldı! Hamle: {moveCount}/{moveLimit}");

        if (isLastLevel)
        {
            if (winTitleText != null) winTitleText.text = "Oyunu Bitirdin!";
            if (nextButtonText != null) nextButtonText.text = "Ana Menü";
        }

        gameUI.ShowWinPanel();
    }

    private void LoseLevel()
    {
        EndLevel();
        Debug.Log($"Bölüm {levelNumber} kaybedildi! Hamle hakkı bitti.");

        if (losePanel != null)
        {
            losePanel.SetActive(true);
        }
        else
        {
            moveText.text = "Hamle hakkın bitti!";
        }
    }

    private void EndLevel()
    {
        levelEnded = true;
        pathController.enabled = false;
    }

    public void LoadNextLevel()
    {
        if (isLastLevel)
        {
            SceneManager.LoadScene("MainMenu");
            return;
        }

        int nextIndex = SceneManager.GetActiveScene().buildIndex + 1;
        SceneManager.LoadScene(nextIndex);
    }

    private void UpdateMoveText()
    {
        moveText.text = $"Hamle: {moveCount}/{moveLimit}";
    }
}