# DIFINDER Hybrid Art Direction

## Approved direction
- Primary identity: Stylized.
- Supporting influences: Realistic, Low-Poly, and Sci-Fi.
- Detail target: High.
- Scope: All gameplay and environment assets.
- Runtime target: Unity 6.3 LTS (6000.3.0f1), WebGL first, then PWA.

## Visual rules
- Keep silhouettes readable at gameplay camera distance.
- Use realistic material cues and restrained surface detail; avoid noisy micro-detail.
- Use low-poly topology and shared materials where possible to protect WebGL performance.
- Reserve emissive colors and energy effects for advanced towers, projectiles, and enemy weak points.
- Maintain consistent scale, pivot conventions, and child-mesh construction so gameplay root transforms and colliders remain stable.

## Current procedural asset coverage
- Four tower variants: MachineGun, Ice, Rocket, Laser.
- Two heroes: Commando and Sniper.
- One basic enemy.
- Bullet and rocket projectile visuals.
- Fortress/base visual.
- Materials are created as Unity Material assets under Assets/Resources/DIFINDER/Materials by the Editor bootstrap.

## Verification boundary
The procedural builder and bootstrap integration are source-controlled. Unity Editor generation, prefab serialization, compilation, Play Mode, WebGL build, browser smoke test, and persistence across browser restarts remain pending until a Unity 6.3 Editor/Build Automation run completes successfully.
