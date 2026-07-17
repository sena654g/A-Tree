using UnityEngine;

public class DayNightCycle : MonoBehaviour
{
    [Header("参照")]
    public Light sunLight;

    [Header("設定")]
    public float cycleDuration = 300f;
    public float startTimeOfDay = 0.25f;

    [Header("明るさの範囲")]
    public float nightIntensity = 0.05f;
    public float dayIntensity = 1.2f;

    [Header("色")]
    public Color nightColor = new Color(0.1f, 0.1f, 0.25f);
    public Color sunriseColor = new Color(1f, 0.6f, 0.3f);
    public Color dayColor = Color.white;
    public Color sunsetColor = new Color(1f, 0.45f, 0.2f);

    [Header("星空")]
    public ParticleSystem starsParticleSystem;

    private float timeOfDay;

    void Start()
    {
        timeOfDay = startTimeOfDay;
    }
  
    void Update()
    {
        timeOfDay += Time.deltaTime / cycleDuration;
        if (timeOfDay >= 1f) timeOfDay -= 1f;

        UpdateSun();
    }

    private bool starsCleared = false;

    void UpdateStars(float dayAmount)
    {
        var emission = starsParticleSystem.emission;
        emission.rateOverTime = Mathf.Lerp(200f, 0f, dayAmount);

        if (timeOfDay > 0.30f && !starsCleared)
        {
            starsParticleSystem.Clear();
            starsCleared = true;
        }

        if (timeOfDay < 0.30f)
        {
            starsCleared = false; // 次の日のために毎回リセット
        }
    }

    void UpdateSun()
    {
        float sunAngle = timeOfDay * 360f - 90f;
        sunLight.transform.rotation = Quaternion.Euler(sunAngle, 170f, 0f);

        // 明るさ：太陽の高さ(角度)を使って自動計算する
        // sunAngleが0度(真上)に近いほど明るく、-90度や270度(地平線の下)に近いほど暗い
        float sunHeight = Mathf.Sin((timeOfDay - 0.25f) * Mathf.PI * 2f); // -1(深夜)〜1(正午)
        float intensity01 = Mathf.Clamp01((sunHeight + 1f) / 2f); // 0〜1に変換
        sunLight.intensity = Mathf.Lerp(nightIntensity, dayIntensity, intensity01);

        // 色：4つの色の間を時間帯で補間する
        sunLight.color = EvaluateColor(timeOfDay);
        UpdateStars(intensity01);
    }

    Color EvaluateColor(float t)
    {
        // 各フェーズの「幅」を調整（狭くするとパキッと切り替わる、広くすると長く赤い時間が続く）
        float sunriseStart = 0.20f;
        float sunriseEnd = 0.30f;   // 朝焼けは0.20〜0.30の間だけ（幅0.1）
        float dayEnd = 0.70f;        // 昼は0.30〜0.70まで長く続く
        float sunsetEnd = 0.75f;    // 夕焼けは0.70〜0.80の間だけ（幅0.1）

        if (t < sunriseStart)
        {
            return nightColor;
        }
        else if (t < sunriseEnd)
        {
            float local = (t - sunriseStart) / (sunriseEnd - sunriseStart);
            return Color.Lerp(nightColor, sunriseColor, local);
        }
        else if (t < 0.5f)
        {
            float local = (t - sunriseEnd) / (0.5f - sunriseEnd);
            return Color.Lerp(sunriseColor, dayColor, local);
        }
        else if (t < dayEnd)
        {
            return dayColor; // 正午〜dayEndまでずっと昼の色を維持
        }
        else if (t < sunsetEnd)
        {
            float local = (t - dayEnd) / (sunsetEnd - dayEnd);
            return Color.Lerp(dayColor, sunsetColor, local);
        }
        else
        {
            float local = (t - sunsetEnd) / (1f - sunsetEnd);
            return Color.Lerp(sunsetColor, nightColor, local);
        }
    }
}