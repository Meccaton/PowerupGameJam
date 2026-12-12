using UnityEditor;
using UnityEngine;

// Creates the default particle prefabs (and their material) the first time,
// and plugs them into FXSettings. After that they're normal prefabs: edit them
// in Assets/Prefabs/FX/ - this script never overwrites an existing prefab.
//
// Convention: effects spray along their local +X (see ParticleFX).
public static class FXParticlePrefabs
{
    private const string Folder = "Assets/Prefabs/FX";
    private const string MaterialPath = Folder + "/FXParticle.mat";
    private const string HitSprayPath = Folder + "/HitSpray.prefab";
    private const string HeadExplodePath = Folder + "/HeadExplode.prefab";
    private const string MuzzleFlashPath = Folder + "/MuzzleFlash.prefab";
    private const string MuzzleFlashSpritePath = "Assets/Sprites/bullet1_shoot.png";
    private const string MuzzleFlashSpriteName = "bullet1_shoot_0";

    private const int SortingOrder = 10; // above character sprites

    public static void EnsureDefaults(FXSettings settings)
    {
        if (!AssetDatabase.IsValidFolder(Folder))
        {
            AssetDatabase.CreateFolder("Assets/Prefabs", "FX");
        }

        bool changed = false;
        Material mat = GetOrCreateMaterial();

        // Only assign to events when the prefab is first created, so clearing
        // an event's slot later in the Inspector sticks.
        if (AssetDatabase.LoadAssetAtPath<GameObject>(HitSprayPath) == null)
        {
            GameObject hit = CreateHitSpray(mat);
            settings.events.enemyHit.particles = hit;
            settings.events.enemyHit.particleDirection = ParticleDirection.AgainstHit;
            settings.events.playerHit.particles = hit;
            settings.events.playerHit.particleDirection = ParticleDirection.AgainstHit;
            changed = true;
        }

        if (AssetDatabase.LoadAssetAtPath<GameObject>(HeadExplodePath) == null)
        {
            GameObject boom = CreateHeadExplode(mat);
            settings.events.headExplode.particles = boom;
            settings.events.headExplode.particleDirection = ParticleDirection.Fixed;
            changed = true;
        }

        if (AssetDatabase.LoadAssetAtPath<GameObject>(MuzzleFlashPath) == null)
        {
            GameObject flash = CreateMuzzleFlash();
            if (flash != null)
            {
                settings.muzzleFlash.prefab = flash;
                changed = true;
            }
        }

        if (changed)
        {
            EditorUtility.SetDirty(settings);
            AssetDatabase.SaveAssets();
            Debug.Log("Created default FX particle prefabs in " + Folder);
        }
    }

    [MenuItem("Tools/FX/Create Missing Particle Prefabs")]
    private static void CreateMissing()
    {
        FXSettings settings = FXSettings.Instance;
        EnsureDefaults(settings);
    }

    private static Material GetOrCreateMaterial()
    {
        Material mat = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
        if (mat != null) return mat;

        Shader shader = Shader.Find("Custom/FXParticle");
        if (shader == null) shader = Shader.Find("Sprites/Default");
        mat = new Material(shader);
        AssetDatabase.CreateAsset(mat, MaterialPath);
        return mat;
    }

