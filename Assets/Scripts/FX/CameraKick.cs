using UnityEngine;

// Directional camera kick that push camera on a direction, dampened spring back
public class CameraKick : MonoBehaviour
{
    public static Vector2 Offset { get; private set; }
    public static CameraKick Instance { get; private set; }

    private Vector2 velocity;

    // fixed substeps
    private const float MAX_STEP = 1f / 240f;

    void Awake()
    {
        Instance = this;
        Offset = Vector2.zero;
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
        Offset = Vector2.zero;
    }

    // worldspace direction to push the camera and amount in world units
    public void Kick(Vector2 direction, float amount)
    {
        if (direction.sqrMagnitude < 0.0001f || amount == 0f) return;

        // SPRING
        // impulse of v peaks at v/omega, scale by omega
        float omega = 2f * Mathf.PI * FXSettings.Instance.cameraKick.frequency;
        velocity += direction.normalized * (amount * FXSettings.Instance.cameraKick.strengthScale * omega);
    }

    void Update()
    {
        CameraKickSettings s = FXSettings.Instance.cameraKick;
        if (!FXSettings.Instance.masterEnabled || !s.enabled)
        {
            Offset = Vector2.zero;
            velocity = Vector2.zero;
            return;
        }

        // FROM SPRING CODE SNIPPET //
        // unscaled to keep going during hitstop and whatever else
        float dt = Time.unscaledDeltaTime;
        float omega = 2f * Mathf.PI * s.frequency;
        float k = omega * omega;
        float c = 2f * s.dampingRatio * omega;

        Vector2 offset = Offset;
        while (dt > 0f)
        {
            // reduce dt by...
            float h = Mathf.Min(dt, MAX_STEP);
            // does this work?
            velocity += (-k * offset - c * velocity) * h;
            offset += velocity * h;
            dt -= h;
        }

        if (offset.magnitude > s.maxOffset)
        {
            offset = offset.normalized * s.maxOffset;
        }

        Offset = offset;
    }
}
