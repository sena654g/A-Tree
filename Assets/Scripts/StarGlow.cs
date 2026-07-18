using UnityEngine;
using System.Collections;

public class StarGlow : MonoBehaviour
{
    [Header("éQè∆")]
    public TreeInteractToggle interactToggle; // èÛë‘ÇéÛÇØéÊÇÈå≥

    [Header("î≠åıê›íË")]
    public Renderer starRenderer;
    public Color emissionColor = Color.white;
    public float maxEmissionIntensity = 3f;
    public float fadeDuration = 1f;

    private Material starMaterial;
    private bool lastState = false;
    private Coroutine fadeCoroutine;

    void Start()
    {
        if (starRenderer != null)
        {
            starMaterial = starRenderer.material;
            starMaterial.DisableKeyword("_EMISSION");
            starMaterial.SetColor("_EmissionColor", Color.black);
        }
    }

    void Update()
    {
        if (interactToggle == null) return;

        bool currentState = interactToggle.IsEffectEnabled;

        if (currentState != lastState)
        {
            lastState = currentState;
            StartFade(currentState ? maxEmissionIntensity : 0f);
        }
    }

    void StartFade(float targetIntensity)
    {
        if (fadeCoroutine != null) StopCoroutine(fadeCoroutine);
        fadeCoroutine = StartCoroutine(FadeEmission(targetIntensity));
    }

    IEnumerator FadeEmission(float targetIntensity)
    {
        if (starMaterial == null) yield break;

        starMaterial.EnableKeyword("_EMISSION");
        Color startColor = starMaterial.GetColor("_EmissionColor");
        float startIntensity = startColor.maxColorComponent;

        float t = 0f;
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            float currentIntensity = Mathf.Lerp(startIntensity, targetIntensity, t / fadeDuration);
            starMaterial.SetColor("_EmissionColor", emissionColor * currentIntensity);
            yield return null;
        }

        starMaterial.SetColor("_EmissionColor", emissionColor * targetIntensity);

        if (targetIntensity <= 0f)
        {
            starMaterial.DisableKeyword("_EMISSION");
        }
    }
}