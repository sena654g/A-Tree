using UnityEngine;
using System.Collections;
public class TreeGlowController : MonoBehaviour
{
    [Header("音")]
    public AudioSource audioSource;
    public AudioClip[] pianoNotes;
    public float minInterval = 2f;
    public float maxInterval = 6f;
    public float Line = 0.4f; // リリースのイージングカーブの強さ
    [Range(0f, 1f)] public float doubleNoteChance = 0.15f; // 2音同時に鳴る確率

    [Header("光")]
    public Light treeLight;
    public Transform treeRoot;
    public string emissionColorProperty = "_EmissionColor";
    public Color baseEmissionColor = Color.white;
    public float maxLightIntensity = 8f;
    public float emissionIntensity = 6f;
    public float attackTime = 0.05f;
    public float releaseTime = 2.5f;
    private Material[] treeMaterialInstances;

    void Start()
    {
        Renderer[] renderers = treeRoot.GetComponentsInChildren<Renderer>();
        treeMaterialInstances = new Material[renderers.Length];
        for (int i = 0; i < renderers.Length; i++)
        {
            treeMaterialInstances[i] = renderers[i].material;
            treeMaterialInstances[i].EnableKeyword("_EMISSION");
        }
        treeLight.intensity = 0f;
        SetGlow(0f); 
        StartCoroutine(GlowLoop());
    }

    IEnumerator GlowLoop()
    {
        while (true)
        {
            float wait = Random.Range(minInterval, maxInterval);
            yield return new WaitForSeconds(wait);
            PlayRandomNote();
            yield return StartCoroutine(GlowPulse());
        }
    }

    void PlayRandomNote()
    {
        if (pianoNotes.Length == 0) return;

        int firstIndex = Random.Range(0, pianoNotes.Length);
        audioSource.PlayOneShot(pianoNotes[firstIndex]);

        // 低確率で、違う音をもう1つ重ねて鳴らす
        if (pianoNotes.Length > 1 && Random.value < doubleNoteChance)
        {
            int secondIndex;
            do
            {
                secondIndex = Random.Range(0, pianoNotes.Length);
            } while (secondIndex == firstIndex); // 同じ音は選ばない

            audioSource.PlayOneShot(pianoNotes[secondIndex]);
        }
    }

    IEnumerator GlowPulse()
    {
        float t = 0f;
        while (t < attackTime)
        {
            t += Time.deltaTime;
            SetGlow(t / attackTime);
            yield return null;
        }
        SetGlow(1f);
        t = 0f;
        while (t < releaseTime)
        {
            t += Time.deltaTime;
            float linear = t / releaseTime;
            float eased = 1f - Mathf.Pow(linear, Line);
            SetGlow(eased);
            yield return null;
        }
        SetGlow(0f);
    }

    void SetGlow(float normalized)
    {
        treeLight.intensity = normalized * maxLightIntensity;

        Color emission = baseEmissionColor * normalized * emissionIntensity;
        foreach (var mat in treeMaterialInstances)
        {
            mat.SetColor(emissionColorProperty, emission);
        }
    }
}