using UnityEngine;
using System.Collections;

public class TreeInteractToggle : MonoBehaviour
{
    [Header("参照")]
    public Transform player;
    public Transform treeCenter;
    public TreeProximityParticles particleScript;
    public CanvasGroup interactPromptCanvasGroup;

    [Header("神秘的な音")]
    public AudioSource mysticalAudioSource;
    public float fadeInDuration = 1.5f;
    public float fadeOutDuration = 1.5f;
    public float targetVolume = 0.5f;

    [Header("Eキー押した瞬間の音")]
    public AudioSource toggleSfxSource;

    [Header("インタラクト距離")]
    public float interactDistance = 4f;

    private bool effectEnabled = false;
    public bool IsEffectEnabled => effectEnabled;
    private bool playerInRange = false;
    private Coroutine fadeCoroutine;

    void Start()
    {
        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                player = playerObj.transform;
            }
            else
            {
                Debug.LogWarning("TreeInteractToggle: Playerが見つかりませんでした。");
            }
        }

        if (interactPromptCanvasGroup == null)
        {
            GameObject canvasObj = GameObject.Find("Canvas");
            if (canvasObj != null)
            {
                interactPromptCanvasGroup = canvasObj.GetComponent<CanvasGroup>();
                if (interactPromptCanvasGroup == null)
                {
                    Debug.LogWarning("TreeInteractToggle: CanvasにCanvasGroupコンポーネントがありません。");
                }
            }
        }

        particleScript.enabled = effectEnabled;
        if (interactPromptCanvasGroup != null)
        {
            interactPromptCanvasGroup.alpha = 0f;
        }
        if (mysticalAudioSource != null)
        {
            mysticalAudioSource.loop = true;
            mysticalAudioSource.volume = 0f;
        }
    }

    void Update()
    {
        Vector3 treePosFlat = new Vector3(treeCenter.position.x, 0f, treeCenter.position.z);
        Vector3 playerPosFlat = new Vector3(player.position.x, 0f, player.position.z);
        float distance = Vector3.Distance(treePosFlat, playerPosFlat);
        playerInRange = distance <= interactDistance;

        if (interactPromptCanvasGroup != null)
        {
            interactPromptCanvasGroup.alpha = playerInRange ? 1f : 0f;
        }

        if (playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            ToggleEffect();
        }
    }

    void ToggleEffect()
    {
        effectEnabled = !effectEnabled;
        particleScript.enabled = effectEnabled;


        if (toggleSfxSource != null)
        {
            toggleSfxSource.Play();
        }

        if (mysticalAudioSource != null)
        {
            if (effectEnabled)
            {
                if (!mysticalAudioSource.isPlaying)
                {
                    mysticalAudioSource.Play();
                }
                StartFade(targetVolume, fadeInDuration);
            }
            else
            {
                StartFade(0f, fadeOutDuration);
            }
        }
    }

    void StartFade(float targetVol, float duration)
    {
        if (fadeCoroutine != null)
        {
            StopCoroutine(fadeCoroutine);
        }
        fadeCoroutine = StartCoroutine(FadeVolume(targetVol, duration));
    }

    IEnumerator FadeVolume(float targetVol, float duration)
    {
        float startVol = mysticalAudioSource.volume;
        float t = 0f;

        while (t < duration)
        {
            t += Time.deltaTime;
            mysticalAudioSource.volume = Mathf.Lerp(startVol, targetVol, t / duration);
            yield return null;
        }

        mysticalAudioSource.volume = targetVol;

        if (targetVol <= 0f)
        {
            mysticalAudioSource.Stop();
        }
    }
}