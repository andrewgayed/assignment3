# Prototype 2: Energy Tiles & Perk Placement (Vanguard × Rampage)

**Design question:** how do specific perk placements on the map encourage players to strategize with the map?

## Setup
1. This folder goes in the project's `Assets/` (separate from Prototype 1; nothing there changes).
2. Unity menu: **Prototype → Create Tunnel Arena Scene (Prototype 2)**. It saves `Scenes/Tunnel_Arena.unity`.
3. Press **Play**.

## Controls
WASD move · Arrow keys shoot (4 directions, punch) · R restart

## What's on the map
- **One 100 × 100 walled arena** with a follow camera. The floor has big colored **tiles** with no walls; walk over them freely.
  The layout is generated from a seed (`layoutSeed` on **Arena**).
- **Red tiles** (10 × 10): a shot crossing one goes 2× faster and lives a bit longer.
- **Blue tiles** (10 × 10): a shot crossing one becomes 2.5× bigger.
  Each color works once per shot; a shot that crosses both turns purple (fast and big).
- **Green tiles** (energy bolt): step on one for 3 s of 2.5× fire rate and 1.6× move speed. Recharges in 6 s.
- **Shots** last 2.9 s and bounce once off the arena walls.
- **Enemies** (purple boxes) spawn 10–25 units from you and chase you. There are no coins: survive and defeat enemies.

## Playtest data (HUD)
Enemies defeated, hits taken, shots, **red-boosted shots**, **blue-boosted shots**, power-ups used.
Compare boosted vs total shots, and watch whether players position themselves to fire across tiles.

## Tuning (select **Arena** in the Inspector, or the Player while playing)
Arena size, layout seed, red/blue/green tile counts and sizes, tile gap, enemy spawn interval and max count,
tile multipliers (on each tile's `Zone`), boost strength (`TunnelPlayerBoost`), shot speed / lifetime / fire rate (`TunnelPlayerShooter`).
