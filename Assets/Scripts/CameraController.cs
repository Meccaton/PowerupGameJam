using UnityEngine;

public class CameraController : MonoBehaviour
{
    public GameObject target;

    void Start()
    {
        
    }

    void Update()
    {
        gameObject.transform.position = new Vector2(target.transform.position.x, target.transform.position.y);
    }

    public void ChangeTarget(GameObject newTarget)
    {
        target = newTarget;
    }
}
