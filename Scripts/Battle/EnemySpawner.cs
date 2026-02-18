using UnityEngine;
using System.Collections;

public class EnemySpawner : MonoBehaviour
{
    [Header("Настройки спауна")]
    public GameObject[] enemyPrefabs; // Разные типы врагов
    public Transform[] spawnPoints; // Точки появления
    public float timeBetweenWaves = 5f;
    public float timeBetweenEnemies = 1f;
    
    [Header("Волны врагов")]
    public WaveConfig[] waves;
    
    private int currentWaveIndex = 0;
    private BattleManager battleManager;
    
    private void Start()
    {
        battleManager = FindFirstObjectByType<BattleManager>();
        StartCoroutine(SpawnWaves());
    }
    
    IEnumerator SpawnWaves()
    {
        while (currentWaveIndex < waves.Length)
        {
            WaveConfig wave = waves[currentWaveIndex];
            
            // Обновляем счетчик врагов в BattleManager
            if (battleManager != null)
            {
                battleManager.enemiesRemaining += wave.enemyCount;
            }
            
            // Спауним врагов волны
            for (int i = 0; i < wave.enemyCount; i++)
            {
                SpawnEnemy(wave.enemyTypeIndex);
                yield return new WaitForSeconds(timeBetweenEnemies);
            }
            
            // Ждем перед следующей волной
            yield return new WaitForSeconds(timeBetweenWaves);
            currentWaveIndex++;
        }
    }
    
    void SpawnEnemy(int enemyTypeIndex)
    {
        if (enemyPrefabs == null || enemyPrefabs.Length == 0) return;
        if (spawnPoints == null || spawnPoints.Length == 0) return;
        
        // Выбираем случайную точку спауна
        Transform spawnPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];
        
        // Создаем врага
        GameObject enemy = Instantiate(enemyPrefabs[enemyTypeIndex], spawnPoint.position, Quaternion.identity);
        enemy.tag = "Enemy"; // Важно: устанавливаем тег Enemy
        
        Debug.Log($"Заспаунен враг {enemy.name} в точке {spawnPoint.position}");
    }
}

// Класс для настройки волн в инспекторе
[System.Serializable]
public class WaveConfig
{
    public string waveName = "Волна 1";
    public int enemyTypeIndex = 0; // Индекс в массиве enemyPrefabs
    public int enemyCount = 5;
}