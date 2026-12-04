using UnityEngine;

public class AutoBattleSimulation : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        int[] enemyHealths = { 5,4,3,2}; // 적 
        int playerDamage = 2; // 플레이어 공격력
        int playerAttackCount = 0; // 플레이어 공격 횟수를 카운트할 변수
        int aliveEnemyCount = 0; // 생존한 적을 카운트
        int deadEnemyCount = 0; // 사망한 적을 카운트할 변수
        int sumEnemyHealth = 0; // 남은 적 체력을 합산할 변수
        bool hasAttacked = false; // 공격했는 지 bool을 통해 확인

        if (enemyHealths.Length > 0 && enemyHealths != null) // 배열이 비어있는지 확인하고 배열이 비어있지 않다면 반복문 실행
        {
            for (int i = 0; i < enemyHealths.Length; i++) // 적의 숫자 만큼 반복
            {
                int searchEnemy = 0; // 찾은 적의 위치(index)를 저장할 변수
                if (enemyHealths[i] > 0) // 체력이 0보다 큰 적을 발견했다면
                {
                    searchEnemy = i; // 찾은 적의 위치(index)를 저장
                    aliveEnemyCount++; // 생존한 적 카운트
                    if (hasAttacked == false) // 아직 공격한 적이 없다면 while을 돌면서 공격
                    {
                        while (enemyHealths[searchEnemy] > 0 && playerAttackCount < 3) // 적의 체력이 0보다 크고 공격 횟수가 3보다 작을 경우 계속해서 공격
                        {
                            enemyHealths[searchEnemy] -= playerDamage; // 적을 공격
                            playerAttackCount++; // 플레이어 공격 횟수 증가 (총 3번까지)
                        }
                        if (enemyHealths[searchEnemy] <= 0) // 적 체력이 0보다 작거나 같을 경우
                        {
                            enemyHealths[searchEnemy] = 0; // 적 체력을 0으로 고정
                            deadEnemyCount++; // 사망한 적 카운트 + (사망한 적의 숫자를 하나 늘림)
                            aliveEnemyCount--; // 생존한 적 카운트 - (생존한 적의 숫자를 하나 줄임)
                        }
                        hasAttacked = true; // 공격을 했기 때문에 true로 변경하고 이후 두 번째 적을 마주할 때는 공격하지 않음
                    }
                    sumEnemyHealth += enemyHealths[i]; // 남은 적 체력을 합산
                }
                else
                {
                    deadEnemyCount++; // 사망한 적 카운트
                }
            }
            Debug.Log($"전체 적의 수 : {enemyHealths.Length}");
            Debug.Log($"생존한 적의 수 : {aliveEnemyCount}");
            Debug.Log($"사망한 적의 수 : {deadEnemyCount}");
            Debug.Log($"남은 체력의 합계 : {sumEnemyHealth}");
            Debug.Log($"실제 공격 횟수 : {playerAttackCount}");
        }
        else // 배열에 비어있다면(적이 없다면) 아래 내용을 출력
        {
            Debug.Log("빈 배열 : 적이 없습니다.");
        }
    }
}
