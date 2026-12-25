"""Capture et commandes Win32, limitées à la fenêtre au premier plan de Wrath.exe."""

import ctypes as ct
from ctypes import wintypes as wt
from dataclasses import dataclass
from pathlib import Path
import struct
import time
import zlib

from basalt_client import Blocked


KEYS = {"esc": 0x1B, "space": 0x20, "tab": 9, "enter": 13,
        "i": 0x49, "c": 0x43, "m": 0x4D, "j": 0x4A}


def png_rgb(width, height, rgb):
    def chunk(tag, data):
        return (struct.pack(">I", len(data)) + tag + data
                + struct.pack(">I", zlib.crc32(tag + data)))

    stride = width * 3
    rows = b"".join(b"\0" + rgb[start:start + stride] for start in range(0, len(rgb), stride))
    return (b"\x89PNG\r\n\x1a\n" + chunk(b"IHDR", struct.pack(">IIBBBBB", width, height, 8, 2, 0, 0, 0))
            + chunk(b"IDAT", zlib.compress(rows)) + chunk(b"IEND", b""))


@dataclass(frozen=True)
class Frame:
    rect: tuple
    width: int
    height: int
    rgb: bytes

    def png(self):
        return png_rgb(self.width, self.height, self.rgb)

    def drifted(self, other):
        if (self.rect, self.width, self.height) != (other.rect, other.width, other.height):
            return True
        # Échantillon de pixels. Tolère les petites animations du HUD.
        old, new = self.rgb[::39], other.rgb[::39]
        changed = sum(abs(left - right) > 40 for left, right in zip(old, new))
        return changed > len(old) * 0.18

    def desktop_point(self, x, y):
        left, top, width, height = self.rect
        return (left + int(x * (width - 1) / 1000), top + int(y * (height - 1) / 1000))


class Mouse(ct.Structure):
    _fields_ = [("dx", wt.LONG), ("dy", wt.LONG), ("data", wt.DWORD),
                ("flags", wt.DWORD), ("time", wt.DWORD), ("extra", ct.c_size_t)]


class Keyboard(ct.Structure):
    _fields_ = [("vk", wt.WORD), ("scan", wt.WORD), ("flags", wt.DWORD),
                ("time", wt.DWORD), ("extra", ct.c_size_t)]


class InputData(ct.Union):
    _fields_ = [("mouse", Mouse), ("keyboard", Keyboard)]


class Input(ct.Structure):
    _fields_ = [("kind", wt.DWORD), ("data", InputData)]


def bind(dll, name, result, *args):
    call = getattr(dll, name)
    call.argtypes = args
    call.restype = result
    return call


