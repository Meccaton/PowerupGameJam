using UnityEngine;

public class Footsteps : MonoBehaviour
{
    public FXEvent stepEvent = FXEvent.PlayerStep;

    private Vector2 lastPos;
    private float nextStepTime;

    public static Footsteps Attach(GameObject go, FXEvent stepEvent)
    {
        Footsteps f = go.GetComponent<Footsteps>();
        if (f == null) f = go.AddComponent<Footsteps>();
        f.stepEvent = stepEvent;
        return f;
    }

    void OnEnable()
    {
        lastPos = transform.position;
    }

    void LateUpdate()
    {
        Vector2 pos = transform.position;
        bool moving = pos != lastPos;
        lastPos = pos;

        FootstepSettings s = FXSettings.Instance.footsteps;
        if (!moving || !s.enabled || Time.time < nextStepTime) return;

        FX.Play(stepEvent, gameObject);
        nextStepTime = Time.time + Random.Range(s.minInterval, s.maxInterval);
    }
}
