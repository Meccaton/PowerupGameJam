using UnityEngine;
using System.Collections;

public class DeadBodyInitializer : MonoBehaviour
{
    //public GameObject torso;
    public GameObject leftLeg;
    public GameObject rightLeg;
    public GameObject bloodPuddle;
    public Vector3 bloodMaxSize = new Vector3(1.5f, .75f, 1.5f);
    public float bloodGrowTime = 10f;
    private AnimationCurve scaleCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

    public void Initialize(Vector2 size, Color color)
    {
        gameObject.transform.localScale = size;
        //torso.GetComponent<Renderer>().material.color = color;
        leftLeg.GetComponent<Renderer>().material.color = color;
        rightLeg.GetComponent<Renderer>().material.color = color;
    }

    void Start()
    {
        StartCoroutine(SpilledBlood(bloodMaxSize, bloodGrowTime));
    }

    //void Update()
    //{
        
    //}

    private IEnumerator SpilledBlood(Vector3 targetSize, float time)
    {
        Vector3 startSize = bloodPuddle.transform.localScale;
        float timeElapsed = 0f;

        while(timeElapsed < time)
        {
            float t = scaleCurve.Evaluate(timeElapsed / time);
            bloodPuddle.transform.localScale = Vector3.Lerp(startSize, targetSize, t);
            timeElapsed += Time.deltaTime;
            yield return null;
        }

        bloodPuddle.transform.localScale = targetSize;
    }
}
