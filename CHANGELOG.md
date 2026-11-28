# Changelog

## 0.3.0

Fixes from the November 2026 code review:

- Projectiles share one material per colour and use a non-allocating cast with a hit point fallback.
- `Health.SetMax(value, refill)`; the maximum is never below 1. README: queries and projectiles find targets by `Health`.
- Engine dependencies are declared in `package.json`, so a registry resolves the whole tree.

## 0.2.0

- `Projectile`: a straight-flying attack that hurts the first enemy it meets.

## 0.1.0

- `Health`, `IDamageable`, `DamageInfo`, `CombatQueries` (melee cone and area attacks, teams).
