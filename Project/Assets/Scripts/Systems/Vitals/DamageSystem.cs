using System.Collections.Generic;
using TopView.Components;
using TopView.Entities;
using TopView.Records;
using TopView.Requests;
using TopView.Utilities;
using UnityEngine;

namespace TopView.Systems
{
    // 피해 요청을 방향별로 체력에 반영하고, 적을 처치하면 점수를 더한다. 사망 상태로 바꾸는 일은 각 상태 System이 체력을 보고 한다.
    public static class DamageSystem
    {
        // 피해를 받는 적이 가진 컴포넌트
        private const ComponentMask ENEMY_MASK = ComponentMask.EnemyKind | ComponentMask.Health | ComponentMask.Position | ComponentMask.Score | ComponentMask.Combat;

        /// <summary>
        /// 진행 중이면 피해 요청을 반영하고, 진행 중이 아니면 들어온 요청을 버린다. 일시정지 중이면 요청을 반영하지 않고 남겨 둔다. 체력이 이미 0인 대상은 피해를 받지 않는다.
        /// </summary>
        /// <param name="progress">한 판의 진행 상태. 처치 점수를 더한다</param>
        /// <param name="storage">엔티티 저장소. 적(EnemyKind, Health, Position, Score, Combat)만 피해 대상으로 보고, health를 고친다</param>
        /// <param name="playerDamageRequests">플레이어 피해 요청 큐</param>
        /// <param name="enemyDamageRequests">적 피해 요청 큐</param>
        /// <param name="enemyDamagedRecords">적이 피해를 받은 기록 목록</param>
        public static void Tick(ref GameProgressSingletonComponent progress, EntityStorage storage, Queue<DamageRequest> playerDamageRequests, Queue<DamageRequest> enemyDamageRequests, List<EnemyDamagedRecord> enemyDamagedRecords)
        {
            if (progress.phase != GamePhase.Playing)
            {
                int droppedCount = playerDamageRequests.Count + enemyDamageRequests.Count;
                if (droppedCount > 0)
                {
                    Debug.LogWarning($"DamageSystem >> 진행 단계가 {progress.phase}일 때 들어온 피해 요청 {droppedCount}개를 버렸다.");
                    playerDamageRequests.Clear();
                    enemyDamageRequests.Clear();
                }
                return;
            }

            // 사망 판정 System은 일시정지 중에 돌지 않으므로, 여기서 체력을 깎으면 사망 판정 없이 체력만 0이 된다. 요청을 남겨 두었다가 재개한 틱에 반영한다
            if (progress.isPaused)
            {
                return;
            }

            int missingCount = 0;

            while (playerDamageRequests.Count > 0)
            {
                DamageRequest request = playerDamageRequests.Dequeue();
                if (!HasPlayerTarget(storage.entities, in request.target))
                {
                    missingCount++;
                    continue;
                }

                Apply(ref storage.entities[request.target.index].health, in request);
            }

            while (enemyDamageRequests.Count > 0)
            {
                DamageRequest request = enemyDamageRequests.Dequeue();
                if (!HasEnemyTarget(storage.entities, in request.target))
                {
                    missingCount++;
                    continue;
                }

                ref Entity enemy = ref storage.entities[request.target.index];
                // 체력이 이미 0인 대상은 피해를 받지 않으므로 기록하지 않는다
                if (enemy.health.current > 0f)
                {
                    enemyDamagedRecords.Add(new EnemyDamagedRecord { enemy = request.target, position = enemy.position.current, amount = request.amount });
                }

                if (Apply(ref enemy.health, in request))
                {
                    AddKillScore(ref progress, in enemy.score, enemy.combat.level);
                }
            }

            if (missingCount > 0)
            {
                Debug.LogWarning($"DamageSystem >> 대상이 없는 피해 요청 {missingCount}개를 버렸다.");
            }
        }

        private static bool HasPlayerTarget(Entity[] players, in EntityIdentifier target)
        {
            return target.index >= 0 && target.index < players.Length
                && (players[target.index].mask & ComponentMask.PlayerActionState) != 0
                && players[target.index].generation == target.generation;
        }

        private static bool HasEnemyTarget(Entity[] entities, in EntityIdentifier target)
        {
            return target.index >= 0 && target.index < entities.Length
                && (entities[target.index].mask & ENEMY_MASK) == ENEMY_MASK
                && entities[target.index].generation == target.generation;
        }

        // 체력을 깎는다. 이번 피해로 체력이 0이 되었으면 true를 돌려준다.
        private static bool Apply(ref HealthComponent health, in DamageRequest request)
        {
            if (health.current <= 0f)
            {
                return false;
            }

            health.current = Mathf.Max(0f, health.current - request.amount);
            return health.current <= 0f;
        }

        // 처치한 대상의 레벨에 맞는 점수를 반올림해 더한다.
        private static void AddKillScore(ref GameProgressSingletonComponent progress, in LevelScalingComponent score, int level)
        {
            progress.score += Mathf.RoundToInt(LevelScalingUtility.GetValue(in score, level));
        }
    }
}
