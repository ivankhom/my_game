using UnityEngine;
using UnityEngine.SceneManagement;

public class BattleManager : MonoBehaviour
{
    public static BattleManager Instance;
    
    [Header("Настройки битвы")]
    public int currentWave = 0;
    public int enemiesRemaining = 0;
    public bool isBattleActive = true;
    
    [Header("Награды")]
    public int totalGoldReward = 0;
    public int totalWoodReward = 0;
    public int totalStoneReward = 0;
    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    private void Start()
    {
        // Сбрасываем награды в начале битвы
        totalGoldReward = 0;
        totalWoodReward = 0;
        totalStoneReward = 0;
    }
    
    public void AddReward(int gold, int wood, int stone)
    {
        totalGoldReward += gold;
        totalWoodReward += wood;
        totalStoneReward += stone;
        
        Debug.Log($"Накоплено наград: {totalGoldReward}G, {totalWoodReward}W, {totalStoneReward}S");
    }
    
    public void EnemyDied()
    {
        enemiesRemaining--;
        
        if (enemiesRemaining <= 0)
        {
            BattleVictory();
        }
    }
    
    private void BattleVictory()
    {
        Debug.Log("Победа! Все враги повержены");
        isBattleActive = false;
        
        // Передаем ресурсы в ResourceManager
        if (ResourceManager.Instance != null)
        {
            ResourceManager.Instance.AddResources(totalGoldReward, totalWoodReward, totalStoneReward);
        }
        
        // Здесь можно показать экран победы и выбор наград
        // Или автоматически вернуться в город
    }
    
    public void ReturnToCity()
    {
        SceneManager.LoadScene("City"); // Название сцены с городом
    }
}