class Window:
    def __init__(self, path):
        if not hasattr(ct, "WinDLL"):
            raise Blocked("Le pilote interactif nécessite un bureau Windows.")
        self.exe = path.resolve(strict=True)
        self.target = None
        user = ct.WinDLL("user32", use_last_error=True)
        gdi = ct.WinDLL("gdi32", use_last_error=True)
        kernel = ct.WinDLL("kernel32", use_last_error=True)
        bind(user, "SetProcessDpiAwarenessContext", wt.BOOL, wt.HANDLE)(wt.HANDLE(-4))
        self.foreground = bind(user, "GetForegroundWindow", wt.HWND)
        self.owner = bind(user, "GetWindowThreadProcessId", wt.DWORD, wt.HWND, ct.POINTER(wt.DWORD))
        self.minimized = bind(user, "IsIconic", wt.BOOL, wt.HWND)
        self.client_rect = bind(user, "GetClientRect", wt.BOOL, wt.HWND, ct.POINTER(wt.RECT))
        self.screen_point = bind(user, "ClientToScreen", wt.BOOL, wt.HWND, ct.POINTER(wt.POINT))
        self.window_at = bind(user, "WindowFromPoint", wt.HWND, wt.POINT)
        self.root = bind(user, "GetAncestor", wt.HWND, wt.HWND, wt.UINT)
        self.metric = bind(user, "GetSystemMetrics", ct.c_int, ct.c_int)
        self.cursor = bind(user, "SetCursorPos", wt.BOOL, ct.c_int, ct.c_int)
        self.send = bind(user, "SendInput", wt.UINT, wt.UINT, ct.POINTER(Input), ct.c_int)
        self.open_process = bind(kernel, "OpenProcess", wt.HANDLE, wt.DWORD, wt.BOOL, wt.DWORD)
        self.close = bind(kernel, "CloseHandle", wt.BOOL, wt.HANDLE)
        self.image_name = bind(kernel, "QueryFullProcessImageNameW", wt.BOOL,
                               wt.HANDLE, wt.DWORD, wt.LPWSTR, ct.POINTER(wt.DWORD))
        self.get_dc = bind(user, "GetDC", wt.HDC, wt.HWND)
        self.release_dc = bind(user, "ReleaseDC", ct.c_int, wt.HWND, wt.HDC)
        self.compatible_dc = bind(gdi, "CreateCompatibleDC", wt.HDC, wt.HDC)
        self.delete_dc = bind(gdi, "DeleteDC", wt.BOOL, wt.HDC)
        self.bitmap = bind(gdi, "CreateCompatibleBitmap", wt.HBITMAP, wt.HDC, ct.c_int, ct.c_int)
        self.delete_object = bind(gdi, "DeleteObject", wt.BOOL, wt.HANDLE)
        self.select = bind(gdi, "SelectObject", wt.HANDLE, wt.HDC, wt.HANDLE)
        self.scale = bind(gdi, "StretchBlt", wt.BOOL, wt.HDC, *([ct.c_int] * 4),
                          wt.HDC, *([ct.c_int] * 4), wt.DWORD)
        self.pixels = bind(gdi, "GetDIBits", ct.c_int, wt.HDC, wt.HBITMAP, wt.UINT, wt.UINT,
                           ct.c_void_p, ct.c_void_p, wt.UINT)

    def active_rect(self):
        hwnd = self.foreground()
        pid = wt.DWORD()
        if not hwnd or not self.owner(hwnd, ct.byref(pid)) or self.minimized(hwnd):
            raise Blocked("Mets la fenêtre du jeu au premier plan.")
        target = (hwnd, pid.value)
        if self.target != target:
            if self.target is not None:
                raise Blocked("La fenêtre de test a perdu le premier plan.")
            handle = self.open_process(0x1000, False, pid.value)
            if not handle:
                raise Blocked("Impossible d'identifier le programme au premier plan.")
            try:
                label = ct.create_unicode_buffer(32768)
                size = wt.DWORD(len(label))
                if not self.image_name(handle, 0, label, ct.byref(size)) or Path(label.value) != self.exe:
                    raise Blocked("La fenêtre au premier plan n'appartient pas au Wrath.exe choisi.")
            finally:
                self.close(handle)
        client, origin = wt.RECT(), wt.POINT(0, 0)
        if not self.client_rect(hwnd, ct.byref(client)) or not self.screen_point(hwnd, ct.byref(origin)):
            raise Blocked("Zone cliente WOTR indisponible.")
        x, y, width, height = origin.x, origin.y, client.right, client.bottom
        left, top = self.metric(76), self.metric(77)
        if (width < 400 or height < 300 or x < left or y < top
                or x + width > left + self.metric(78) or y + height > top + self.metric(79)):
            raise Blocked("Place la fenêtre WOTR entièrement sur le bureau, en mode fenêtré.")
        for px, py in ((x + 4, y + 4), (x + width - 5, y + 4), (x + width // 2, y + height // 2),
                       (x + 4, y + height - 5), (x + width - 5, y + height - 5)):
            if self.root(self.window_at(wt.POINT(px, py)), 2) != hwnd:
                raise Blocked("Une autre fenêtre recouvre WOTR.")
        self.target = target
        return x, y, width, height

    def wait_for_game(self, seconds):
        deadline = time.monotonic() + seconds
        while True:
            try:
                self.active_rect()
                return
            except Blocked:
                if time.monotonic() >= deadline:
                    raise
                time.sleep(0.25)

    def capture(self):
        rect = self.active_rect()
        x, y, source_width, source_height = rect
        factor = min(1, 960 / source_width, 720 / source_height)
        width, height = int(source_width * factor), int(source_height * factor)
        screen = self.get_dc(None)
        if not screen:
            raise Blocked("Bureau Windows indisponible.")
        memory = self.compatible_dc(screen)
        bitmap = self.bitmap(screen, width, height)
        try:
            if not memory or not bitmap:
                raise Blocked("Allocation de la capture Windows impossible.")
            previous = self.select(memory, bitmap)
            if not previous or previous == ct.c_size_t(-1).value:
                raise Blocked("Impossible de sélectionner le bitmap de capture.")
            try:
                if not self.scale(memory, 0, 0, width, height, screen, x, y, source_width, source_height,
                                  0x00CC0020):  # SRCCOPY
                    raise Blocked("Capture de la fenêtre WOTR impossible.")
            finally:
                self.select(memory, previous)
            info = ct.create_string_buffer(struct.pack("<IiiHHIIiiII", 40, width, -height,
                                                       1, 32, 0, 0, 0, 0, 0, 0))
            data = (ct.c_ubyte * (width * height * 4))()
            if self.pixels(memory, bitmap, 0, height, data, info, 0) != height:
                raise Blocked("Capture WOTR incomplète.")
        finally:
            if bitmap:
                self.delete_object(bitmap)
            if memory:
                self.delete_dc(memory)
            self.release_dc(None, screen)
        if self.active_rect() != rect:
            raise Blocked("La fenêtre a bougé pendant la capture.")
        rgb = bytearray(width * height * 3)
        raw = bytes(data)
        rgb[0::3], rgb[1::3], rgb[2::3] = raw[2::4], raw[1::4], raw[0::4]
        if max(rgb) < 6:
            raise Blocked("Capture noire. Vérifie le chargement et le mode fenêtré.")
        return Frame(rect, width, height, bytes(rgb))

    def input_event(self, event):
        if self.send(1, ct.byref(event), ct.sizeof(Input)) != 1:
            raise Blocked("Windows n'a pas transmis toute la commande.")

    def tap(self, down, up):
        self.input_event(down)
        try:
            time.sleep(0.08)
        finally:
            self.input_event(up)

    def act(self, action, frame):
        if self.active_rect() != frame.rect:
            raise Blocked("La fenêtre a bougé avant la commande.")
        kind = action["action"]
        if kind == "wait":
            time.sleep(action["seconds"])
            return
        if kind == "key":
            key = KEYS[action["key"]]
            self.tap(Input(1, InputData(keyboard=Keyboard(key))),
                     Input(1, InputData(keyboard=Keyboard(key, 0, 2))))
            return
        x, y = frame.desktop_point(action["x"], action["y"])
        if self.root(self.window_at(wt.POINT(x, y)), 2) != self.target[0]:
            raise Blocked("La cible du pointeur est hors de la fenêtre WOTR.")
        if not self.cursor(x, y):
            raise Blocked("Positionnement du pointeur impossible.")
        if self.active_rect() != frame.rect:
            raise Blocked("La fenêtre a bougé avant l'injection.")
        if kind == "click":
            self.tap(Input(0, InputData(mouse=Mouse(0, 0, 0, 2))),
                     Input(0, InputData(mouse=Mouse(0, 0, 0, 4))))
        elif kind == "scroll":
            self.input_event(Input(0, InputData(mouse=Mouse(0, 0, action["notches"] * 120, 0x800))))
