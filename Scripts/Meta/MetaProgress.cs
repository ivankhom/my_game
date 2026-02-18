using UnityEngine;
using System.Collections.Generic;

public class MetaProgress : MonoBehaviour
{
    public static MetaProgress Instance;
    
    // Словари для хранения баффов
    private Dictionary<string, float> permanentBuffs = new Dictionary<string, float>();
    
    [Header("Начальные значения")]
    public float baseWarriorDamage = 1f;
    public float baseArcherSpeed = 1f;
    
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    public void AddBonus(string bonusType, float value)
    {
        if (permanentBuffs.ContainsKey(bonusType))
        {
            permanentBuffs[bonusType] += value;
        }
        else
        {
            permanentBuffs.Add(bonusType, value);
        }
        
        Debug.Log($"Мета-прогрессия: {bonusType} увеличен на {value}. Всего: {GetBonus(bonusType)}");
    }
    
    public float GetBonus(string bonusType)
    {
        if (permanentBuffs.ContainsKey(bonusType))
        {
            return permanentBuffs[bonusType];
        }
        return 0f;
    }
    
    // Применение баффов к отрядам в битве
    public void ApplyBuffsToUnits(GameObject[] playerUnits)
    {
        foreach (GameObject unit in playerUnits)
        {
            UnitAI unitAI = unit.GetComponent<UnitAI>();
            if (unitAI != null)
            {
                // Применяем все накопленные баффы
                unitAI.damageMultiplier = 1f + GetBonus("WarriorDamage");
                unitAI.attackSpeedMultiplier = 1f + GetBonus("AttackSpeed");
                // и так далее
            }
        }
    }
}