# 컴포넌트 지도

`Tools/ComponentMap`이 2026-12-01에 만든 기록이다. 판정 기준은 `Tools/ComponentMap/README.md`에 있다.

필드마다 세 축을 판정하고, 한 컴포넌트 안에서 필드끼리 판정이 다르면 **섞인 컴포넌트**로 본다.

- 누가 넣나: 에디터(직렬화되는 필드) / 코드
- 누가 읽나: 필드를 읽는 곳이 Logic(`Systems`·`Utilities`) / View(`Presentation`·`UserInterface`) / 둘 다 / Core만 / 없음
- 바뀌나: Logic이 생성(`~SpawnSystem`) 밖에서 필드에 쓰면 바뀜

컴포넌트 72개 중 섞인 것 15개, 섞이지 않은 것 57개.

## 섞인 컴포넌트

### `ArcProjectileMotionComponent`

섞인 축: 바뀌나

| 필드 | 누가 넣나 | 누가 읽나 | 바뀌나 |
|---|---|---|---|
| `launchPosition` | 코드 | Logic | 안 바뀜 |
| `targetPosition` | 코드 | Logic | 안 바뀜 |
| `elapsedTicks` | 코드 | Logic | 바뀜 |
| `isResting` | 코드 | Logic | 바뀜 |

통째로 바뀌는 곳: `Systems/Projectile/ProjectileSystem.cs`

<details>
<summary>근거: 필드를 읽는 파일과 바꾸는 파일</summary>

- `launchPosition`
  - 읽는 곳: `Systems/Projectile/ProjectileSystem.cs`
  - 바꾸는 곳: 없음
- `targetPosition`
  - 읽는 곳: `Systems/Projectile/ProjectileSystem.cs`
  - 바꾸는 곳: 없음
- `elapsedTicks`
  - 읽는 곳: `Systems/Projectile/ProjectileSystem.cs`
  - 바꾸는 곳: `Systems/Projectile/ProjectileSystem.cs`
- `isResting`
  - 읽는 곳: `Systems/Projectile/ProjectileHitSystem.cs`, `Systems/Projectile/ProjectileSystem.cs`
  - 바꾸는 곳: `Systems/Projectile/ProjectileSystem.cs`

</details>

### `CombatComponent`

섞인 축: 누가 읽나

| 필드 | 누가 넣나 | 누가 읽나 | 바뀌나 |
|---|---|---|---|
| `level` | 코드 | 둘 다 | 안 바뀜 |
| `attackDamage` | 코드 | Logic | 안 바뀜 |

<details>
<summary>근거: 필드를 읽는 파일과 바꾸는 파일</summary>

- `level`
  - 읽는 곳: `Presentation/ViewSystems/EnemyHealthGaugeViewSystem.cs`, `Systems/Action/EnemyDeathEndSystem.cs`, `Systems/Vitals/DamageSystem.cs`
  - 바꾸는 곳: 없음
- `attackDamage`
  - 읽는 곳: `Systems/Action/EnemyAttackStateSystem.cs`
  - 바꾸는 곳: 없음

</details>

### `EnemyAttackComponent`

섞인 축: 누가 넣나

| 필드 | 누가 넣나 | 누가 읽나 | 바뀌나 |
|---|---|---|---|
| `kind` | 에디터 | Logic | 안 바뀜 |
| `attackRange` | 에디터 | Logic | 안 바뀜 |
| `cooldownTicks` | 에디터 | Logic | 안 바뀜 |
| `durationTicks` | 에디터 | Logic | 안 바뀜 |
| `damageMultiplier` | 에디터 | Logic | 안 바뀜 |
| `melee` | 에디터 | Logic | 안 바뀜 |
| `straight` | 에디터 | Logic | 안 바뀜 |
| `projectileView` | 코드 | Logic | 안 바뀜 |

<details>
<summary>근거: 필드를 읽는 파일과 바꾸는 파일</summary>

- `kind`
  - 읽는 곳: `Core/World.Projectile.cs`, `Editor/EnemyAttackComponentDrawer.cs`, `Editor/EnemyAttackEntryDrawer.cs`, `Editor/WorldGizmos.cs`, `Systems/Action/EnemyAttackStateSystem.cs`, `Utilities/EnemyAttackUtility.cs`
  - 바꾸는 곳: 없음
- `attackRange`
  - 읽는 곳: `Core/World.Enemy.cs`, `Systems/Action/EnemyBehaviorSystem.cs`
  - 바꾸는 곳: 없음
- `cooldownTicks`
  - 읽는 곳: `Systems/Action/EnemyAttackStateSystem.cs`
  - 바꾸는 곳: 없음
