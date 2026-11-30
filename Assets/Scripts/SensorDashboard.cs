using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public class SensorDashboard : MonoBehaviour
{
    // Missing JSON fields stay NaN, so they display as "--" rather than a false 0.
    [Serializable]
    class SensorReading
    {
        public float temperature = float.NaN;
        public float humidity = float.NaN;
        public float pressure = float.NaN;
        public float airQuality = float.NaN;
    }

    [Tooltip("Use the PC's LAN IP, not localhost: on the Quest, localhost is the headset itself. Rebuild the APK after changing.")]
    public string endpointUrl = "http://192.168.0.103:8000/sensors";
    public float pollSeconds = 1f;
    public float distance = 1.5f;

    TextMesh label;
    SensorReading latest = new SensorReading();
    float lastSuccessTime = -1f; // unscaled time of the last good reading, -1 = never
    bool placed;

    void Awake()
    {
        var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        label = gameObject.AddComponent<TextMesh>();
        label.font = font;
        label.fontSize = 64;
        label.characterSize = 0.01f;
        label.anchor = TextAnchor.MiddleCenter;
        label.alignment = TextAlignment.Left;
        label.color = Color.white;
        GetComponent<MeshRenderer>().sharedMaterial = font.material;
        Render("connecting...");
    }

    void Start() => StartCoroutine(PollLoop());

    void Update()
    {
        // Wait for the first head pose, then place the panel once in front of the user.
        var head = Camera.main != null ? Camera.main.transform : null;
        if (placed || head == null || head.position == Vector3.zero) return;

        var forward = Vector3.ProjectOnPlane(head.forward, Vector3.up);
        if (forward.sqrMagnitude < 0.01f) return;
        forward.Normalize();
        transform.SetPositionAndRotation(head.position + forward * distance,
            Quaternion.LookRotation(forward));
        placed = true;
    }

    IEnumerator PollLoop()
    {
        while (true)
        {
            float started = Time.unscaledTime;
            using (var request = UnityWebRequest.Get(endpointUrl))
            {
                request.timeout = 2;
                yield return request.SendWebRequest();

                // One bad frame must never stop the polling loop.
                try { Render(HandleResponse(request)); }
                catch (Exception e) { Debug.LogException(e); }
            }
            yield return new WaitForSecondsRealtime(
                Mathf.Max(0f, pollSeconds - (Time.unscaledTime - started)));
        }
    }

    string HandleResponse(UnityWebRequest request)
    {
        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogWarning($"Sensor request failed: {request.error}");
            return Stale("OFFLINE");
        }

        SensorReading reading;
        try
        {
            reading = JsonUtility.FromJson<SensorReading>(request.downloadHandler.text);
        }
        catch (ArgumentException)
        {
            return Stale("BAD JSON");
        }

        // An empty body or "null" parses to null; keep the previous values.
        if (reading == null) return Stale("BAD JSON");

        latest = reading;
        lastSuccessTime = Time.unscaledTime;
        return "LIVE";
    }

    // e.g. "OFFLINE – last update 12s ago", or "OFFLINE – no data yet".
    string Stale(string problem)
    {
        if (lastSuccessTime < 0f) return problem + " – no data yet";
        int age = Mathf.FloorToInt(Time.unscaledTime - lastSuccessTime);
        return $"{problem} – last update {age}s ago";
    }

    void Render(string status)
    {
        label.text =
            $"Temperature  {Format(latest.temperature, "F1")} °C\n" +
            $"Humidity     {Format(latest.humidity, "F1")} %\n" +
            $"Pressure     {Format(latest.pressure, "F1")} hPa\n" +
            $"Air quality  {Format(latest.airQuality, "F0")} AQI\n" +
            status;
    }

    static string Format(float value, string format) =>
        float.IsNaN(value) ? "--" : value.ToString(format);
}
