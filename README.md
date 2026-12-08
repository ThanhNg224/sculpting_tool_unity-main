# Unity Sculpting Tool

A prototype for creating primitives and editing mesh shapes with a mouse
or experimental hand tracking.

## Open and try mouse sculpting

1. Install Unity **2022.3.45f1**, as pinned in
   [ProjectVersion.txt](ProjectSettings/ProjectVersion.txt).
2. Open the repository root in Unity Hub. After packages and assets import,
   open `Assets/Scenes/SampleScene.unity` and enter Play Mode.
3. Add a primitive, select it, enable sculpting mode, then drag over its
   surface with the left mouse button. Try Push and Pull, then Ctrl+Z to
   undo a stroke. In object mode the selection shortcuts are Q (select),
   W (move), E (rotate), R (scale), and Delete (remove).
4. The checked-in `app/` folder is a historical Windows build, not a fresh
   or signed release. Build from the Unity source and validate on the
   target platform if you need a distributable player.

## Optional hand-tracking experiment

The [Python camera sender](Assets/New%20folder%20%282%29/main.py) uses OpenCV,
cvzone and MediaPipe. It passes the first detected hand's 21 landmark triplets
as a UTF-8 list to the Unity scene on localhost UDP port **5052**. The sender
needs an available webcam and permission to use it. With those dependencies
installed, run `python3 "Assets/New folder (2)/main.py" --camera 0` and press Q
or Esc to stop. Camera and dependency versions have not been validated together.
It is not required to
review the source or use the mouse-driven sculpting controls. No webcam or
Unity Play Mode test is covered by the metadata check. Do not expose this
prototype listener to untrusted networks.

## Verify the checkout

```sh
python3 tools/check_unity_project.py
python3 -m unittest discover -s tools
```

This verifies the Editor pin, startup scene path/GUID and direct package
lock entries. The tests cover the camera sender packet format without opening a
webcam. These checks do not compile the project or validate platform-specific
native plugins. The imported assets and historical binaries are unchanged;
see their original notices, including the [OpenCV+Unity notices](Assets/OpenCV%2BUnity/Documentation/Third-Party%20Licenses.txt).
