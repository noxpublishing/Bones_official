# Systems Overview

## Architecture Direction

The project is organized into focused Unreal Engine modules:

- `BonesRuntime` for shared runtime contracts
- `BonesGAS` for gameplay ability foundations
- `BonesCombat` for battle flow and deterministic combat logic
- `BonesProtagonist` for protagonist state and switching
- `BonesSave` for persistence and version-safe save structures
- `BonesOnline` for service-facing abstractions
- `BonesEditor` for editor-only extensions

## Technical Priorities

1. Deterministic combat core
2. Stable save/load path
3. Clear protagonist state ownership
4. Expandable module boundaries
5. Production-grade repository hygiene from the beginning
