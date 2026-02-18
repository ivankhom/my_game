using UnityEngine;
using System.Collections.Generic;

public class UnitAI : MonoBehaviour
{
    public float attackRange = 2f;
    public float attackCooldown = 1.5f;
    public int damage = 5;
    public int maxHealth = 30;
    public int currentHealth;
    
    [Header("Состояние")]
    public Transform currentTarget; // Кого атакуем

    [Header("Рогалик-бусты (временные)")]
    public float damageMultiplier = 1f;
    public float attackSpeedMultiplier = 1f;

    private float lastAttackTime;

    private void Start()
    {
        currentHealth = maxHealth;
    }

    private void Update()
    {
        // 1. Если нет цели - ищем ближайшего врага
        if (currentTarget == null)
        {
            FindNearestEnemy();
        }
        else
        {
            // 2. Проверяем дистанцию
            float distance = Vector3.Distance(transform.position, currentTarget.position);
            if (distance <= attackRange)
            {
                // 3. Атакуем с учетом кулдауна
                if (Time.time >= lastAttackTime + (attackCooldown / attackSpeedMultiplier))
                {
                    Attack();
                    lastAttackTime = Time.time;
                }
            }
            else
            {
                // Если враг далеко - двигаемся к нему
                MoveTowardsTarget();
            }
        }
    }

    private void FindNearestEnemy()
    {
        // Ищем все объекты с тегом Enemy
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        float shortestDistance = Mathf.Infinity;
        GameObject nearestEnemy = null;

        foreach (GameObject enemy in enemies)
        {
            float distance = Vector3.Distance(transform.position, enemy.transform.position);
            if (distance < shortestDistance)
            {
                shortestDistance = distance;
                nearestEnemy = enemy;
            }
        }

        if (nearestEnemy != null)
            currentTarget = nearestEnemy.transform;
    }

    private void MoveTowardsTarget()
    {
        // Простое движение (для мобилок - гладкое)
        transform.position = Vector3.MoveTowards(transform.position, currentTarget.position, Time.deltaTime * 2f);
    }

    private void Attack()
    {
        int finalDamage = Mathf.RoundToInt(damage * damageMultiplier);
        currentTarget.GetComponent<UnitAI>()?.TakeDamage(finalDamage);
        Debug.Log($"{name} атаковал {currentTarget.name}, нанес {finalDamage} урона");
    }

    public void TakeDamage(int dmg)
    {
        currentHealth -= dmg;
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        Debug.Log($"{name} погиб");
        Destroy(gameObject);
    }

    // Метод для смены цели (вызывается из DraggableUnit)
public void SetTarget(Transform newTarget)
{
    currentTarget = newTarget;
    Debug.Log($"{name} получил новую цель: {newTarget.name}");
}
}