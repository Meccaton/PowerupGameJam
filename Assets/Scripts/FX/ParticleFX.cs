using UnityEngine;

// spawn particle effect prefab
// limited to burst particle effect for now, need to expand to add more
// prefabs expect spray along local +X axis, spawner rotates around Z so X points in intended direction.
// can ignore rotation
public static class ParticleFX
{
    public static GameObject Spawn(GameObject prefab, Vector3 position, Vector2 direction)
    {
        if (prefab == null) return null;

        // if direction non zero, find if angle to x-axis greater than 0 (atan2 to prevent against -x)
        float angle = direction.sqrMagnitude > 0.0001f ? Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg : 0f;

        position.z = 0f;
        GameObject go = Object.Instantiate(prefab, position, Quaternion.Euler(0f, 0f, angle));

        float lifetime = 0f;
        foreach (ParticleSystem ps in go.GetComponentsInChildren<ParticleSystem>())
        {
            ParticleSystem.MainModule main = ps.main;
            // find oldest lifetime
            lifetime = Mathf.Max(lifetime, main.startDelay.constantMax + main.duration + main.startLifetime.constantMax);
        }
        // destroy oldest
        Object.Destroy(go, lifetime + 0.1f);

        return go;
    }
}
