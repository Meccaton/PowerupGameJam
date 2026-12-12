using System.Collections.Generic;
using UnityEngine;


// flashes all SpriteRender under this object a solid color for a few frames...
// // Added automatically by FX.Play, parameters come from FXSettings.hitFlash
public class HitFlash : MonoBehaviour
{
    private static Material flashMaterial;

    private readonly List<SpriteRenderer> sources = new List<SpriteRenderer>();
    private readonly List<SpriteRenderer> overlays = new List<SpriteRenderer>();
    private int framesRemaining;
    private bool flashing;

    void Awake()
    {
        if (flashMaterial == null)
        {
            flashMaterial = new Material(Resources.Load<Shader>("HitFlash"));
        }

        foreach (SpriteRenderer src in GetComponentsInChildren<SpriteRenderer>(true))
        {
            // avoid dropshadow under sprites, should probably do this smarter
            if (src.GetComponent<DropShadow>() != null) continue;

            GameObject go = new GameObject(src.name + "_HitFlash");
            go.transform.SetParent(src.transform, false);

            SpriteRenderer overlay = go.AddComponent<SpriteRenderer>();
            overlay.sharedMaterial = flashMaterial;
            overlay.sortingLayerID = src.sortingLayerID;
            overlay.sortingOrder = src.sortingOrder + 1;
            overlay.enabled = false;
            sources.Add(src);
            overlays.Add(overlay);
        }
    }

    public void Flash()
    {
        framesRemaining = FXSettings.Instance.hitFlash.frames;
        flashing = true;
        SetOverlays(true);
    }

    void LateUpdate()
    {
        if (framesRemaining > 0)
        {
            // Visible for this rendered frame... keep overlays in sync with their sources
            SetOverlays(true);
            framesRemaining--;
        }
        else if (flashing)
        {
            flashing = false;
            SetOverlays(false);
        }
    }

    // Sets the sprite overlay for the flash sprite
    private void SetOverlays(bool on)
    {
        Color color = FXSettings.Instance.hitFlash.color;
        for (int i = 0; i < overlays.Count; i++)
        {
            SpriteRenderer src = sources[i];
            SpriteRenderer overlay = overlays[i];
            if (src == null || overlay == null)
            {
                continue;
            }

            if (on)
            {
                overlay.sprite = src.sprite;
                overlay.flipX = src.flipX;
                overlay.flipY = src.flipY;
                overlay.drawMode = src.drawMode;
                overlay.size = src.size;
                overlay.color = color;
            }
            overlay.enabled = on && src.enabled;
        }
    }
}