    // Short, fast cone of droplets along +X that slows down, shrinks and fades.
    private static GameObject CreateHitSpray(Material mat)
    {
        GameObject go = new GameObject("HitSpray");
        ParticleSystem ps = AddSystem(go, mat);

        var main = ps.main;
        main.duration = 0.1f;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.2f, 0.45f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(4f, 11f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.08f, 0.2f);
        main.startColor = new ParticleSystem.MinMaxGradient(new Color(0.85f, 0.05f, 0.05f), new Color(1f, 0.35f, 0.2f));
        main.maxParticles = 50;

        var emission = ps.emission;
        emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 14) });

        // 2D cone: a 50-degree arc of a circle, centred on +X.
        var shape = ps.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius = 0.05f;
        shape.arc = 50f;
        shape.rotation = new Vector3(0f, 0f, -25f);

        AddDragShrinkFade(ps, 4f);
        return Save(go, HitSprayPath);
    }

    // Radial burst of blood + a few bigger, spinning skull/skin chunks.
    private static GameObject CreateHeadExplode(Material mat)
    {
        GameObject go = new GameObject("HeadExplode");

        // Blood mist
        ParticleSystem blood = AddSystem(go, mat);
        var main = blood.main;
        main.duration = 0.15f;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.3f, 0.7f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(3f, 12f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.1f, 0.28f);
        main.startColor = new ParticleSystem.MinMaxGradient(new Color(0.7f, 0f, 0f), new Color(1f, 0.2f, 0.1f));
        main.maxParticles = 120;

        var emission = blood.emission;
        emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 40) });

        var shape = blood.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius = 0.15f;
        shape.arc = 360f;

        AddDragShrinkFade(blood, 3f);

        // Chunks (child system so it can be tuned separately)
        GameObject chunksGo = new GameObject("Chunks");
        chunksGo.transform.SetParent(go.transform, false);
        ParticleSystem chunks = AddSystem(chunksGo, mat);

        var cMain = chunks.main;
        cMain.duration = 0.1f;
        cMain.startLifetime = new ParticleSystem.MinMaxCurve(0.5f, 0.9f);
        cMain.startSpeed = new ParticleSystem.MinMaxCurve(4f, 9f);
        cMain.startSize = new ParticleSystem.MinMaxCurve(0.22f, 0.4f);
        cMain.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
        // Head skin tone from the enemy prefab, plus darker variation.
        cMain.startColor = new ParticleSystem.MinMaxGradient(new Color(0.55f, 0.48f, 0.32f), new Color(0.35f, 0.28f, 0.18f));
        cMain.maxParticles = 20;

        var cEmission = chunks.emission;
        cEmission.SetBursts(new[] { new ParticleSystem.Burst(0f, 8) });

        var cShape = chunks.shape;
        cShape.enabled = true;
        cShape.shapeType = ParticleSystemShapeType.Circle;
        cShape.radius = 0.1f;
        cShape.arc = 360f;

        var rot = chunks.rotationOverLifetime;
        rot.enabled = true;
        rot.z = new ParticleSystem.MinMaxCurve(-12f, 12f);

        AddDragShrinkFade(chunks, 2f);

        return Save(go, HeadExplodePath);
    }

    private static GameObject CreateMuzzleFlash()
    {
        Sprite sprite = null;
        foreach (Object o in AssetDatabase.LoadAllAssetsAtPath(MuzzleFlashSpritePath))
        {
            if (o is Sprite sp && sp.name == MuzzleFlashSpriteName) { sprite = sp; break; }
        }
        if (sprite == null)
        {
            Debug.LogWarning("Muzzle flash sprite not found!!!");
            return null;
        }

        GameObject go = new GameObject("MuzzleFlash");
        go.transform.localScale = Vector3.one * 0.5f;
        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        // guns 8, arms 9
        sr.sortingOrder = SortingOrder;
        go.AddComponent<MuzzleFlash>();
        return Save(go, MuzzleFlashPath);
    }

    // --- helpers -----------------------------------------------------------

    private static ParticleSystem AddSystem(GameObject go, Material mat)
    {
        ParticleSystem ps = go.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        var main = ps.main;
        main.loop = false;
        main.playOnAwake = true;
        main.gravityModifier = 0f; // top-down
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.scalingMode = ParticleSystemScalingMode.Hierarchy;

        var emission = ps.emission;
        emission.rateOverTime = 0f;

        var renderer = go.GetComponent<ParticleSystemRenderer>();
        renderer.sharedMaterial = mat;
        renderer.renderMode = ParticleSystemRenderMode.Billboard;
        renderer.sortingOrder = SortingOrder;

        return ps;
    }

    private static void AddDragShrinkFade(ParticleSystem ps, float drag)
    {
        var limit = ps.limitVelocityOverLifetime;
        limit.enabled = true;
        limit.drag = drag;
        limit.multiplyDragByParticleSize = false;
        limit.multiplyDragByParticleVelocity = false;

        var size = ps.sizeOverLifetime;
        size.enabled = true;
        size.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 0.2f));

        var color = ps.colorOverLifetime;
        color.enabled = true;
        Gradient fade = new Gradient();
        fade.SetKeys(
            new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
            new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 0.6f), new GradientAlphaKey(0f, 1f) });
        color.color = fade;
    }

    private static GameObject Save(GameObject go, string path)
    {
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, path);
        Object.DestroyImmediate(go);
        return prefab;
    }
}
