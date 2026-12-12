using UnityEngine;
using UnityEngine.UI;

// cursor "FX" script. maybe shouldn't be FX, but it makes it toggleable from the system
public class CrosshairCursor : MonoBehaviour
{
    private RectTransform rect;
    private Image image;

    void Awake()
    {
        Canvas canvas = gameObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        // keep on top
        canvas.sortingOrder = short.MaxValue;

        GameObject go = new GameObject("Crosshair");
        go.transform.SetParent(transform, false);
        image = go.AddComponent<Image>();
        image.raycastTarget = false;
        rect = image.rectTransform;
        rect.anchorMin = rect.anchorMax = Vector2.zero;
        rect.pivot = new Vector2(0.5f, 0.5f);
    }

    // keep at end
    void LateUpdate()
    {
        FXSettings fx = FXSettings.Instance;
        CursorSettings s = fx.cursor;
        bool show = fx.masterEnabled && s.enabled && s.sprite != null && Application.isFocused;

        image.enabled = show;
        Cursor.visible = !show;
        if (!show) return;

        image.sprite = s.sprite;
        image.color = s.color;
        rect.sizeDelta = s.sprite.rect.size * s.scale;

        Vector2 mouse = Input.mousePosition;
        rect.anchoredPosition = new Vector2(Mathf.Round(mouse.x), Mathf.Round(mouse.y));
    }

    void OnDisable()
    {
        Cursor.visible = true;
    }
}
