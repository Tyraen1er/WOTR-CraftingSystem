"""Vérifications reproductibles sans WOTR, ni modèle, ni dépendance externe."""

import base64
from contextlib import contextmanager
import ctypes
from ctypes import wintypes
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer
import json
from pathlib import Path
import sys
import tempfile
import threading
import unittest
from unittest.mock import patch

from basalt_client import Basalt, Blocked
from run_tests import Report, copy_fixture, load_scenarios, parse_action, run_scenario, vision_probe
from wotr_window import Frame, Window, bind, png_rgb


MODEL = "Mistral-5-Nano-Preview MXFP4"


@contextmanager
def basalt_double(replies, *, vision=True, model=MODEL):
    sent = []

    class Handler(BaseHTTPRequestHandler):
        def log_message(self, *_):
            pass

        def respond(self, payload):
            body = json.dumps(payload).encode("utf-8")
            self.send_response(200)
            self.send_header("Content-Length", str(len(body)))
            self.end_headers()
            self.wfile.write(body)

        def do_GET(self):
            if self.path == "/health":
                self.respond({"loaded": True, "images": vision, "model": model})
            elif self.path == "/v1/models":
                self.respond({"data": [{"id": model}]})
            else:
                self.send_error(404)

        def do_POST(self):
            if self.path != "/v1/chat/completions" or not replies:
                self.send_error(400)
                return
            sent.append(json.loads(self.rfile.read(int(self.headers["Content-Length"]))))
            self.respond({"choices": [{"message": {"content": json.dumps(replies.pop(0))}}]})

    with ThreadingHTTPServer(("127.0.0.1", 0), Handler) as server:
        worker = threading.Thread(target=server.serve_forever)
        worker.start()
        try:
            yield Basalt(server.server_port), sent
        finally:
            server.shutdown()
            worker.join()


class FixtureWindow:
    def __init__(self, *, drift=False):
        self.calls = 0
        self.commands = []
        self.drift = drift

    def capture(self):
        self.calls += 1
        pixels = bytes([200] if self.drift and self.calls % 2 == 0 else [30]) * 144
        return Frame((10, 20, 800, 600), 8, 6, pixels)

    def act(self, action, frame):
        self.commands.append((action, frame))


OBSERVATION = {"status": "PASS", "evidence": "Atelier de Wilcer, recette de carquois de feu visible."}


