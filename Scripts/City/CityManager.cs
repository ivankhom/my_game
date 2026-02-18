using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CityManager : MonoBehaviour
{
    public static CityManager Instance;
    
    [Header("UI элементы")]
    public GameObject buildingPanel;
    public TextMeshProUGUI buildingNameText;
    public TextMeshProUGUI buildingLevelText;
    public TextMeshProUGUI upgradeCostText;
    public Button upgradeButton;
    public Button closeButton;
    
    private CityBuilding currentSelectedBuilding;
    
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
        if (buildingPanel != null)
        {
            buildingPanel.SetActive(false);
        }
        else
        {
            Debug.LogError("buildingPanel не назначен в CityManager!");
        }
        
        if (closeButton != null)
        {
            closeButton.onClick.AddListener(ClosePanel);
        }

        if (upgradeButton != null)
        {
            upgradeButton.onClick.AddListener(OnUpgradeButtonClick);
        }
    }
    
  public void SelectBuilding(CityBuilding building)
{
    Debug.Log($"SelectBuilding получил: {building.buildingName}"); // Важно!
    
    currentSelectedBuilding = building;
    UpdateBuildingPanel();
    
    if (buildingPanel != null)
    {
        buildingPanel.SetActive(true);
        Debug.Log("buildingPanel включена");
    }
    else
    {
        Debug.LogError("buildingPanel = null!");
    }
}
    
    void UpdateBuildingPanel()
    {
        if (currentSelectedBuilding == null) return;
        
        if (buildingNameText != null)
            buildingNameText.text = currentSelectedBuilding.buildingName;
        
        if (buildingLevelText != null)
            buildingLevelText.text = $"Уровень: {currentSelectedBuilding.currentLevel}/{currentSelectedBuilding.maxLevel}";
        
        if (upgradeButton != null && upgradeCostText != null)
        {
            if (currentSelectedBuilding.currentLevel < currentSelectedBuilding.maxLevel)
            {
                int nextLevel = currentSelectedBuilding.currentLevel + 1;
                
                if (nextLevel < currentSelectedBuilding.upgradeCostGold.Length)
                {
                    int goldCost = currentSelectedBuilding.upgradeCostGold[nextLevel];
                    int woodCost = currentSelectedBuilding.upgradeCostWood[nextLevel];
                    int stoneCost = currentSelectedBuilding.upgradeCostStone[nextLevel];
                    
                    upgradeCostText.text = $"Стоимость: {goldCost}G  {woodCost}W  {stoneCost}S";
                    
                    if (ResourceManager.Instance != null)
                    {
                        bool hasResources = ResourceManager.Instance.HasEnoughResources(goldCost, woodCost, stoneCost);
                        upgradeButton.interactable = hasResources;
                    }
                }
            }
            else
            {
                upgradeCostText.text = "Максимальный уровень";
                upgradeButton.interactable = false;
            }
        }
    }
    
    public void OnUpgradeButtonClick()
    {
        if (currentSelectedBuilding != null)
        {
            if (currentSelectedBuilding.TryUpgrade())
            {
                UpdateBuildingPanel();
            }
        }
    }
    
    public void ClosePanel()
    {
        if (buildingPanel != null)
        {
            buildingPanel.SetActive(false);
        }
        currentSelectedBuilding = null;
    }
}