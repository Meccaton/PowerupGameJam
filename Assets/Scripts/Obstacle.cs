using UnityEngine;

// tag script for spawned obstacles
public class Obstacle : MonoBehaviour
{
    public bool blocksBullets = true;

    // need for projectile callback
    public static bool BlocksProjectile(Collider2D col)
    {
        Obstacle o = col.GetComponentInParent<Obstacle>();
        return o != null && o.blocksBullets;
    }
}