- `durationTicks`
  - 읽는 곳: `Core/World.Projectile.cs`, `Editor/EnemyAttackComponentDrawer.cs`, `Utilities/EnemyAttackUtility.cs`
  - 바꾸는 곳: 없음
- `damageMultiplier`
  - 읽는 곳: `Systems/Action/EnemyAttackStateSystem.cs`
  - 바꾸는 곳: 없음
- `melee`
  - 읽는 곳: `Editor/EnemyAttackComponentDrawer.cs`, `Editor/WorldGizmos.cs`, `Systems/Action/EnemyAttackStateSystem.cs`, `Utilities/EnemyAttackUtility.cs`
  - 바꾸는 곳: 없음
- `straight`
  - 읽는 곳: `Core/World.Projectile.cs`, `Editor/EnemyAttackComponentDrawer.cs`, `Systems/Action/EnemyAttackStateSystem.cs`, `Utilities/EnemyAttackUtility.cs`
  - 바꾸는 곳: 없음
- `projectileView`
  - 읽는 곳: `Systems/Action/EnemyAttackStateSystem.cs`
  - 바꾸는 곳: 없음

</details>

### `GameProgressSingletonComponent`

섞인 축: 누가 읽나

| 필드 | 누가 넣나 | 누가 읽나 | 바뀌나 |
|---|---|---|---|
| `phase` | 코드 | Logic | 바뀜 |
| `isPaused` | 코드 | Logic | 바뀜 |
| `isUpgradeOpen` | 코드 | Logic | 바뀜 |
| `remainingTicks` | 코드 | Logic | 바뀜 |
| `score` | 코드 | Core만 | 바뀜 |
| `gold` | 코드 | Logic | 바뀜 |
| `enemyLevel` | 코드 | Core만 | 바뀜 |
| `enemyLevelUpRemainingTicks` | 코드 | Logic | 바뀜 |

통째로 바뀌는 곳: `Systems/Game/DebugCommandSystem.cs`, `Systems/Game/PauseSystem.cs`, `Systems/Loot/LootPickupSystem.cs`, `Systems/Upgrade/PlayerUpgradeSystem.cs`, `Systems/Vitals/DamageSystem.cs`

<details>
<summary>근거: 필드를 읽는 파일과 바꾸는 파일</summary>

- `phase`
  - 읽는 곳: `Core/World.Input.cs`, `Core/World.UserInterface.cs`, `Core/World.cs`, `Systems/Game/GameRuleSystem.cs`, `Systems/Game/PauseSystem.cs`, `Systems/Movement/PlayerUnstuckSystem.cs`, `Systems/Vitals/DamageSystem.cs`
  - 바꾸는 곳: `Systems/Game/GameRuleSystem.cs`
- `isPaused`
  - 읽는 곳: `Core/World.Input.cs`, `Core/World.UserInterface.cs`, `Core/World.cs`, `Systems/Game/GameRuleSystem.cs`, `Systems/Game/PauseSystem.cs`, `Systems/Vitals/DamageSystem.cs`
  - 바꾸는 곳: `Systems/Game/PauseSystem.cs`
- `isUpgradeOpen`
  - 읽는 곳: `Core/World.Input.cs`, `Core/World.UserInterface.cs`, `Systems/Game/PauseSystem.cs`, `Systems/Upgrade/PlayerUpgradeSystem.cs`
  - 바꾸는 곳: `Systems/Game/PauseSystem.cs`
- `remainingTicks`
  - 읽는 곳: `Core/World.UserInterface.cs`, `Systems/Game/GameRuleSystem.cs`
  - 바꾸는 곳: `Systems/Game/GameRuleSystem.cs`
- `score`
  - 읽는 곳: `Core/World.UserInterface.cs`
  - 바꾸는 곳: `Systems/Vitals/DamageSystem.cs`
- `gold`
  - 읽는 곳: `Core/World.UserInterface.cs`, `Systems/Upgrade/PlayerUpgradeSystem.cs`, `Utilities/GoldUtility.cs`
  - 바꾸는 곳: `Systems/Upgrade/PlayerUpgradeSystem.cs`, `Utilities/GoldUtility.cs`
- `enemyLevel`
  - 읽는 곳: `Core/World.cs`
  - 바꾸는 곳: `Systems/Vitals/EnemyLevelSystem.cs`
- `enemyLevelUpRemainingTicks`
  - 읽는 곳: `Systems/Vitals/EnemyLevelSystem.cs`
  - 바꾸는 곳: `Systems/Vitals/EnemyLevelSystem.cs`

</details>

### `GameRuleSingletonComponent`

섞인 축: 누가 읽나

