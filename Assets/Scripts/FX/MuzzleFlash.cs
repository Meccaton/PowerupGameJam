using UnityEngine;


public class MuzzleFlash : MonoBehaviour
{
    private float endTime;

    public static void Spawn(Transform firingPoint, Vector2 direction)
    {
        MuzzleFlashSettings mfs = FXSettings.Instance.muzzleFlash;
        if (mfs.prefab == null || firingPoint == null) return;

        Vector2 dir = direction.sqrMagnitude > 0.0001f ? direction.normalized : (Vector2)firingPoint.right;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        if (mfs.randomRotation > 0f) angle += Random.Range(-mfs.randomRotation, mfs.randomRotation);

        Vector3 pos = firingPoint.position + (Vector3)(dir * mfs.forwardOffset);
        GameObject go = Instantiate(mfs.prefab, pos, Quaternion.Euler(0f, 0f, angle));

        float scale = mfs.scale * (1f + Random.Range(-mfs.scaleVariance, mfs.scaleVariance));
        go.transform.localScale = mfs.prefab.transform.localScale * scale;

        // attach to gun point
        if (mfs.followFiringPoint) go.transform.SetParent(firingPoint, true);

        MuzzleFlash flash = go.GetComponent<MuzzleFlash>();
        if (flash == null) flash = go.AddComponent<MuzzleFlash>();
        flash.endTime = Time.unscaledTime + mfs.lifetime;
    }

    void Update()
    {
        if (Time.unscaledTime >= endTime) Destroy(gameObject);
    }
}
