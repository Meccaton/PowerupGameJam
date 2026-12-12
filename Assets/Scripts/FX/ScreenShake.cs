using UnityEngine;

// screen shake, sources add "trauma" (0..1) via FX.Play and AddTrauma
// decays linearly, shake == trauma^exponent to Perlin noise offset + roll.
// FROM OLD SCREENSHAKE SCRIPT PLUS NEW CHANGES
public class ScreenShake : MonoBehaviour
{
    private static float trauma;
    public static float Trauma => trauma;

    public static void AddTrauma(float amount)
    {
        trauma = Mathf.Clamp01(trauma + amount);
    }

    private Vector3 baseLocalPos;
    private Quaternion baseLocalRot;
    private float seed;

    void Awake()
    {
        baseLocalPos = transform.localPosition;
        baseLocalRot = transform.localRotation;
        seed = Random.value * 1000f;
        // need to reset
        trauma = 0f;
    }

    void LateUpdate()
    {
        FXSettings fx = FXSettings.Instance;
        ScreenShakeSettings s = fx.screenShake;

        // unscaled to ignore any scaled effects
        trauma = Mathf.Max(0f, trauma - s.decayPerSecond * Time.unscaledDeltaTime);
        float shake = (fx.masterEnabled && s.enabled) ? Mathf.Pow(trauma, s.exponent) : 0f;

        // Directional kick plus aim look-ahead
        Vector3 kick = (Vector3)(CameraKick.Offset + CameraAim.Offset);

        if (shake <= 0f)
        {
            transform.localPosition = baseLocalPos + kick;
            transform.localRotation = baseLocalRot;
            return;
        }

        float t = Time.unscaledTime * s.frequency;
        Vector3 offset = new Vector3(Noise(seed, t), Noise(seed + 100f, t), 0f) * (s.maxOffset * shake);
        float angle = Noise(seed + 200f, t) * s.maxAngle * shake;

        transform.localPosition = baseLocalPos + offset + kick;
        transform.localRotation = baseLocalRot * Quaternion.Euler(0f, 0f, angle);
    }

    void OnDisable()
    {
        transform.localPosition = baseLocalPos;
        transform.localRotation = baseLocalRot;
    }

    // Perlin noise remapped range from [0, 1] to [-1, 1]
    private static float Noise(float row, float t)
    {
        return Mathf.PerlinNoise(row, t) * 2f - 1f;
    }
}