| 필드 | 누가 넣나 | 누가 읽나 | 바뀌나 |
|---|---|---|---|
| `timeLimitTicks` | 에디터 | Core만 | 안 바뀜 |
| `startingEnemyLevel` | 에디터 | Core만 | 안 바뀜 |
| `enemyLevelUpIntervalTicks` | 에디터 | Core만 | 안 바뀜 |
| `randomSeed` | 에디터 | Core만 | 안 바뀜 |
| `navMeshSampleDistance` | 에디터 | Core만 | 안 바뀜 |
| `navigationRetryIntervalTicks` | 에디터 | Core만 | 안 바뀜 |
| `unstuckSampleMinimumHeight` | 에디터 | Logic | 안 바뀜 |
| `unstuckSampleDistance` | 에디터 | Logic | 안 바뀜 |

<details>
<summary>근거: 필드를 읽는 파일과 바꾸는 파일</summary>

- `timeLimitTicks`
  - 읽는 곳: `Core/World.Round.cs`
  - 바꾸는 곳: 없음
- `startingEnemyLevel`
  - 읽는 곳: `Core/World.Round.cs`
  - 바꾸는 곳: 없음
- `enemyLevelUpIntervalTicks`
  - 읽는 곳: `Core/World.Round.cs`, `Core/World.cs`
  - 바꾸는 곳: 없음
- `randomSeed`
  - 읽는 곳: `Core/World.Round.cs`
  - 바꾸는 곳: 없음
- `navMeshSampleDistance`
  - 읽는 곳: `Core/World.Round.cs`, `Core/World.cs`
  - 바꾸는 곳: 없음
- `navigationRetryIntervalTicks`
  - 읽는 곳: `Core/World.Round.cs`, `Core/World.cs`
  - 바꾸는 곳: 없음
- `unstuckSampleMinimumHeight`
  - 읽는 곳: `Systems/Movement/PlayerUnstuckSystem.cs`
  - 바꾸는 곳: 없음
- `unstuckSampleDistance`
  - 읽는 곳: `Core/World.Round.cs`, `Systems/Movement/PlayerUnstuckSystem.cs`
  - 바꾸는 곳: 없음

</details>

### `LootComponent`

섞인 축: 누가 읽나, 바뀌나

| 필드 | 누가 넣나 | 누가 읽나 | 바뀌나 |
|---|---|---|---|
| `kind` | 코드 | 둘 다 | 안 바뀜 |
| `amount` | 코드 | Logic | 안 바뀜 |
| `remainingTicks` | 코드 | Logic | 바뀜 |

통째로 바뀌는 곳: `Systems/Loot/LootLifetimeSystem.cs`

<details>
<summary>근거: 필드를 읽는 파일과 바꾸는 파일</summary>

- `kind`
  - 읽는 곳: `Presentation/ViewSystems/LootViewSystem.cs`, `Systems/Loot/LootPickupSystem.cs`
  - 바꾸는 곳: 없음
- `amount`
  - 읽는 곳: `Systems/Loot/LootPickupSystem.cs`
  - 바꾸는 곳: 없음
- `remainingTicks`
  - 읽는 곳: `Systems/Loot/LootLifetimeSystem.cs`
  - 바꾸는 곳: `Systems/Loot/LootLifetimeSystem.cs`

</details>

### `MeleeComponent`

섞인 축: 바뀌나

| 필드 | 누가 넣나 | 누가 읽나 | 바뀌나 |
|---|---|---|---|
| `owner` | 코드 | Logic | 안 바뀜 |
| `radius` | 코드 | Logic | 안 바뀜 |
| `durationTicks` | 코드 | Logic | 안 바뀜 |
| `elapsedTicks` | 코드 | Logic | 바뀜 |

<details>
<summary>근거: 필드를 읽는 파일과 바꾸는 파일</summary>

- `owner`
  - 읽는 곳: `Systems/Melee/MeleeOwnerDeathSystem.cs`
  - 바꾸는 곳: 없음
- `radius`
  - 읽는 곳: `Editor/WorldGizmos.cs`, `Systems/Melee/MeleeHitSystem.cs`
  - 바꾸는 곳: 없음
- `durationTicks`
  - 읽는 곳: `Systems/Melee/MeleeHitSystem.cs`
  - 바꾸는 곳: 없음
- `elapsedTicks`
  - 읽는 곳: `Systems/Melee/MeleeHitSystem.cs`
  - 바꾸는 곳: `Systems/Melee/MeleeHitSystem.cs`

</details>

### `NavigationAgentComponent`

섞인 축: 바뀌나

