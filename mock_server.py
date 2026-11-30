#!/usr/bin/env python3
"""Mock sensor endpoint: GET http://<this-pc>:8000/sensors"""
import json
import random
import threading
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer

# name: (current value, min, max, largest change per reading)
SENSORS = {
    "temperature": [22.0, 15.0, 32.0, 0.2],
    "humidity": [45.0, 20.0, 80.0, 0.5],
    "pressure": [1013.0, 980.0, 1040.0, 0.3],
    "airQuality": [40.0, 0.0, 200.0, 2.0],
}
lock = threading.Lock()


def read_sensors():
    with lock:
        for sensor in SENSORS.values():
            value, low, high, step = sensor
            sensor[0] = min(high, max(low, value + random.uniform(-step, step)))
        return {name: round(sensor[0], 1) for name, sensor in SENSORS.items()}


class Handler(BaseHTTPRequestHandler):
    def do_GET(self):
        if self.path != "/sensors":
            self.send_error(404)
            return
        body = json.dumps(read_sensors()).encode()
        self.send_response(200)
        self.send_header("Content-Type", "application/json")
        self.send_header("Content-Length", str(len(body)))
        self.end_headers()
        self.wfile.write(body)

    def log_message(self, *args):
        pass


if __name__ == "__main__":
    print("Serving http://0.0.0.0:8000/sensors (Ctrl+C to stop)")
    try:
        ThreadingHTTPServer(("0.0.0.0", 8000), Handler).serve_forever()
    except KeyboardInterrupt:
        pass
