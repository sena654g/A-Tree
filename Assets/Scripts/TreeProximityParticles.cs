using UnityEngine;
public class TreeProximityParticles : MonoBehaviour
{
    [Header("参照")]
    public GameObject particleSpawnerPrefab;

    [Header("発生間隔")]
    public float interval = 0.5f;

    [Header("配置範囲（ドーナツ状）")]
    public float spawnRadiusInner = 3f;
    public float spawnRadiusOuter = 6f;

    [Header("Spawnerの生存時間")]
    public float spawnerLifeTime = 1.5f;

    private float timer = 0f;

    [Header("高さ")]
    public float height = 0f;

    void Update()
    {
        timer += Time.deltaTime;
        if (timer > interval)
        {
            SpawnParticleSpawner();
            timer = 0f;
        }
    }

    void SpawnParticleSpawner()
    {
        float angle = Random.Range(0f, Mathf.PI * 2f);
        float radius = Random.Range(spawnRadiusInner, spawnRadiusOuter);
        Vector3 randomOffset = new Vector3(Mathf.Cos(angle) * radius, height, Mathf.Sin(angle) * radius);
        Vector3 spawnPos = transform.position + randomOffset;
        GameObject spawner = Instantiate(particleSpawnerPrefab, spawnPos, Quaternion.identity);
        Destroy(spawner, spawnerLifeTime);
    }
}