| 필드 | 누가 넣나 | 누가 읽나 | 바뀌나 |
|---|---|---|---|
| `maxSpeed` | 코드 | Logic | 안 바뀜 |
| `hasDestination` | 코드 | Logic | 바뀜 |
| `destination` | 코드 | Logic | 바뀜 |
| `stoppingDistance` | 코드 | Logic | 바뀜 |
| `isPathDirty` | 코드 | Logic | 바뀜 |
| `hasReachedDestination` | 코드 | Logic | 바뀜 |
| `isPathFailed` | 코드 | Logic | 바뀜 |
| `pathRetryRemainingTicks` | 코드 | Logic | 바뀜 |
| `pathCorners` | 코드 | Logic | 안 바뀜 |
| `pathCornerCount` | 코드 | Logic | 바뀜 |
| `pathCornerIndex` | 코드 | Logic | 바뀜 |
| `velocity` | 코드 | Logic | 바뀜 |

통째로 바뀌는 곳: `Systems/Action/EnemyBehaviorSystem.cs`, `Systems/Action/EnemyDeathSystem.cs`, `Systems/Action/EnemyStateChangeSystem.cs`, `Systems/Movement/EnemyNavigationSystem.cs`

<details>
<summary>근거: 필드를 읽는 파일과 바꾸는 파일</summary>

- `maxSpeed`
  - 읽는 곳: `Systems/Movement/EnemyNavigationSystem.cs`
  - 바꾸는 곳: 없음
- `hasDestination`
  - 읽는 곳: `Systems/Movement/EnemyNavigationSystem.cs`
  - 바꾸는 곳: `Utilities/EnemyNavigationUtility.cs`
- `destination`
  - 읽는 곳: `Systems/Movement/EnemyNavigationSystem.cs`
  - 바꾸는 곳: `Utilities/EnemyNavigationUtility.cs`
- `stoppingDistance`
  - 읽는 곳: `Systems/Movement/EnemyNavigationSystem.cs`
  - 바꾸는 곳: `Utilities/EnemyNavigationUtility.cs`
- `isPathDirty`
  - 읽는 곳: `Systems/Movement/EnemyNavigationSystem.cs`
  - 바꾸는 곳: `Systems/Movement/EnemyNavigationSystem.cs`, `Utilities/EnemyNavigationUtility.cs`
- `hasReachedDestination`
  - 읽는 곳: `Systems/Action/EnemyBehaviorSystem.cs`
  - 바꾸는 곳: `Systems/Movement/EnemyNavigationSystem.cs`, `Utilities/EnemyNavigationUtility.cs`
- `isPathFailed`
  - 읽는 곳: `Systems/Action/EnemyBehaviorSystem.cs`
  - 바꾸는 곳: `Systems/Movement/EnemyNavigationSystem.cs`, `Utilities/EnemyNavigationUtility.cs`
- `pathRetryRemainingTicks`
  - 읽는 곳: `Systems/Action/EnemyBehaviorSystem.cs`, `Systems/Movement/EnemyNavigationSystem.cs`
  - 바꾸는 곳: `Systems/Movement/EnemyNavigationSystem.cs`
- `pathCorners`
  - 읽는 곳: `Systems/Movement/EnemyNavigationSystem.cs`, `Systems/Spawning/EnemySpawnSystem.cs`
  - 바꾸는 곳: 없음
- `pathCornerCount`
  - 읽는 곳: `Systems/Movement/EnemyNavigationSystem.cs`
  - 바꾸는 곳: `Systems/Movement/EnemyNavigationSystem.cs`, `Utilities/EnemyNavigationUtility.cs`
- `pathCornerIndex`
  - 읽는 곳: `Systems/Movement/EnemyNavigationSystem.cs`
  - 바꾸는 곳: `Systems/Movement/EnemyNavigationSystem.cs`, `Utilities/EnemyNavigationUtility.cs`
- `velocity`
  - 읽는 곳: `Systems/Movement/EnemyNavigationSystem.cs`
  - 바꾸는 곳: `Systems/Movement/EnemyNavigationSystem.cs`, `Utilities/EnemyNavigationUtility.cs`

</details>

### `PlayerActionStateComponent`

섞인 축: 누가 읽나

| 필드 | 누가 넣나 | 누가 읽나 | 바뀌나 |
|---|---|---|---|
| `state` | 코드 | 둘 다 | 바뀜 |
| `elapsedTicks` | 코드 | 둘 다 | 바뀜 |
| `committedShotCount` | 코드 | Logic | 바뀜 |
| `attackCooldownTicks` | 코드 | Logic | 바뀜 |
| `throwCharge` | 코드 | Logic | 바뀜 |

통째로 바뀌는 곳: `Systems/Action/PlayerDeathSystem.cs`, `Systems/Action/PlayerStateChangeSystem.cs`, `Systems/Action/PlayerStateSystem.cs`, `Systems/Action/PlayerStateTimerSystem.cs`

<details>
<summary>근거: 필드를 읽는 파일과 바꾸는 파일</summary>

