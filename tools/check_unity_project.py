#!/usr/bin/env python3
"""Validate the committed Unity project metadata without a licensed editor."""
import json
from pathlib import Path
import re

ROOT = Path(__file__).resolve().parents[1]
STARTUP_SCENE = 'Assets/Scenes/SampleScene.unity'
SCENE_ENTRY = re.compile(
    r"^  - enabled: ([01])\n    path: (Assets/[^\n]+\.unity)\n    guid: ([a-f0-9]{32})$",
    re.MULTILINE,
)


def check_project(root=ROOT):
    version = (root / 'ProjectSettings/ProjectVersion.txt').read_text(
        encoding='utf-8-sig'
    )
    editor = re.search(r'^m_EditorVersion: (\d+\.\d+\.\d+[abfp]\d+)$', version, re.M)
    if not editor:
        raise ValueError('ProjectVersion.txt has no valid pinned Editor release')

    assets = root / 'ProjectSettings/EditorBuildSettings.asset'
    text = assets.read_text(encoding='utf-8-sig')
    scene_text = text.split('  m_Scenes:\n', 1)[1].split('  m_configObjects:', 1)[0]
    rows = SCENE_ENTRY.findall(scene_text)
    if len(rows) != scene_text.count('  - enabled:'):
        raise ValueError('A build scene entry is missing a valid path or GUID')
    enabled = [path for state, path, _ in rows if state == '1']
    if not enabled or enabled[0] != STARTUP_SCENE:
        raise ValueError(f'First enabled build scene must be {STARTUP_SCENE}')
    if len({p for _, p, _ in rows}) != len(rows):
        raise ValueError('Build scene paths must be unique')

    for _, path, guid in rows:
        scene = root / path
        meta = scene.with_suffix('.unity.meta')
        if not scene.is_file():
            raise ValueError(f'Missing build scene: {path}')
        if not re.search(rf'^guid: {guid}$', meta.read_text(encoding='utf-8-sig'), re.M):
            raise ValueError(f'Build settings GUID does not match {path}.meta')

    def dependencies(path):
        return json.loads((root / path).read_text(encoding='utf-8-sig'))['dependencies']

    manifest = dependencies('Packages/manifest.json')
    lock = dependencies('Packages/packages-lock.json')
    stale = [name for name, rev in manifest.items() if lock.get(name, {}).get('version') != rev]
    if stale:
        raise ValueError(f'Direct dependencies missing or stale in package lock: {", ".join(stale)}')
    return editor.group(1), len(rows), len(manifest)


if __name__ == '__main__':
    try:
        editor, scenes, packages = check_project()
    except (IndexError, KeyError, OSError, ValueError) as error:
        raise SystemExit(f'Unity metadata check failed: {error}') from error
    print(f'Unity {editor}: {scenes} build scene GUID(s), {packages} direct lock entries verified.')
