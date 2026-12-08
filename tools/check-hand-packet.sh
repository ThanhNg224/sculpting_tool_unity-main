#!/bin/sh
set -eu
cd "$(dirname "$0")/.."
fixture="$(mktemp)"
trap 'rm -f "$fixture"' EXIT HUP INT TERM
PYTHONDONTWRITEBYTECODE=1 python3 - "$fixture" <<'PY'
import importlib.util
from pathlib import Path
import sys

sender = Path("Assets/New folder (2)/main.py")
spec = importlib.util.spec_from_file_location("sender", sender)
module = importlib.util.module_from_spec(spec)
spec.loader.exec_module(module)
packet = module.encode_landmarks([(12.5, 34, -5)] * 21, 720)
Path(sys.argv[1]).write_bytes(packet)
PY
dotnet run --project tools/hand-packet-tests/HandPacketTests.csproj -- "$fixture"