- `state`
  - 읽는 곳: `Core/World.Input.cs`, `Core/World.UserInterface.cs`, `Presentation/ViewSystems/PlayerViewSystem.cs`, `Systems/Action/PlayerDeathSystem.cs`, `Systems/Action/PlayerPressSystem.cs`, `Systems/Action/PlayerStateChangeSystem.cs`, `Systems/Action/PlayerStateSystem.cs`, `Systems/Melee/MeleeOwnerDeathSystem.cs`, `Systems/Movement/PlayerLocationSystem.cs`, `Systems/Movement/PlayerMoveInputSystem.cs`, `Systems/Upgrade/PlayerUpgradeSystem.cs`, `Systems/Weapon/PlayerThrowPreviewSystem.cs`, `Utilities/PlayerWeaponUtility.cs`
  - 바꾸는 곳: `Systems/Action/PlayerDeathSystem.cs`, `Systems/Action/PlayerStateChangeSystem.cs`
- `elapsedTicks`
  - 읽는 곳: `Core/World.UserInterface.cs`, `Presentation/ViewSystems/PlayerViewSystem.cs`, `Systems/Action/PlayerStateSystem.cs`, `Systems/Attack/PlayerArcAttackSystem.cs`, `Systems/Attack/PlayerMeleeAttackSystem.cs`, `Systems/Attack/PlayerStraightAttackSystem.cs`, `Systems/Weapon/PlayerThrowPreviewSystem.cs`, `Utilities/PlayerWeaponUtility.cs`
  - 바꾸는 곳: `Systems/Action/PlayerDeathSystem.cs`, `Systems/Action/PlayerStateChangeSystem.cs`, `Systems/Action/PlayerStateTimerSystem.cs`
- `committedShotCount`
  - 읽는 곳: `Systems/Attack/PlayerArcAttackSystem.cs`, `Systems/Attack/PlayerMeleeAttackSystem.cs`, `Systems/Attack/PlayerStraightAttackSystem.cs`, `Utilities/PlayerWeaponUtility.cs`
  - 바꾸는 곳: `Systems/Action/PlayerDeathSystem.cs`, `Systems/Action/PlayerStateChangeSystem.cs`, `Systems/Attack/PlayerArcAttackSystem.cs`, `Systems/Attack/PlayerMeleeAttackSystem.cs`, `Systems/Attack/PlayerStraightAttackSystem.cs`
- `attackCooldownTicks`
  - 읽는 곳: `Systems/Action/PlayerPressSystem.cs`, `Systems/Action/PlayerStateTimerSystem.cs`
  - 바꾸는 곳: `Systems/Action/PlayerStateChangeSystem.cs`, `Systems/Action/PlayerStateTimerSystem.cs`, `Utilities/PlayerWeaponUtility.cs`
- `throwCharge`
  - 읽는 곳: `Systems/Attack/PlayerArcAttackSystem.cs`, `Systems/Weapon/PlayerThrowPreviewSystem.cs`
  - 바꾸는 곳: `Systems/Action/PlayerStateSystem.cs`

</details>

### `PlayerMotionComponent`

섞인 축: 누가 읽나

| 필드 | 누가 넣나 | 누가 읽나 | 바뀌나 |
|---|---|---|---|
| `moveDirection` | 코드 | 둘 다 | 바뀜 |
| `currentSpeed` | 코드 | Logic | 바뀜 |
| `verticalVelocity` | 코드 | Logic | 바뀜 |
| `isGrounded` | 코드 | Logic | 바뀜 |
| `isRotationLocked` | 코드 | Logic | 바뀜 |
| `isRunning` | 코드 | View | 바뀜 |

통째로 바뀌는 곳: `Systems/Action/PlayerDeathSystem.cs`, `Systems/Action/PlayerStateChangeSystem.cs`, `Systems/Movement/PlayerMoveInputSystem.cs`, `Systems/Movement/PlayerMovementSystem.cs`, `Systems/Movement/PlayerUnstuckSystem.cs`

<details>
<summary>근거: 필드를 읽는 파일과 바꾸는 파일</summary>

- `moveDirection`
  - 읽는 곳: `Presentation/ViewSystems/PlayerViewSystem.cs`, `Systems/Action/PlayerStateChangeSystem.cs`, `Systems/Movement/PlayerMovementSystem.cs`
  - 바꾸는 곳: `Systems/Action/PlayerDeathSystem.cs`, `Systems/Action/PlayerStateChangeSystem.cs`, `Systems/Movement/PlayerMoveInputSystem.cs`
- `currentSpeed`
  - 읽는 곳: `Systems/Movement/PlayerMovementSystem.cs`
  - 바꾸는 곳: `Systems/Action/PlayerStateChangeSystem.cs`, `Systems/Movement/PlayerMoveInputSystem.cs`
