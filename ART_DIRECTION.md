# DIFINDER Production Art Direction

## Approved visual identity
- Genre: 3D lane-based tower defense / tactical fortress defense.
- Primary style: premium stylized realism — hand-painted/cartoon readability with physically plausible lighting, material response, silhouette and proportions.
- Supporting influences: medieval fantasy, grounded military engineering, restrained sci-fi energy technology.
- Target: Unity 6.3 LTS, WebGL first; mobile-friendly asset budgets.
- Camera: elevated isometric/three-quarter strategy camera with clear battlefield readability.
- Palette: stone/iron/wood foundations; restrained gold faction accents; teal/ice/amber/red reserved for tower identities, team states and combat feedback.

## Art quality gates
- Production models must be actual imported meshes, not screenshots, billboards or primitive-only placeholders.
- Heroes and humanoid enemies require a consistent humanoid rig, idle, locomotion, attack, hit reaction and death clips.
- Towers require distinct silhouettes, articulated aiming pivots, muzzle/beam origins, upgrade stages and readable attack effects.
- Fortress and environment require modular walls, gate, towers, terrain, path edges, foliage, rocks, water, landmarks and controlled atmospheric depth.
- Every model must be checked for scale, origin/pivot, normals, materials, texture references, collider fit, polygon budget and LOD needs.
- Keep one shared material/texture budget where possible; avoid excessive draw calls and transparent overdraw in WebGL.
- VFX must communicate damage, slow, splash, impact and upgrade states without obscuring enemies or pathing.

## Approved source library
See [THIRD_PARTY_ASSETS.md](THIRD_PARTY_ASSETS.md) for the pinned CC0 source packs, SHA-256 verified import script, and integration rules:
- Kenney Tower Defense Kit, Castle Kit, Nature Kit, Medieval RTS, Toon Characters and Fantasy Town Kit.
- KinemIQ 35 CC0 humanoid animation clips, derived from Quaternius Universal Animation Library motion.

## Current implementation boundary
- The current procedural meshes are fallback blockout geometry only.
- The art import pipeline is committed, but the external binary packs must first be downloaded on the Windows project machine, imported by Unity, and committed to the working branch.
- The Unity Editor audit reports imported models, meshes, embedded clips, rig types and textures.
- No source asset is automatically assigned to a gameplay prefab before a human verifies its scale, pivot, orientation, skeleton and collider.
- Production Animator Controllers, retargeting, tower upgrade meshes, final VFX, UI polish, lighting pass, LODs and runtime performance tuning remain acceptance items.
- GitHub source checks do not prove Unity compilation, Play Mode, WebGL export or device performance.
