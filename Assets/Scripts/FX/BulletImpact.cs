using UnityEngine;

// plays bullet impact sprite frames at hit point then destroy self
// need to be reusable for other weapon types if added?
// frames burst on local X axis, should be aligned with bullet
public class BulletImpact : MonoBehaviour
{
    private Sprite[] frames;
    private float frameTime;
    private float startTime;
    private SpriteRenderer sr;

    public static void Spawn(Vector2 position, Vector2 bulletDirection)
    {
        FXSettings s = FXSettings.Instance;
        BulletImpactSettings bis = s.bulletImpact;
        if (!s.masterEnabled || !bis.enabled || bis.frames == null || bis.frames.Length == 0) return;

        // find direction, just discard anything not valid
        Vector2 spray = bulletDirection.sqrMagnitude > 0.0001f ? -bulletDirection.normalized : Vector2.right;
        float angle = Mathf.Atan2(spray.y, spray.x) * Mathf.Rad2Deg;
        if (bis.randomRotation > 0f) angle += Random.Range(-bis.randomRotation, bis.randomRotation);

        GameObject go = new GameObject("BulletImpact");
        go.transform.SetPositionAndRotation(position + spray * bis.backOffset, Quaternion.Euler(0f, 0f, angle));
        go.transform.localScale = Vector3.one * bis.scale;

        BulletImpact impact = go.AddComponent<BulletImpact>();
        impact.frames = bis.frames;
        impact.frameTime = 1f / bis.fps;
        impact.startTime = Time.unscaledTime;
        impact.sr = go.AddComponent<SpriteRenderer>();
        impact.sr.sprite = bis.frames[0];
        impact.sr.sortingOrder = bis.sortingOrder;
    }

    void Update()
    {
        int frame = (int)((Time.unscaledTime - startTime) / frameTime);
        if (frame >= frames.Length)
        {
            Destroy(gameObject);
            return;
        }
        sr.sprite = frames[frame];
    }
}
