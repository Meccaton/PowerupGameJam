using System;
using TMPro;
using UnityEngine;

public class TimerManager : MonoBehaviour
{
    public TMP_Text timer;
    int minutes;
    int seconds;


    void Start()
    {
        ResetTimer();
    }

    void Update()
    {
        seconds = (int)Time.timeSinceLevelLoad % 60;
        minutes = (int)Time.timeSinceLevelLoad / 60;
        timer.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    public void ResetTimer()
    {
        minutes = 0;
        seconds = 0;
        //timer.text = string.Format("{0:00}:{1:00}", 0, 0);
    }
}
