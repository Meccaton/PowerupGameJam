using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

// F1 toggles all FX.
// every FXModule flips with its own toggle key
public class FXToggles : MonoBehaviour
{
    private const KeyCode MasterKey = KeyCode.F1;

    private readonly List<FXModule> modules = new List<FXModule>();
    private readonly Dictionary<FXModule, bool> startValues = new Dictionary<FXModule, bool>();
    private bool startMaster;

    void Awake()
    {
        FXSettings s = FXSettings.Instance;
        foreach (FieldInfo f in typeof(FXSettings).GetFields())
        {
            if (f.GetValue(s) is FXModule m)
            {
                modules.Add(m);
                startValues[m] = m.enabled;
            }
        }
        startMaster = s.masterEnabled;
    }

    // listen for input
    void Update()
    {
        if (!Input.anyKeyDown) return;

        if (Input.GetKeyDown(MasterKey))
        {
            FXSettings.Instance.masterEnabled = !FXSettings.Instance.masterEnabled;
        }

        foreach (FXModule m in modules)
        {
            if (m.toggleKey == KeyCode.None || !Input.GetKeyDown(m.toggleKey)) continue;
            Toggle(m.toggleKey);
            return;
        }
    }

    private void Toggle(KeyCode key)
    {
        bool anyOn = false;
        foreach (FXModule m in modules) if (m.toggleKey == key && m.enabled) anyOn = true;
        foreach (FXModule m in modules) if (m.toggleKey == key) m.enabled = !anyOn;
    }

#if UNITY_EDITOR
    void OnDestroy()
    {
        foreach (KeyValuePair<FXModule, bool> kv in startValues) kv.Key.enabled = kv.Value;
        FXSettings.Instance.masterEnabled = startMaster;
    }
#endif
}
