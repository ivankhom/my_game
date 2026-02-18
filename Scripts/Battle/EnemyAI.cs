using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    [Header("Характеристики")]
    public float attackRange = 2f;
    public float attackCooldown = 2f;
    public int damage = 3;
    public int maxHealth = 20;
    public int currentHealth;
    
    [Header("Награда за убийство")]
    public int goldReward = 10;
    public int woodReward = 5;
    public int stoneReward = 2;
    
    [Header("Состояние")]
    public Transform currentTarget; // Кого атакуем (обычно ближайшего игрока)
    
    private float lastAttackTime;
    private BattleManager battleManager;
    
    private void Start()
    {
        currentHealth = maxHealth;
        
        // Находим BattleManager для передачи наград
        battleManager = FindFirstObjectByType<BattleManager>();
    }
    
    private void Update()
    {
        // 1. Если нет цели - ищем ближайшего игрока
        if (currentTarget == null)
        {
            FindNearestPlayerUnit();
        }
        else
        {
            // 2. Проверяем дистанцию
            float distance = Vector3.Distance(transform.position, currentTarget.position);
            if (distance <= attackRange)
            {
                // 3. Атакуем
                if (Time.time >= lastAttackTime + attackCooldown)
                {
                    Attack();
                    lastAttackTime = Time.time;
                }
            }
            else
            {
                // Если игрок далеко - двигаемся к нему
                MoveTowardsTarget();
            }
        }
    }
    
    private void FindNearestPlayerUnit()
    {
        // Ищем все объекты наших юнитов (по тегу "Player")
        GameObject[] playerUnits = GameObject.FindGameObjectsWithTag("Player");
        float shortestDistance = Mathf.Infinity;
        GameObject nearestPlayer = null;
        
        foreach (GameObject player in playerUnits)
        {
            float distance = Vector3.Distance(transform.position, player.transform.position);
            if (distance < shortestDistance)
            {
                shortestDistance = distance;
                nearestPlayer = player;
            }
        }
        
        if (nearestPlayer != null)
            currentTarget = nearestPlayer.transform;
    }
    
    private void MoveTowardsTarget()
    {
        transform.position = Vector3.MoveTowards(transform.position, currentTarget.position, Time.deltaTime * 1.5f);
    }
    
    private void Attack()
    {
        if (currentTarget == null) return;
        
        UnitAI playerUnit = currentTarget.GetComponent<UnitAI>();
        if (playerUnit != null)
        {
            playerUnit.TakeDamage(damage);
            Debug.Log($"Враг {name} атаковал {playerUnit.name}, нанес {damage} урона");
        }
    }
    
    public void TakeDamage(int dmg)
    {
        currentHealth -= dmg;
        Debug.Log($"Враг {name} получил {dmg} урона. Осталось здоровья: {currentHealth}");
        
        if (currentHealth <= 0)
        {
            Die();
        }
    }
    
    private void Die()
    {
        Debug.Log($"Враг {name} побежден!");
        
        // Передаем награду в BattleManager
        if (battleManager != null)
        {
            battleManager.AddReward(goldReward, woodReward, stoneReward);
        }
        
        Destroy(gameObject);
    }
}