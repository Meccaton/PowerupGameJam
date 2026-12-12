using UnityEngine;

public class CameraController : MonoBehaviour
{
    public GameObject target;
    private GameObject defaultTarget;
    public float smoothTime = .1f;
    private Vector2 vel;

    void Start()
    {
        defaultTarget = target;
    }

    //void Update()
    //{
    //    gameObject.transform.position = new Vector2(target.transform.position.x, target.transform.position.y);
    //}

    private void LateUpdate()
    {
        if(target == null)
        {
            target = defaultTarget;
        }
        if(target == null)
        {
            return;
        }

        //transform.position = new Vector2(target.transform.position.x, target.transform.position.y);
        Vector2 goal = target.transform.position;
        transform.position = Vector2.SmoothDamp(transform.position, goal, ref vel, smoothTime);
    }

    public void ChangeTarget(GameObject newTarget)
    {
        if(target != null)
        {
            target = newTarget;
        }
        else
        {
            ResetTarget();
        }
    }

    public void ResetTarget()
    {
        target = defaultTarget;
    }
}
