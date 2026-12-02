using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ScoreManager : MonoBehaviour
{
    public int score;
    public int mult;
    public float multTimer;
    public float drainRate = 1f;
    public int rotationVal = 0;
    public bool rotationDir = true;
    public float wobbleSpeed = 4f;

    public TMP_Text scoreText;
    public TMP_Text multiplierText;
    public Slider scoreSlider;
    public Image fillArea;

    void Start()
    {
        score = 0;
        mult = 1;
        multTimer = 0;
    }

    void Update()
    {
        scoreSlider.value = multTimer;

        if(multTimer > 0f)
        {
            multTimer -= drainRate * Time.deltaTime;

            //fillArea.color

            float angle = Mathf.Sin(Time.time * wobbleSpeed) * rotationVal;
            multiplierText.transform.localRotation = Quaternion.Euler(0f, 0f, angle);

            if (multTimer < 0f)
            {
                multTimer = 0f;
            }
        }
        else
        {
            ResetMultiplier();
        }
    }

    public void AddScore(int val)
    {
        score += val * mult;
        scoreText.text = "Score\n" + score.ToString();
    }

    public void IncrementMultiplier()
    {
        mult*=2;
        multTimer = 10f;
        multiplierText.text = "x" + mult.ToString();
        multiplierText.fontSize += 10;
        multiplierText.color = Random.ColorHSV(0f, 1f, 1f, 1f, .5f, 1f);
        if(rotationVal < 45)
        {
            rotationVal += 5;
        }
    }

    public void ResetMultiplier()
    {
        mult = 1;
        multiplierText.text = "x1";
        multiplierText.fontSize = 36;
        multiplierText.color = Color.white;
        rotationVal = 0;
        multiplierText.transform.localRotation = Quaternion.identity;
    }
}
