# Prototype 1: Ricochet Shooting, 3D (Vanguard × Rampage)

**Design question:** can a player's shots interact with the city (buildings) to change the shot's
direction through reflection, and do players start using bank shots?

## Setup (2 minutes)
1. Copy this whole `Prototype1_Ricochet` folder into the project's `Assets/`.
2. In Unity: menu **Prototype → Create Ricochet Arena Scene**. It creates and saves
   `Scenes/Ricochet_Arena.unity` and adds it to Build Settings.
3. Press **Play**.

No layers, tags, prefabs or art are needed: the 3D arena (ground, city blocks, targets, player, camera, light) is built in
code by `ArenaBootstrap` (select the **Arena** object to edit the layout in the Inspector).

## Controls
- **WASD**: move (8 directions)
- **Arrow keys**: shoot up / down / left / right (Vanguard-style)
- **R**: restart

## How the ricochet works (`RicochetBullet.cs`)
Each physics step the shot sweeps a small sphere along the ground plane (`Physics.SphereCastNonAlloc`). When it
touches a building or wall it mirrors its direction around the surface normal
(`Vector3.Reflect`, kept flat), so the angle in equals the angle out, then keeps going. It can bounce several
times in one step (corners) and never tunnels through thin walls. Targets are destroyed on contact;
hits after one or more bounces count as **bank shots** in the HUD.

## Tuning knobs (select the Player at runtime, or edit defaults in `PlayerShooter`)
| Field | Default | Try |
|---|---|---|
| `shotSpeed` | 14 | 8 (readable) / 22 (frantic) |
| `maxBounces` | 3 | 0 (no ricochet baseline), 1, -1 (unlimited) |
| `shotLifetime` | 4 s | 2 / 8 |
| `speedMultiplierPerBounce` | 1.0 | 1.2 (each bounce speeds up) |
| `canHitSelf` | off | on (risk: your own ricochets can hit you) |
| `fireCooldown` | 0.25 s | 0.1 / 0.5 |

## Playtest checklist (3 minutes)
- Record from the HUD: targets hit, bank-shot hits, best bounce chain, shots fired, self-hits.
- Ask: Did you aim off buildings on purpose? Could you predict where a shot would go?
- A/B: `maxBounces = 0` vs `3`. Does the ricochet make it more interesting, or just chaotic?

## Browser build
File → Build Settings → **Web/WebGL** → Build. Upload the build folder to itch.io (HTML, "played in
browser") or GitHub Pages to get a playtest link.
