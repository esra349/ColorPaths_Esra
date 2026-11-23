using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameUI : MonoBehaviour
{
    [SerializeField] private GameObject winPanel;
    [SerializeField] private float openDuration = 0.6f;

    private void Start()
    {
        if (winPanel != null)
        {
            winPanel.SetActive(false);
        }
    }

    public void GoToMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    [ContextMenu("Test: Tebrikler panelini aç")]
    public void ShowWinPanel()
    {
        winPanel.SetActive(true);

        Transform box = winPanel.transform.Find("WinBox");
        if (box != null)
        {
            StopAllCoroutines();
            StartCoroutine(PopUp(box));
        }
    }

    public void NextLevel()
    {
        Debug.Log("Sonraki bölüme geçiliyor...");
        winPanel.SetActive(false);
    }

    private IEnumerator PopUp(Transform box)
    {
        float time = 0f;
        box.localScale = Vector3.zero;

        while (time < openDuration)
        {
            time += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(time / openDuration);
            float scale = EaseOutBack(t);
            box.localScale = new Vector3(scale, scale, 1f);
            yield return null;
        }

        box.localScale = Vector3.one;
    }

    private float EaseOutBack(float t)
    {
        const float c1 = 1.70158f;
        const float c3 = c1 + 1f;
        return 1f + c3 * Mathf.Pow(t - 1f, 3f) + c1 * Mathf.Pow(t - 1f, 2f);
    }
}