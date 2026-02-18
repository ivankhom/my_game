using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ResourceManager : MonoBehaviour
{
    public static ResourceManager Instance;
    
    [Header("Текущие ресурсы")]
    public int gold = 100;
    public int wood = 50;
    public int stone = 25;
    
    [Header("UI")]
    public TextMeshProUGUI goldText;
    public TextMeshProUGUI woodText;
    public TextMeshProUGUI stoneText;
    
    void Awake()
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
    
    void Start()
    {
        UpdateUI();
    }
    
    public void AddResources(int addGold, int addWood, int addStone)
    {
        gold += addGold;
        wood += addWood;
        stone += addStone;
        UpdateUI();
    }
    
    public bool HasEnoughResources(int needGold, int needWood, int needStone)
    {
        return gold >= needGold && wood >= needWood && stone >= needStone;
    }
    
    public void SpendResources(int spendGold, int spendWood, int spendStone)
    {
        if (HasEnoughResources(spendGold, spendWood, spendStone))
        {
            gold -= spendGold;
            wood -= spendWood;
            stone -= spendStone;
            UpdateUI();
        }
    }
    
    void UpdateUI()
    {
        if (goldText != null)
            goldText.text = gold.ToString();
        if (woodText != null)
            woodText.text = wood.ToString();
        if (stoneText != null)
            stoneText.text = stone.ToString();
    }
}