- `verticalVelocity`
  - 읽는 곳: `Systems/Action/PlayerStateSystem.cs`, `Systems/Movement/PlayerMovementSystem.cs`
  - 바꾸는 곳: `Systems/Action/PlayerStateChangeSystem.cs`, `Systems/Movement/PlayerMovementSystem.cs`, `Systems/Movement/PlayerUnstuckSystem.cs`
- `isGrounded`
  - 읽는 곳: `Editor/WorldGizmos.cs`, `Systems/Action/PlayerPressSystem.cs`, `Systems/Action/PlayerStateSystem.cs`, `Systems/Movement/PlayerMovementSystem.cs`
  - 바꾸는 곳: `Systems/Movement/PlayerMovementSystem.cs`
- `isRotationLocked`
  - 읽는 곳: `Systems/Movement/PlayerAimSystem.cs`
  - 바꾸는 곳: `Systems/Action/PlayerDeathSystem.cs`, `Systems/Action/PlayerStateChangeSystem.cs`
- `isRunning`
  - 읽는 곳: `Presentation/ViewSystems/PlayerViewSystem.cs`
  - 바꾸는 곳: `Systems/Movement/PlayerMoveInputSystem.cs`

</details>

### `PlayerThrowPreviewComponent`

섞인 축: 누가 읽나

| 필드 | 누가 넣나 | 누가 읽나 | 바뀌나 |
|---|---|---|---|
| `isVisible` | 코드 | View | 바뀜 |
| `points` | 코드 | 둘 다 | 바뀜 |
| `pointCount` | 코드 | View | 바뀜 |
| `impactPosition` | 코드 | View | 바뀜 |
| `explosionRadius` | 코드 | View | 바뀜 |

통째로 바뀌는 곳: `Systems/Weapon/PlayerThrowPreviewSystem.cs`

<details>
<summary>근거: 필드를 읽는 파일과 바꾸는 파일</summary>

- `isVisible`
  - 읽는 곳: `Presentation/ViewSystems/PlayerThrowPreviewViewSystem.cs`
  - 바꾸는 곳: `Systems/Weapon/PlayerThrowPreviewSystem.cs`
- `points`
  - 읽는 곳: `Presentation/ViewSystems/PlayerThrowPreviewViewSystem.cs`, `Systems/Spawning/PlayerSpawnSystem.cs`, `Systems/Weapon/PlayerThrowPreviewSystem.cs`
  - 바꾸는 곳: `Systems/Weapon/PlayerThrowPreviewSystem.cs`
- `pointCount`
  - 읽는 곳: `Presentation/ViewSystems/PlayerThrowPreviewViewSystem.cs`
  - 바꾸는 곳: `Systems/Weapon/PlayerThrowPreviewSystem.cs`
- `impactPosition`
  - 읽는 곳: `Presentation/ViewSystems/PlayerThrowPreviewViewSystem.cs`
  - 바꾸는 곳: `Systems/Weapon/PlayerThrowPreviewSystem.cs`
- `explosionRadius`
  - 읽는 곳: `Presentation/ViewSystems/PlayerThrowPreviewViewSystem.cs`
  - 바꾸는 곳: `Systems/Weapon/PlayerThrowPreviewSystem.cs`

</details>

### `PlayerWeaponSlotsComponent`

섞인 축: 누가 읽나, 바뀌나

| 필드 | 누가 넣나 | 누가 읽나 | 바뀌나 |
|---|---|---|---|
| `weapons` | 코드 | 둘 다 | 안 바뀜 |
| `currentIndex` | 코드 | 둘 다 | 바뀜 |
| `pendingIndex` | 코드 | Logic | 바뀜 |

통째로 바뀌는 곳: `Systems/Action/PlayerStateSystem.cs`

<details>
<summary>근거: 필드를 읽는 파일과 바꾸는 파일</summary>

- `weapons`
  - 읽는 곳: `Core/World.Input.cs`, `Core/World.UserInterface.cs`, `Presentation/ViewSystems/PlayerViewSystem.cs`, `Systems/Action/PlayerPressSystem.cs`, `Systems/Action/PlayerStateChangeSystem.cs`, `Systems/Action/PlayerStateSystem.cs`, `Systems/Loot/LootPickupSystem.cs`, `Systems/Spawning/PlayerSpawnSystem.cs`, `Systems/Upgrade/PlayerUpgradeSystem.cs`, `Systems/Weapon/PlayerThrowPreviewSystem.cs`, `Systems/Weapon/WeaponSpawnSystem.cs`, `Utilities/PlayerWeaponUtility.cs`
  - 바꾸는 곳: 없음
