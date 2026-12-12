using UnityEngine;

public class AnimatedEyeBehavior : MonoBehaviour
{
    public float maxOffset = .2f;
    private Transform head;

    void Awake()
    {
        head = transform.parent;
    }

    void LateUpdate()
    {
        Vector2 mouseWorld = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector2 offset = mouseWorld - (Vector2)head.position;

        Vector2 local = Quaternion.Inverse(head.rotation) * offset;
        Vector3 scale = head.lossyScale;
        local.x /= scale.x;
        local.y /= scale.y;

        transform.localPosition = Vector2.ClampMagnitude(local, maxOffset);
    }
}
