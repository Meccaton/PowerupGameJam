using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ScoreManager : MonoBehaviour
{
    public int score;
    public int mult;
    public float multTimer;
    public float drainRate = 1f;

    public TMP_Text scoreText;
    public TMP_Text multiplierText;
    public Slider scoreSlider;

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
            if(multTimer < 0f)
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
        mult++;
        multTimer = 10f;
        multiplierText.text = "x" + mult.ToString();
    }

    public void ResetMultiplier()
    {
        mult = 1;
        multiplierText.text = "x1";
    }
}
