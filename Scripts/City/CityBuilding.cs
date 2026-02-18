using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CityBuilding : MonoBehaviour
{
    [Header("Настройки здания")]
    public string buildingName = "Казарма";
    public int currentLevel = 0; // 0 - руины, 1, 2, 3 - восстановленные уровни
    public int maxLevel = 3;
    
    [Header("Стоимость восстановления")]
    public int[] upgradeCostGold; // Массив: сколько золота нужно для каждого уровня
    public int[] upgradeCostWood;
    public int[] upgradeCostStone;
    
    [Header("Визуал")]
    public GameObject[] levelVisuals; // Префабы для каждого уровня
    
    [Header("Награда за восстановление")]
    public string bonusType = "WarriorDamage";
    public float[] bonusValue;
    
    void Start()
    {
        // Показываем правильную версию здания
        UpdateVisuals();
    }
    
    // Вызывается при клике на здание
   void OnMouseDown()
{
    Debug.Log($"Клик по зданию: {buildingName}"); // ОБЯЗАТЕЛЬНО
    
    if (CityManager.Instance != null)
    {
        CityManager.Instance.SelectBuilding(this);
        Debug.Log("SelectBuilding вызван"); // Добавь эту строку
    }
    else
    {
        Debug.LogError("CityManager.Instance = null!");
    }
}
    
    // Альтернативный метод для UI кнопок (если используешь UI)
    public void OnBuildingButtonClick()
    {
        if (CityManager.Instance != null)
        {
            CityManager.Instance.SelectBuilding(this);
        }
    }
    
    // Попытка улучшить здание
    public bool TryUpgrade()
    {
        // Проверяем, не максимальный ли уже уровень
        if (currentLevel >= maxLevel)
        {
            Debug.Log("Здание уже полностью восстановлено");
            return false;
        }
        
        int nextLevel = currentLevel + 1;
        
        // Проверяем, не выходит ли индекс за пределы массива
        if (nextLevel >= upgradeCostGold.Length)
        {
            Debug.LogError("Не хватает данных о стоимости для уровня " + nextLevel);
            return false;
        }
        
        int goldCost = upgradeCostGold[nextLevel];
        int woodCost = upgradeCostWood[nextLevel];
        int stoneCost = upgradeCostStone[nextLevel];
        
        // Проверяем, хватает ли ресурсов
        if (ResourceManager.Instance != null && 
            ResourceManager.Instance.HasEnoughResources(goldCost, woodCost, stoneCost))
        {
            // Списываем ресурсы
            ResourceManager.Instance.SpendResources(goldCost, woodCost, stoneCost);
            
            // Улучшаем здание
            currentLevel = nextLevel;
            UpdateVisuals();
            
            // Даем постоянный бафф
            if (MetaProgress.Instance != null && nextLevel < bonusValue.Length)
            {
                MetaProgress.Instance.AddBonus(bonusType, bonusValue[nextLevel]);
            }
            
            Debug.Log($"Здание {buildingName} улучшено до уровня {currentLevel}");
            return true;
        }
        else
        {
            Debug.Log("Не хватает ресурсов!");
            return false;
        }
    }
    
    void UpdateVisuals()
    {
        // Проверяем, есть ли визуалы
        if (levelVisuals == null || levelVisuals.Length == 0) return;
        
        // Отключаем все визуалы
        foreach (GameObject visual in levelVisuals)
        {
            if (visual != null)
                visual.SetActive(false);
        }
        
        // Включаем нужный уровень
        if (currentLevel < levelVisuals.Length && levelVisuals[currentLevel] != null)
        {
            levelVisuals[currentLevel].SetActive(true);
        }
    }
}