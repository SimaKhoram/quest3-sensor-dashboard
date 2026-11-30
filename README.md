# Quest 3 Sensor Dashboard

A minimal Unity VR scene that polls a JSON endpoint once per second and shows
temperature, humidity, air pressure, and air quality.

## 1. Start the mock sensor

    python3 mock_server.py

It returns JSON from `http://<pc-ip>:8000/sensors`:

    {"temperature": 22.1, "humidity": 45.3, "pressure": 1013.2, "airQuality": 41.0}

The PC and Quest must be on the same Wi-Fi network. The server is reachable by
other devices on that network, so stop it when you are done.

## 2. Open in Unity

1. In Unity Hub, install **6000.6.10f1** with **Android Build Support**,
   including OpenJDK and Android SDK & NDK.
2. Choose **Add > Add project from disk** and select this folder.
3. Open `Assets/Dashboard.unity` and press Play to test without a headset.

The project is already configured for Quest with OpenXR. To regenerate the scene
and settings, run **Sensor Dashboard > Set Up Project**.

## 3. Run on Quest 3

1. Enable developer mode and wireless debugging on the headset.
2. Check that **Endpoint Url** on the `Sensor Dashboard` object uses your PC's
   current IP address.
3. Run **Sensor Dashboard > Build APK**.
4. Pair and install, using the addresses and code shown on the headset:

       ADB=~/Unity/Hub/Editor/6000.6.10f1/Editor/Data/PlaybackEngines/AndroidPlayer/SDK/platform-tools/adb
       $ADB pair <pairing-ip:port> <code>
       $ADB connect <main-ip:port>
       $ADB install -r Builds/SensorDashboard.apk

To use a real sensor, serve the same four JSON fields and change **Endpoint Url**.
