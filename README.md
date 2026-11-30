# Quest 3 Sensor Dashboard

A minimal Unity VR scene that polls a JSON endpoint once per second and shows
temperature, humidity, air pressure, and air quality.

The status line under the values shows:

- `LIVE` – the last request succeeded.
- `OFFLINE – last update 12s ago` – the endpoint is unreachable or slow (2 s timeout).
- `BAD JSON – last update 12s ago` – the response could not be parsed.
- `... – no data yet` – nothing has been received since start.

When there is a problem, the last good values stay on screen, so the age tells
you how stale they are.

Tested in the Unity editor (Play mode) with the included mock server: live updates, offline state, recovery and malformed responses.

## 1. Start the mock sensor

    python3 mock_server.py

It returns JSON from `http://<pc-ip>:8000/sensors`:

    {"temperature": 22.1, "humidity": 45.3, "pressure": 1013.2, "airQuality": 41.0}

The server is reachable by other devices on your network, so stop it
(Ctrl+C) when you are done.

## 2. Set the endpoint URL

The URL is set in the Inspector, so you don't have to edit any code.

1. Find your PC's LAN IP address:
   - Linux: `hostname -I` (use the first address, e.g. `192.168.x.x`)
   - Windows: `ipconfig` → "IPv4 Address"
   - macOS: `ipconfig getifaddr en0`
2. In Unity, open `Assets/Dashboard.unity` and select the **Sensor Dashboard**
   object in the Hierarchy.
3. In the Inspector, set **Endpoint Url** to `http://<your-pc-ip>:8000/sensors`
   and save the scene (Ctrl+S).

Important:

- **Do not use `localhost` or `127.0.0.1` for the headset.** On the Quest,
  `localhost` means the headset itself, not your PC.
- **The PC and the Quest must be on the same Wi-Fi network.** Guest networks
  and some university networks block device-to-device traffic. If the
  headset shows `OFFLINE`, try a phone hotspot or a home router.
  If your PC's firewall blocks incoming connections, allow port 8000.
- **Changing the URL needs a rebuild.** The value is saved in the scene and
  baked into the APK, so after changing it run **Build APK** again and
  reinstall.
- Your PC's IP can change after a reconnect. If the headset suddenly shows
  `OFFLINE`, check it again.

To use a real sensor, serve the same four JSON fields and point
**Endpoint Url** at it.

## 3. Open and test in the Unity editor

1. In Unity Hub, install **6000.6.10f1** with **Android Build Support**,
   including OpenJDK and Android SDK & NDK.
2. Choose **Add > Add project from disk** and select this folder.
3. Start `mock_server.py` (step 1) and set the URL (step 2).
4. Open `Assets/Dashboard.unity` and press Play. This shows a flat desktop
   view, not VR, and is enough to check the data flow.

The project is already configured for Quest with OpenXR. To regenerate the scene
and settings, run **Sensor Dashboard > Set Up Project**.

## 4. Run on Quest 3

1. Enable developer mode and wireless debugging on the headset.
2. Check that **Endpoint Url** uses your PC's current LAN IP (step 2).
3. Run **Sensor Dashboard > Build APK**.
4. Pair and install, using the addresses and code shown on the headset:

       ADB=~/Unity/Hub/Editor/6000.6.10f1/Editor/Data/PlaybackEngines/AndroidPlayer/SDK/platform-tools/adb
       $ADB pair <pairing-ip:port> <code>
       $ADB connect <main-ip:port>
       $ADB install -r Builds/SensorDashboard.apk
