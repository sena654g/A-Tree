using UnityEngine;
using UnityEngine.Rendering.Universal;

public class FootprintFade : MonoBehaviour
{
    public float lifetime = 5f;
    public float fadeOutDuration = 1f;

    private DecalProjector decal;
    private float timer = 0f;
    private float startFadeAmount;

    void Start()
    {
        decal = GetComponent<DecalProjector>();
        if (decal != null)
        {
            startFadeAmount = decal.fadeFactor;
        }
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= lifetime - fadeOutDuration)
        {
            float fadeProgress = (timer - (lifetime - fadeOutDuration)) / fadeOutDuration;
            if (decal != null)
            {
                decal.fadeFactor = Mathf.Lerp(startFadeAmount, 0f, fadeProgress);
            }
        }

        if (timer >= lifetime)
        {
            Destroy(gameObject);
        }
    }
}