class HarnessTests(unittest.TestCase):
    def test_scenarios(self):
        self.assertIn("smoke-atelier", load_scenarios())
        self.assertIn("d9-repos", load_scenarios())

    def test_limits(self):
        for raw in ('{"action":"key","key":"f5"}', '{"action":"click","x":1001,"y":44}',
                    '{"action":"hover","x":true,"y":44}', '{"action":"scroll","x":4,"y":5,"notches":0}',
                    '{"action":"shell"}', '{"action":"wait","seconds":999}'):
            with self.subTest(raw=raw), self.assertRaises(Blocked):
                parse_action(raw, ["esc"])
        self.assertEqual(parse_action('{"action":"key","key":"esc"}', ["esc"])["key"], "esc")

    def test_png_and_coordinate_mapping(self):
        frame = Frame((-800, 20, 800, 600), 8, 6, bytes([20] * 144))
        self.assertEqual(frame.desktop_point(1000, 1000), (-1, 619))
        self.assertEqual(frame.png(), png_rgb(8, 6, frame.rgb))
        self.assertTrue(frame.png().startswith(b"\x89PNG\r\n\x1a\n"))

    def test_wrong_model_or_no_vision(self):
        for kwargs in ({"vision": False}, {"model": "other-model"}):
            with basalt_double([], **kwargs) as (client, sent):
                with self.assertRaises(Blocked):
                    client.connect()
                self.assertEqual(sent, [])

    @unittest.skipUnless(sys.platform == "win32", "GDI disponible uniquement sous Windows")
    def test_native_capture_from_test_bitmap(self):
        driver = Window(Path(sys.executable))
        desktop = driver.get_dc(None)
        if not desktop:
            self.skipTest("Aucun bureau graphique accessible")
        delete = driver.delete_dc
        memory = driver.compatible_dc(desktop)
        bitmap = driver.bitmap(desktop, 800, 600)
        old = driver.select(memory, bitmap)
        try:
            gdi = ctypes.WinDLL("gdi32", use_last_error=True)
            fill = bind(gdi, "PatBlt", wintypes.BOOL, wintypes.HDC, *([ctypes.c_int] * 4), wintypes.DWORD)
            self.assertTrue(fill(memory, 0, 0, 800, 600, 0x00FF0062))  # WHITENESS
            with (patch.object(driver, "get_dc", return_value=memory),
                  patch.object(driver, "release_dc"),
                  patch.object(driver, "active_rect", return_value=(0, 0, 800, 600))):
                frame = driver.capture()
            self.assertEqual(frame.rgb, b"\xff" * (800 * 600 * 3))
        finally:
            driver.select(memory, old)
            driver.delete_object(bitmap)
            delete(memory)
            driver.release_dc(None, desktop)

    def test_probe_sends_image(self):
        with basalt_double([{"left": "red", "right": "blue"}]) as (client, sent):
            self.assertEqual(client.connect(), MODEL)
            vision_probe(client)
            message = sent[0]["messages"][1]["content"]
            self.assertTrue(base64.b64decode(message[1]["image_url"]["url"].split(",")[1]).startswith(b"\x89PNG"))
            self.assertNotIn("red", message[0]["text"])

    def test_fixture_does_not_overwrite(self):
        with tempfile.TemporaryDirectory() as directory:
            source, clone = (Path(directory) / file for file in ("source.zks", "clone.zks"))
            source.write_bytes(b"fixture")
            copy_fixture(source, clone)
            self.assertEqual(clone.read_bytes(), b"fixture")
            clone.write_bytes(b"changed")
            with self.assertRaises(FileExistsError):
                copy_fixture(source, clone)
            self.assertEqual(source.read_bytes(), b"fixture")
            self.assertEqual(clone.read_bytes(), b"changed")

    def run_case(self, replies, window, turns=4):
        with (tempfile.TemporaryDirectory() as directory, basalt_double(replies) as (client, sent),
              patch("run_tests.time.sleep")):
            base = Path(directory)
            log = base / "Player.log"
            log.write_text("[CraftingSystem] Active.", encoding="utf-8")
            report = Report(base, "smoke-atelier")
            client.connect()
            result = run_scenario(client, window, load_scenarios()["smoke-atelier"], "", log, report, turns)
            records = [json.loads(line) for line in (report.path / "events.jsonl").read_text(
                encoding="utf-8").splitlines()]
            self.assertTrue((report.path / result[-1]["image"]).is_file())
            return result, records, sent

    def test_full_loop_and_confirmation(self):
        window = FixtureWindow()
        result, records, sent = self.run_case([
            {"action": "click", "x": 20, "y": 45}, {"action": "finish", **OBSERVATION}, OBSERVATION
        ], window)
        self.assertEqual(len(window.commands), 1)
        self.assertEqual(result[-1]["status"], "PASS")
        self.assertTrue(any("review" in row for row in records))
        self.assertEqual(len(sent), 3)

    def test_conflicting_confirmation_blocks(self):
        result, _, _ = self.run_case([{"action": "finish", **OBSERVATION},
                                      {"status": "BLOQUÉ", "evidence": "Liste illisible."}], FixtureWindow())
        self.assertEqual(result[-1]["status"], "BLOQUÉ")

    def test_screen_change_does_not_click(self):
        window = FixtureWindow(drift=True)
        result, records, _ = self.run_case([{"action": "click", "x": 20, "y": 45},
                                           {"action": "finish", "status": "BLOQUÉ", "evidence": "Écran instable."}],
                                          window)
        self.assertEqual(window.commands, [])
        self.assertTrue(any("skipped" in row for row in records))
        self.assertEqual(result[-1]["status"], "BLOQUÉ")

    def test_driver_input_guards_and_events(self):
        frame = FixtureWindow().capture()
        driver = Window.__new__(Window)
        driver.target = (123, 456)
        driver.active_rect = lambda: frame.rect
        driver.window_at = lambda point: 999
        driver.root = lambda hwnd, ancestor: hwnd
        driver.cursor = unittest.mock.Mock(return_value=True)
        driver.input_event = unittest.mock.Mock()
        action = {"action": "click", "x": 1000, "y": 1000}
        with self.assertRaises(Blocked):
            driver.act(action, frame)
        driver.cursor.assert_not_called()
        driver.input_event.assert_not_called()

        driver.window_at = lambda point: 123
        with patch("wotr_window.time.sleep"):
            driver.act(action, frame)
        driver.cursor.assert_called_once_with(809, 619)
        self.assertEqual(
            [call.args[0].data.mouse.flags for call in driver.input_event.call_args_list],
            [2, 4],
        )


if __name__ == "__main__":
    unittest.main()
