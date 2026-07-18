using UnityEngine;
using UnityEngine.Rendering.Universal;

public class SnowFootprint : MonoBehaviour
{
    [Header("Decal設定")]
    public GameObject decalPrefab; // Decal Projectorがついたプレハブ
    public float footprintInterval = 0.5f; // 何秒ごとに足跡を残すか
    public float footprintLifetime = 5f;   // 足跡が消えるまでの時間(秒)
    public float fadeOutDuration = 1f;     // フェードアウトにかける時間(秒)

    private float timer = 0f;

    void Update()
    {
        // プレイヤーが動いてる間だけ足跡を残す
        if (GetComponent<Rigidbody>().linearVelocity.magnitude > 0.1f)
        {
            timer += Time.deltaTime;
            if (timer >= footprintInterval)
            {
                PlaceFootprint();
                timer = 0f;
            }
        }
    }

    void PlaceFootprint()
    {
        if (decalPrefab == null) return;

        // プレイヤーの足元の位置に生成
        Vector3 spawnPos = transform.position;
        Quaternion spawnRot = Quaternion.Euler(90f, transform.eulerAngles.y, 0f); // 地面に向けて回転

        GameObject decalObj = Instantiate(decalPrefab, spawnPos, spawnRot);
        FootprintFade fade = decalObj.AddComponent<FootprintFade>();
        fade.lifetime = footprintLifetime;
        fade.fadeOutDuration = fadeOutDuration;
    }
}