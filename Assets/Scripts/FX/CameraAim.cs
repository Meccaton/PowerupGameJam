using UnityEngine;


// aim look ahead to push camera towards cursor
// gets cursor in screen space relative to center
public class CameraAim : MonoBehaviour
{
    public static Vector2 Offset { get; private set; }

    void Awake()
    {
        Offset = Vector2.zero;
    }

    void OnDestroy()
    {
        Offset = Vector2.zero;
    }

    void Update()
    {
        CameraAimSettings s = FXSettings.Instance.cameraAim;
        Vector2 target = Vector2.zero;

        if (FXSettings.Instance.masterEnabled && s.enabled && (Application.isFocused || !s.recenterWhenUnfocused))
        {
            target = AimInput(s) * s.maxOffset;
        }

        // avoid hitstop causing problems by making it unscaled
        float t = s.smoothing <= 0f ? 1f : 1f - Mathf.Exp(-s.smoothing * Time.unscaledDeltaTime);
        Offset = Vector2.Lerp(Offset, target, t);

    }
    // cursor relative to screen center [-1..+1] range
    // FROM OLD GAMEMAKER SCRIPT
    private static Vector2 AimInput(CameraAimSettings s)
    {
        float halfSize = Mathf.Min(Screen.width, Screen.height) * 0.5f;
        if (halfSize <= 0f) return Vector2.zero;

        Vector2 center = new Vector2(Screen.width, Screen.height) * 0.5f;
        Vector2 v = ((Vector2)Input.mousePosition - center) / halfSize;

        // find short screen side to not squash the effective
        float mag = Mathf.Min(v.magnitude, 1f);
        if (mag <= s.deadZone) return Vector2.zero;

        // tween library not included, include this
        // remap past dead zone back to 0..1 and curve
        float m = Mathf.InverseLerp(s.deadZone, 1f, mag);
        m = Mathf.Pow(m, s.exponent);
        return v.normalized * m;
    }
}
