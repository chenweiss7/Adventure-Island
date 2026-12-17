# Adventure Island

A two-level Unity 2D platformer by Chen Weiss. Collect fruit to maintain energy, break eggs for rewards, and switch between weapons and animal abilities.

## Source code edition

This portfolio repository contains 92 C# scripts from the Unity 2022.3.39f1 project. Scenes, prefabs, art and third-party assets are excluded. The scripts require Unity and the original project dependencies, including VContainer. This repository is for code review and cannot run standalone.

## Code tour

| System | Implementation |
| --- | --- |
| Enemy behavior | [Movement and attack strategies](Assets/Scripts/Enemies/Strategies) keep enemy movement separate from attacks. |
| Combat | [PlayerAttack](Assets/Scripts/Player/PlayerAttack.cs) selects the current ride or weapon as the attacker. |
| Reuse | [Projectile pools](Assets/Scripts/Pools) manage projectiles for weapons and enemies. |
| Collectibles | [RewardFactory](Assets/Scripts/RewardFactory.cs) constructs rewards. |
| Energy | [Energy system](Assets/Scripts/EnergySystem) separates model, view and controller. |
| Dependency injection | [GameLifetimeScope](Assets/Scripts/VContainer/GameLifeTimeScope.cs) wires dependencies through VContainer. |

This is an academic project. Third-party art, fonts and packages remain subject to their respective owners' rights and licenses.
