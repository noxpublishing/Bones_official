# Bones_official

`Bones_official` is the public open-source repository for **Bones**, a Windows-first Unreal Engine 5 action-RPG / monster-collector project with three switchable protagonists, turn-based combat, and a dark ritual-fantasy setting.

This public repository contains:

- the initial Unreal Engine 5 project scaffold
- the module layout for runtime, combat, save, protagonist, online, and editor code
- public-facing design and roadmap documents
- repository hygiene for open collaboration

This public repository intentionally excludes:

- credentials, secrets, tokens, and private infrastructure details
- internal agent instructions and operational notes
- confidential comparative research and sensitive business/legal material
- files that are not appropriate for a public Git repository

## Current State

The project is currently in the **foundation / vertical-slice setup** stage. The repository provides the first technical skeleton and public documentation needed to start implementation in an open way.

## Core Pillars

- Three protagonists who can be switched outside combat
- Turn-based battles with strong presentation and deterministic system rules
- A dark monster-binding fantasy world with distinct regions and creature ecosystems
- Data-driven systems that can scale beyond the first playable slice
- Windows-first production with a clean path toward future platform expansion

## Repository Layout

- `Bones.uproject` - Unreal Engine project definition
- `Config/` - base project configuration
- `Source/` - C++ targets and gameplay/editor modules
- `Docs/` - public project overview, roadmap, world, and system notes

## Getting Started

1. Install Unreal Engine 5.4 or newer.
2. Clone this repository.
3. Generate project files for your IDE.
4. Open `Bones.uproject`.
5. Build the editor target and start implementing the first slice systems.

## Initial Module Order

The intended implementation order is:

1. `BonesRuntime`
2. `BonesGAS`
3. `BonesCombat`
4. `BonesProtagonist`
5. `BonesSave`
6. `BonesOnline`

## License

This repository is published under the MIT License. See [LICENSE](LICENSE).
