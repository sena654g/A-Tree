using UnityEngine;
using System.Collections;

public class EscHintUI : MonoBehaviour
{
    public GameObject hintText;
    public float showDuration = 4f;
    public float fadeDuration = 1.5f; // フェードにかける時間

    private CanvasGroup canvasGroup;

    void Start()
    {
        canvasGroup = hintText.GetComponent<CanvasGroup>();
        if (canvasGroup == null)
        {
            canvasGroup = hintText.AddComponent<CanvasGroup>();
        }
        canvasGroup.alpha = 1f;

        Invoke(nameof(StartFadeOut), showDuration);
    }

    void StartFadeOut()
    {
        StartCoroutine(FadeOut());
    }

    IEnumerator FadeOut()
    {
        float elapsed = 0f;
        float startAlpha = canvasGroup.alpha;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(startAlpha, 0f, elapsed / fadeDuration);
            yield return null;
        }

        canvasGroup.alpha = 0f;
        hintText.SetActive(false);
    }
}