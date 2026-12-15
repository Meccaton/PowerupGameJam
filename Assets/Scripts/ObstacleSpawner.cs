using System.Collections.Generic;
using UnityEngine;

// randomly spawns scattered obstacle prefabs around player
// world split into square chunk, seed + coords
// coming back to chunk should have the same obstacles
// CHUNKING PART FROM OLD MODULE
public class ObstacleSpawner : MonoBehaviour
{
    [System.Serializable]
    public class Entry
    {
        public GameObject prefab;
        [Tooltip("Chance of being picked compared to other prefabs")]
        public float weight = 1f;
    }

    // characters and obstacle prefabs both use this sorting group order, 2D renderer sorts them by Y
    public const int SortOrder = 5;
    public static int ObstacleMask => LayerMask.GetMask("Obstacle");

    public Entry[] obstacles;

    // new seed each play
    public bool randomizeSeed = true;
    public int seed = 12345;
    // depends on camera
    public float chunkSize = 16f;
    public int loadRadius = 5;
    public int minPerChunk = 1;
    public int maxPerChunk = 3;
    public float minSpacing = 5f;
    // clear for player start location
    public float clearRadiusAtStart = 8f;

    private Transform player;
    private Vector2 startPos;
    private Vector2Int currentChunk = new Vector2Int(int.MinValue, int.MinValue);
    private readonly Dictionary<Vector2Int, List<GameObject>> loaded = new Dictionary<Vector2Int, List<GameObject>>();
    private readonly List<Vector2Int> toUnload = new List<Vector2Int>();
    private readonly List<Vector2> placed = new List<Vector2>();
    private float totalWeight;

    // obstacles exist before enemy spawns, ideally sort this somehow better but just awake for now
    void Awake()
    {
        if (randomizeSeed) seed = Random.Range(int.MinValue, int.MaxValue);

        totalWeight = 0f;
        foreach (Entry e in obstacles)
        {
            if (e.prefab != null) totalWeight += Mathf.Max(0f, e.weight);
        }

        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null)
        {
            player = p.transform;
            startPos = player.position;
        }
        UpdateChunks();
    }

    void Update()
    {
        UpdateChunks();
    }


    private void UpdateChunks()
    {
        if (player == null || totalWeight <= 0f) return;
        Vector2Int c = ChunkOf(player.position);
        if (c == currentChunk) return;
        currentChunk = c;

        // so go from -loadRadious .. 0 .. loadRadius, all around in circle
        for (int x = -loadRadius; x <= loadRadius; x++)
        {
            for (int y = -loadRadius; y <= loadRadius; y++)
            {
                Vector2Int key = new Vector2Int(c.x + x, c.y + y);
                // check dict
                if (!loaded.ContainsKey(key)) loaded[key] = BuildChunk(key);
            }
        }

        // keep one extra ring around player to prevent rebuilding when walking back and forth edges of chunks
        toUnload.Clear();
        foreach (Vector2Int key in loaded.Keys)
        {
            if (Mathf.Abs(key.x - c.x) > loadRadius + 1 || Mathf.Abs(key.y - c.y) > loadRadius + 1) toUnload.Add(key);
        }
        foreach (Vector2Int key in toUnload)
        {
            foreach (GameObject go in loaded[key]) Destroy(go);
            loaded.Remove(key);
        }
    }

    // find chunk for position
    private Vector2Int ChunkOf(Vector2 pos)
    {
        return new Vector2Int(Mathf.FloorToInt(pos.x / chunkSize), Mathf.FloorToInt(pos.y / chunkSize));
    }

    private List<GameObject> BuildChunk(Vector2Int key)
    {
        List<GameObject> objects = new List<GameObject>();
        // seeded, multiply by the big primes before XOR to break symmetry
        // Teschner et al. for spatial hashing thing
        System.Random rng = new System.Random(seed ^ (key.x * 73856093) ^ (key.y * 19349663));

        // margin of chunk edge, half of spacing away to prevent overlap
        float margin = Mathf.Min(minSpacing * 0.5f, chunkSize * 0.5f);
        Vector2 origin = (Vector2)key * chunkSize;
        int count = rng.Next(minPerChunk, maxPerChunk + 1);

        placed.Clear();

        for (int i = 0; i < count; i++)
        {
            // attempts to find free spot
            for (int attempt = 0; attempt < 10; attempt++)
            {
                Vector2 pos = origin + new Vector2(Range(rng, margin, chunkSize - margin), Range(rng, margin, chunkSize - margin));
                if (!SpotFree(pos)) continue;

                placed.Add(pos);
                objects.Add(Instantiate(PickPrefab(rng), pos, Quaternion.identity, transform));
                break;
            }
        }
        return objects;
    }

    private bool SpotFree(Vector2 pos)
    {
        if (Vector2.Distance(pos, startPos) < clearRadiusAtStart) return false;
        foreach (Vector2 p in placed)
        {
            if (Vector2.Distance(pos, p) < minSpacing) return false;
        }
        return true;
    }

    private GameObject PickPrefab(System.Random rng)
    {
        float roll = (float)rng.NextDouble() * totalWeight;
        GameObject last = null;
        foreach (Entry e in obstacles)
        {
            if (e.prefab == null) continue;
            last = e.prefab;
            roll -= Mathf.Max(0f, e.weight);
            if (roll <= 0f) return e.prefab;
        }
        return last;
    }

    // helper function
    // again should really just import my UModules library for this
    private static float Range(System.Random rng, float min, float max)
    {
        return min + (float)rng.NextDouble() * (max - min);
    }
}
