using UnityEngine;
using UnityEngine.SceneManagement;

// hitstop to briefly freeze game time when damage lands
// sets timescale for duration measured in real time, then resets
// overlapping hits extend stop
public class Hitstop : MonoBehaviour
{
    public static Hitstop Instance { get; private set; }
    public static bool IsActive => Instance != null && Instance.active;

    private bool active;
    // unscaled time
    private float endTime;
    private float savedTimeScale = 1f;

    void Awake()
    {
        Instance = this;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        End();
        if (Instance == this) Instance = null;
    }

    public void Stop(float duration)
    {
        HitstopSettings s = FXSettings.Instance.hitstop;
        duration = Mathf.Min(duration, s.maxDuration);
        if (duration <= 0f) return;

        if (!active)
        {
            savedTimeScale = Time.timeScale;
            active = true;
        }

        endTime = Mathf.Max(endTime, Time.unscaledTime + duration);
        Time.timeScale = s.timeScale;
    }

    void Update()
    {
        if (active && Time.unscaledTime >= endTime)
        {
            End();
        }
    }

    private void End()
    {
        if (!active) return;
        active = false;
        Time.timeScale = savedTimeScale;
    }

    // timeScale needs to be stopped after scene loads, never carry a stop over loads
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        End();
    }
}
