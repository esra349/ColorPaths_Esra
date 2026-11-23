using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ButtonSound : MonoBehaviour
{
    [SerializeField] private float pressScale = 0.9f;
    [SerializeField] private float duration = 0.08f;

    private Vector3 originalScale;

    private void Start()
    {
        originalScale = transform.localScale;
        GetComponent<Button>().onClick.AddListener(OnClick);
    }

    private void OnClick()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayClick();
        }

        StopAllCoroutines();
        StartCoroutine(PressAnimation());
    }

    private IEnumerator PressAnimation()
    {
        Vector3 pressedScale = originalScale * pressScale;

        float time = 0f;
        while (time < duration)
        {
            time += Time.unscaledDeltaTime;
            transform.localScale = Vector3.Lerp(originalScale, pressedScale, time / duration);
            yield return null;
        }

        time = 0f;
        while (time < duration)
        {
            time += Time.unscaledDeltaTime;
            transform.localScale = Vector3.Lerp(pressedScale, originalScale, time / duration);
            yield return null;
        }

        transform.localScale = originalScale;
    }
}