- `currentIndex`
  - 읽는 곳: `Core/World.Input.cs`, `Core/World.UserInterface.cs`, `Presentation/ViewSystems/PlayerViewSystem.cs`, `Systems/Action/PlayerPressSystem.cs`, `Systems/Action/PlayerStateChangeSystem.cs`, `Systems/Action/PlayerStateSystem.cs`, `Systems/Weapon/PlayerThrowPreviewSystem.cs`, `Utilities/PlayerWeaponUtility.cs`
  - 바꾸는 곳: `Utilities/PlayerWeaponUtility.cs`
- `pendingIndex`
  - 읽는 곳: `Utilities/PlayerWeaponUtility.cs`
  - 바꾸는 곳: `Systems/Action/PlayerPressSystem.cs`

</details>

### `ProjectileViewComponent`

섞인 축: 누가 읽나

| 필드 | 누가 넣나 | 누가 읽나 | 바뀌나 |
|---|---|---|---|
| `viewIndex` | 코드 | View | 안 바뀜 |
| `hitEffectIndex` | 코드 | Logic | 안 바뀜 |

<details>
<summary>근거: 필드를 읽는 파일과 바꾸는 파일</summary>

- `viewIndex`
  - 읽는 곳: `Core/World.Projectile.cs`, `Presentation/ViewSystems/ProjectileViewSystem.cs`
  - 바꾸는 곳: 없음
- `hitEffectIndex`
  - 읽는 곳: `Systems/Projectile/ProjectileHitSystem.cs`
  - 바꾸는 곳: 없음

</details>

### `RotationComponent`

섞인 축: 누가 읽나

| 필드 | 누가 넣나 | 누가 읽나 | 바뀌나 |
|---|---|---|---|
| `previous` | 코드 | View | 바뀜 |
| `current` | 코드 | 둘 다 | 바뀜 |

통째로 바뀌는 곳: `Systems/Action/EnemyBehaviorSystem.cs`, `Systems/Action/PlayerStateChangeSystem.cs`, `Systems/Movement/EnemyNavigationSystem.cs`, `Systems/Movement/PlayerAimSystem.cs`, `Systems/Movement/TransformSnapshotSystem.cs`

<details>
<summary>근거: 필드를 읽는 파일과 바꾸는 파일</summary>

- `previous`
  - 읽는 곳: `Presentation/ViewSystems/EnemyViewSystem.cs`, `Presentation/ViewSystems/PlayerViewSystem.cs`
  - 바꾸는 곳: `Systems/Movement/TransformSnapshotSystem.cs`
- `current`
  - 읽는 곳: `Editor/WorldGizmos.cs`, `Presentation/ViewSystems/EnemyViewSystem.cs`, `Presentation/ViewSystems/PlayerViewSystem.cs`, `Presentation/ViewSystems/ProjectileViewSystem.cs`, `Systems/Action/EnemyAttackStateSystem.cs`, `Systems/Action/PlayerStateChangeSystem.cs`, `Systems/Attack/HitTargetSystem.cs`, `Systems/Attack/PlayerArcAttackSystem.cs`, `Systems/Attack/PlayerMeleeAttackSystem.cs`, `Systems/Attack/PlayerStraightAttackSystem.cs`, `Systems/Movement/EnemyNavigationSystem.cs`, `Systems/Movement/PlayerBlockSystem.cs`, `Systems/Movement/PlayerMovementSystem.cs`, `Systems/Movement/PlayerUnstuckSystem.cs`, `Systems/Movement/TransformSnapshotSystem.cs`, `Systems/Spawning/EnemySpawnerSystem.cs`, `Systems/Weapon/PlayerThrowPreviewSystem.cs`
  - 바꾸는 곳: `Systems/Action/EnemyAttackStateSystem.cs`, `Systems/Action/EnemyBehaviorSystem.cs`, `Systems/Action/PlayerStateChangeSystem.cs`, `Systems/Movement/EnemyNavigationSystem.cs`, `Systems/Movement/PlayerAimSystem.cs`

</details>

### `WeaponComponent`

섞인 축: 누가 읽나

| 필드 | 누가 넣나 | 누가 읽나 | 바뀌나 |
|---|---|---|---|
| `damage` | 에디터 | Logic | 안 바뀜 |
| `aimHeight` | 에디터 | Core만 | 안 바뀜 |

<details>
<summary>근거: 필드를 읽는 파일과 바꾸는 파일</summary>

- `damage`
  - 읽는 곳: `Editor/WeaponDefinitionEditor.cs`, `Utilities/PlayerUpgradeUtility.cs`
  - 바꾸는 곳: 없음
- `aimHeight`
  - 읽는 곳: `Core/World.Input.cs`, `Editor/WeaponDefinitionEditor.cs`
  - 바꾸는 곳: 없음

</details>

## 섞이지 않은 컴포넌트

