using UnityEngine;
using System.Collections;
public class ParticleSpawnerBehaviour : MonoBehaviour
{
    public GameObject particlePrefab;
    [Header("普通の速さ")]
    public float normalSpeed = 1f;
    public float normalInterval = 0.05f;
    [Header("速い方")]
    public float fastSpeed = 3f;
    public float fastInterval = 0.02f;
    [Range(0f, 1f)]
    public float fastChance = 0.2f;
    public float particleLifeTime = 0.5f;
    [Header("フェードアウト")]
    public float fadeDuration = 0.3f;
    private float speed;
    private float interval;
    private float timer = 0f;

    void Start()
    {
        if (Random.value < fastChance)
        {
            speed = fastSpeed;
            interval = fastInterval;
        }
        else
        {
            speed = normalSpeed;
            interval = normalInterval;
        }
    }

    void Update()
    {
        transform.Translate(Vector3.down * speed * Time.deltaTime);
        timer += Time.deltaTime;
        if (timer > interval)
        {
            SpawnParticle();
            timer = 0f;
        }
    }

    void SpawnParticle()
    {
        GameObject particle = Instantiate(particlePrefab, transform.position, Quaternion.identity);
        float life = particleLifeTime;
        if (Random.value < 0.7f)
        {
            life += Random.Range(-0.3f, -0.2f);
        }
        else
        {
            life += Random.Range(0.1f, 0.2f);
        }
        if (Random.value < 0.1f) life += Random.Range(0.5f, 0.6f);

        //長い寿命のパーティクルを少しだけ出す
        if (Random.value < 0.05f) life += Random.Range(1.1f, 1.2f);

        ParticleFader fader = particle.GetComponent<ParticleFader>();
        if (fader == null)
        {
            fader = particle.AddComponent<ParticleFader>();
        }
        fader.StartFade(life, fadeDuration);
    }
}