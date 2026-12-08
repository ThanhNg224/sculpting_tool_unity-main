# Unity Sculpting Tool

A Unity prototype for creating simple 3D shapes and editing their surfaces. Mouse sculpting is the main workflow. An optional Python sender supplies hand landmarks for the tracking experiment.

## What is in the project

- [Primitive creation](Assets/Scripts/ShapeCreator.cs) provides shapes such as cubes, spheres and cylinders.
- The [object selector](Assets/Scripts/ObjectSelector.cs) supports selecting, moving, rotating, scaling and deleting objects.
- The [sculpting brush](Assets/Scripts/SculptingTool.cs) supports Push, Pull, Grab, Pinch and Smooth, with undo for sculpting strokes.
- The [camera sender](Assets/New%20folder%20%282%29/main.py) sends the first detected hand’s 21 landmark triplets to the scene over localhost UDP port **5052**.

## Run in Unity

1. Install Unity **2022.3.45f1**, matching [the editor pin](ProjectSettings/ProjectVersion.txt).
2. Open the repository root in Unity Hub. After packages and assets import, open [SampleScene.unity](Assets/Scenes/SampleScene.unity) and enter Play Mode.
3. Add a primitive, select it, enable sculpting mode, then drag over its surface with the left mouse button. Try Push and Pull, then use **Ctrl+Z** to undo a stroke.
4. In object mode, use **Q** to select, **W** to move, **E** to rotate, **R** to scale, and **Delete** to remove an object.

### Optional webcam setup

The sender needs a webcam and Python with OpenCV, cvzone and MediaPipe. These packages and a camera have not been tested together in this environment. With them installed, run:

```sh
python3 "Assets/New folder (2)/main.py" --camera 0
```

Press **Q** or **Esc** to stop. You do not need the sender for mouse editing. Keep the prototype listener off untrusted networks.

## Verification and builds

```sh
python3 tools/check_unity_project.py
python3 -m unittest discover -s tools
# Optional receiver check, requires the .NET 8 SDK:
sh tools/check-hand-packet.sh
```

[CI](.github/workflows/project-check.yml) checks scene and package metadata, and tests the sender’s packet format without a camera. The optional .NET check feeds a real Python-generated packet and rejected cases to the same parser used by Unity, then checks pose updates with test-only substitutes for Unity objects. It does not test webcam tracking, Unity Play Mode, native plugins, or a player build. The checked-in `app/` folder is a historical Windows build, not a fresh or signed release. Build from the Unity source and validate on the target platform before distributing it.

Imported assets retain their original notices, including the [OpenCV+Unity third-party licenses](Assets/OpenCV%2BUnity/Documentation/Third-Party%20Licenses.txt).