| 누가 넣나 · 누가 읽나 · 바뀌나 | 수 | 컴포넌트 |
|---|---|---|
| 에디터 · Logic · 안 바뀜 | 28 | `ArcAttackComponent`, `ArcFlightComponent`, `ArcProjectileComponent`, `AttackDurationComponent`, `AttackIntervalComponent`, `BodyComponent`, `DeathComponent`, `EnemyLootComponent`, `EnemySpawnerRuleComponent`, `ExplosionComponent`, `LevelScalingComponent`, `MagazineComponent`, `MeleeAttackComponent`, `MeleeShapeComponent`, `NavigationMovementComponent`, `PlayerActionComponent`, `PlayerDetectorRangeComponent`, `PlayerMovementComponent`, `PlayerUpgradeComponent`, `PlayerVitalsComponent`, `ProjectileHitComponent`, `ProjectileShotComponent`, `ReserveAmmoComponent`, `StraightAttackComponent`, `StraightFlightComponent`, `StraightProjectileComponent`, `ThrowComponent`, `WeaponUpgradeRuleComponent` |
| 코드 · Logic · 바뀜 | 11 | `EnemyActionStateComponent`, `EnemySpawnerStateComponent`, `MagazineStateComponent`, `ManaComponent`, `MeleeHitsComponent`, `PlayerDetectorStateComponent`, `PlayerLocationSingletonComponent`, `PlayerUpgradeLevelsComponent`, `ReserveAmmoStateComponent`, `StraightProjectileMotionComponent`, `UpgradeLevelComponent` |
| 코드 · Logic · 안 바뀜 | 10 | `AttackListComponent`, `AttackPayloadComponent`, `AttackStateComponent`, `EnemySpawnerComponent`, `HitTargetComponent`, `LootListComponent`, `MeleeViewComponent`, `OwnerComponent`, `PlayerDetectorLinksComponent`, `SpawnerLinkComponent` |
| 에디터 · Core만 · 안 바뀜 | 2 | `LootRuleSingletonComponent`, `MenuRuleSingletonComponent` |
| 코드 · 둘 다 · 바뀜 | 2 | `HealthComponent`, `PositionComponent` |
| 에디터 · 없음 · 안 바뀜 | 1 | `AudioSettingsComponent` |
| 코드 · View · 바뀜 | 1 | `AudioVolumeSingletonComponent` |
| 코드 · View · 안 바뀜 | 1 | `WeaponUpgradeEffectComponent` |
| 코드 · 둘 다 · 안 바뀜 | 1 | `EnemyKindComponent` |

### 통째로 바뀌는 곳이 있는 컴포넌트

Logic이 생성 밖에서 컴포넌트 전체에 쓰는 곳(대입, `ref` 인자)이다. 어느 필드가 바뀌는지는 알 수 없어 필드 판정에 넣지 않았다.

- `EnemyActionStateComponent`: `Systems/Action/EnemyBehaviorSystem.cs`, `Systems/Action/EnemyDeathSystem.cs`, `Systems/Action/EnemyStateChangeSystem.cs`, `Systems/Action/EnemyStateTimerSystem.cs`
- `EnemySpawnerStateComponent`: `Systems/Spawning/EnemySpawnerSystem.cs`
- `HealthComponent`: `Systems/Loot/LootPickupSystem.cs`, `Systems/Upgrade/PlayerUpgradeSystem.cs`, `Systems/Vitals/DamageSystem.cs`
- `HitTargetComponent`: `Systems/Attack/HitTargetSystem.cs`
- `MagazineStateComponent`: `Systems/Action/PlayerStateSystem.cs`, `Systems/Upgrade/PlayerUpgradeSystem.cs`
- `ManaComponent`: `Systems/Action/PlayerStateChangeSystem.cs`, `Systems/Movement/PlayerMoveInputSystem.cs`, `Systems/Upgrade/PlayerUpgradeSystem.cs`, `Systems/Vitals/PlayerManaSystem.cs`
- `MeleeHitsComponent`: `Systems/Melee/MeleeHitSystem.cs`
- `PlayerLocationSingletonComponent`: `Systems/Movement/PlayerLocationSystem.cs`
- `PlayerUpgradeLevelsComponent`: `Systems/Upgrade/PlayerUpgradeSystem.cs`
- `PositionComponent`: `Systems/Movement/EnemyNavigationSystem.cs`, `Systems/Movement/PlayerBlockSystem.cs`, `Systems/Movement/PlayerMovementSystem.cs`, `Systems/Movement/PlayerUnstuckSystem.cs`, `Systems/Movement/TransformSnapshotSystem.cs`, `Systems/Projectile/ProjectileSystem.cs`
- `ReserveAmmoStateComponent`: `Systems/Action/PlayerStateSystem.cs`
- `StraightProjectileMotionComponent`: `Systems/Projectile/ProjectileSystem.cs`

