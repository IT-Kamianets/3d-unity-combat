# AI.md: 3d-unity-combat (for coding agents)

`com.itkamianets.3d-unity-combat` is generic combat for games on the IT-Kamianets 3D Engine: hit points with
damage and death events, teams, melee cone and area attacks, and straight-flying projectiles. No classes, spells,
weapons, loot, experience, UI or networking: those are the game's. Namespace `ITKamianets.Engine.Combat`, one
Runtime assembly `ITKamianets.Engine.Combat` (no references; depends only on the Unity physics module), tests in
`Tests/Editor`. There is no `Editor/` folder. Unity 6000.6. Version in `package.json`. Used by several games; the
`3d-unity-feedback` package depends on it.

## Public API by file

| File | Public API |
| --- | --- |
| `Runtime/Health.cs` | `struct DamageInfo` (`Amount`, `Source`, `Point`, `Type`); `enum DamageOutcome { Ignored, Damaged, Killed }`; `interface IDamageable` (`Team`, `IsAlive`, `ApplyDamage(in DamageInfo)`); `sealed class Health : MonoBehaviour, IDamageable`: `MaxHealth`, `SetMax(value, refill)`, `Team`, `Current`, `Fraction`, `IsAlive`, `DamageTaken` (hit multiplier, default 1), `ApplyDamage`, `Heal`, `Restore`, events `Damaged(Health, DamageInfo)` and `Died(Health, DamageInfo)`. |
| `Runtime/CombatQueries.cs` | static `CombatQueries`: `FindInCone(origin, forward, range, halfAngleDegrees, attackerTeam, layerMask)`, `FindInRadius(center, radius, attackerTeam, layerMask)` (targets, no damage), `DamageInCone(...)`, `DamageInRadius(...)` (return the number hit). |
| `Runtime/Projectile.cs` | `sealed class Projectile : MonoBehaviour`: `Speed`, `Range`, `Radius`, `Team`, `Damage`, `Mask`, event `Hit(Projectile, Health)`, static `Launch(origin, direction, speed, range, radius, team, damage, colour, visual)`, static `MaterialFor(colour)`. |
| `Runtime/ITKamianets.Engine.Combat.asmdef` | The Runtime assembly. |
| `Tests/Editor/HealthTests.cs` | Edit-mode tests (NUnit through the Unity Test Framework) for damage, healing, cone and area attacks, maximum changes and shared projectile materials. |

## Usage rules

- Anything that can be hurt gets a `Health`. Queries and projectiles find targets by the `Health` component on or
  above a collider, so a target without one is never hit.
- A team is a plain number chosen by the game. `Health` does not decide who may hurt whom: queries and projectiles
  skip the attacker's own team and the dead. Every other rule (friendly fire, armour, scoring) is the game's.
- React to hits with `Damaged` and `Died`; use `ApplyDamage`'s `DamageOutcome` when the caller needs the result.
  `DamageInfo.Source` and `Type` are not used by the engine: they are for the game's own rules.
- For shields, guards and curses set `Health.DamageTaken` (0.4 takes 60% off); do not edit `DamageInfo.Amount` in
  every caller.
- Aim or telegraph with `FindInCone` / `FindInRadius`, which do not hurt anyone. Each target is hit once per attack.
- Keep the package free of classes, spells, weapons, loot, UI and networking, and of references to other
  `3d-unity-*` packages.

## Traps

- Cone attacks are judged on the ground plane (the forward vector's `y` is dropped), and anything almost touching
  the attacker is always in reach whatever the angle.
- `CombatQueries` reuse static buffers (at most 128 colliders), and `FindInCone` / `FindInRadius` return a shared
  list: copy it if you keep it across calls, and call them from the main thread only.
- `Health.MaxHealth` is never below 1; `SetMax(value, refill)` keeps a dead target dead, and `Restore()` makes it
  alive at full health. `Heal` does nothing to a dead target. A hit that scales to 0 through `DamageTaken` is
  `Ignored`.
- `Died` is raised once, instead of `Damaged` on the killing hit.
- A projectile flies through its own team and the dead, and is destroyed on the first enemy, on the world or at
  its range. It moves in `Update` with a non-allocating sphere cast (at most 32 hits per cast), so it depends on
  the frame rate for its step length, not for hitting. Without a `visual`, `Launch` makes a sphere with a material
  shared per colour (URP Lit, else Standard).
- The sources are indented with tabs; keep that.
- Every visible file or folder in this package needs its `.meta` with a unique guid, committed. Create C# files
  in Unity (it writes the `.meta`), or copy the guid format by hand and check with
  `node .release/check-package.mjs`. Never rename a file without its `.meta`: references use the guid.

## Verification honesty

CI does not run Unity (no license): C# is not compiled and `Tests/` do not run there. CI checks the changeset,
`package.json`, the `.meta` pairs and the release step. Compile and run the Test Runner (EditMode and PlayMode)
in Unity 6000.6 before opening a pull request and say so in it.

## Releasing

Not by hand. Add `.changeset/<topic>.md`; the owner merges; the "chore(release): publish" pull request bumps
`package.json` and writes `CHANGELOG.md`; merging it creates the tag `v<version>` and a GitHub release.
See `AGENTS.md` and `CONTRIBUTING.md`.
