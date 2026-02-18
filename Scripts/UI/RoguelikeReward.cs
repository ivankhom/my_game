using UnityEngine;

public class RoguelikeReward : MonoBehaviour
{
    public void ShowRewards()
    {
        // Создаем 3 случайных баффа
        // 1. Увеличить урон на 20%
        // 2. Увеличить скорость атаки на 15%
        // 3. Добавить 10% вампиризма
    }

    public void ApplyBuff(string buffType, UnitAI[] playerUnits)
    {
        foreach (UnitAI unit in playerUnits)
        {
            if (buffType == "Damage")
                unit.damageMultiplier += 0.2f;
            else if (buffType == "AttackSpeed")
                unit.attackSpeedMultiplier += 0.15f;
        }
    }
}