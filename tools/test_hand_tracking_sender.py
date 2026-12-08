"""Verify the sender's wire format without opening a camera."""
import importlib.util
import json
from pathlib import Path
import unittest

SCRIPT = Path(__file__).resolve().parents[1] / 'Assets/New folder (2)/main.py'
SPEC = importlib.util.spec_from_file_location('sender', SCRIPT)
SENDER = importlib.util.module_from_spec(SPEC)
SPEC.loader.exec_module(SENDER)


class HandPacketTests(unittest.TestCase):
    def test_twenty_one_xyz_landmarks_with_flipped_y(self):
        packet = SENDER.encode_landmarks([(12, 34, -5)] * 21, 720)
        self.assertEqual(json.loads(packet.decode('utf-8')), [12, 686, -5] * 21)

    def test_rejects_partial_hands(self):
        self.assertIsNone(SENDER.encode_landmarks([(1, 2, 3)] * 20, 720))
        self.assertIsNone(SENDER.encode_landmarks([(1, 2)] * 21, 720))

    def test_rejects_nonfinite_coordinates(self):
        self.assertIsNone(SENDER.encode_landmarks([(1, float('nan'), 3)] * 21, 720))
