using UnityEngine;
using UnityEngine.SceneManagement;

// Single entry point for gameplay code: FX.Play(FXEvent.EnemyHit, gameObject).
// Gameplay never talks to individual effects; FXSettings decides what happens.
//
// this should be a single point
public static class FX
{
    // direction: world-space direction of the event (bullet travel, aim...). Used by the camera kick.
    public static void Play(FXEvent e, GameObject target = null, Vector2 direction = default)
    {
        FXSettings s = FXSettings.Instance;
        if (!s.masterEnabled) return;

        FXEventConfig c = s.events.Get(e);
        if (c == null || !c.enabled) return;

        if (c.hitFlash && s.hitFlash.enabled
            && target != null)
        {
            HitFlash flash = target.GetComponent<HitFlash>();
            if (flash == null) flash = target.AddComponent<HitFlash>();
            flash.Flash();
        }

        if (c.shakeTrauma > 0f && s.screenShake.enabled)
        {
            ScreenShake.AddTrauma(c.shakeTrauma * s.screenShake.traumaScale);
        }

        if (c.hitSound && s.hitSound.enabled && SFXPlayer.Instance != null)
        {
            SFXPlayer.Instance.PlayHit();
        }

        if (c.hitstop > 0f && s.hitstop.enabled && Hitstop.Instance != null)
        {
            Hitstop.Instance.Stop(c.hitstop);
        }

        if (c.cameraKick != 0f && s.cameraKick.enabled && CameraKick.Instance != null)
        {
            CameraKick.Instance.Kick(direction, c.cameraKick);
        }

        if (c.particles != null && s.particles.enabled && target != null)
        {
            // find spray direction
            // MOVE THIS SOMEWHERE ELSE???
            Vector2 sprayDir;
            switch (c.particleDirection)
            {
                case ParticleDirection.AgainstHit: sprayDir = -direction; break;
                case ParticleDirection.AlongHit: sprayDir = direction; break;
                default: sprayDir = Vector2.zero; break;
            }
            ParticleFX.Spawn(c.particles, target.transform.position, sprayDir);
        }
    }

    // should set up the fx object automatically
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Bootstrap()
    {
        GameObject root = new GameObject("[FX]");
        Object.DontDestroyOnLoad(root);
        root.AddComponent<SFXPlayer>();
        root.AddComponent<Hitstop>();
        root.AddComponent<CameraKick>();

        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
        AttachToCamera();
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // put this somewhere else?
        AttachToCamera();
    }

    // ScreenShake offsets the camera's *local* transform, so the camera should
    // be a child of whatever follows the player (here: CameraCarrier).
    private static void AttachToCamera()
    {
        Camera cam = Camera.main;
        if (cam != null && cam.GetComponent<ScreenShake>() == null)
        {
            cam.gameObject.AddComponent<ScreenShake>();
        }
    }
}
