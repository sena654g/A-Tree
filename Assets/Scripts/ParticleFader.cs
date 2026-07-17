using UnityEngine;
using System.Collections;

public class ParticleFader : MonoBehaviour
{
    public void StartFade(float life, float fadeDuration)
    {
        StartCoroutine(FadeAndDestroy(life, fadeDuration));
    }

    IEnumerator FadeAndDestroy(float life, float fadeDuration)
    {
        float waitTime = Mathf.Max(0f, life - fadeDuration);
        yield return new WaitForSeconds(waitTime);

        Renderer renderer = GetComponent<Renderer>();
        if (renderer == null)
        {
            Destroy(gameObject);
            yield break;
        }

        Material mat = renderer.material;
        Color originalBaseColor = mat.GetColor("_BaseColor");
        Color originalEmissionColor = mat.GetColor("_EmissionColor");
        float t = 0f;

        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            float normalized = 1f - (t / fadeDuration); // 1¨0

            Color newBaseColor = originalBaseColor;
            newBaseColor.a = originalBaseColor.a * normalized;
            mat.SetColor("_BaseColor", newBaseColor);

            // Emission‚à–¾‚é‚³‚ð—Ž‚Æ‚·i‚±‚ê‚ªŒø‚¢‚Ä‚È‚¢‚Æ”­Œõ‚ªÁ‚¦‚È‚¢j
            mat.SetColor("_EmissionColor", originalEmissionColor * normalized);

            yield return null;
        }

        Destroy(gameObject);
    }
}