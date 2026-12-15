using TMPro;
using UnityEngine;

public class PurchasingUIManager : MonoBehaviour
{

    public GameObject dailyPrepTitle;
    public GameObject inventoryTitle;
    public GameObject purchasingList;
    public GameObject purchasingDetailPanel;

    public GameObject soupStatsTable;
    public GameObject soupStatsTitle;

    [SerializeField] private SoupPricingPanel soupPricingUI;

    public InventoryManager inventoryManager;
    public TMP_Text acquisitionTitle;
    public TMP_Text option1Text;
    public TMP_Text option2Text;
    public TMP_Text option3Text;

    public IngredientType selectedIngredient = IngredientType.TOMATO;

    private LevelConfig currentLevel;

    private void Start()
    {
        currentLevel = inventoryManager.GetCurrentLevel();
        ShowInventory();
    }

    public void ShowInventory()
    {
        purchasingDetailPanel.SetActive(false);
        dailyPrepTitle.SetActive(true);
        inventoryTitle.SetActive(true);
        purchasingList.SetActive(true);
        soupStatsTable.SetActive(true);
        soupStatsTitle.SetActive(true);
    }

    public void ShowAcquisition()
    {
        dailyPrepTitle.SetActive(false);
        inventoryTitle.SetActive(false);
        purchasingList.SetActive(false);
        soupStatsTable.SetActive(false);
        soupStatsTitle.SetActive(false);
        purchasingDetailPanel.SetActive(true);
    }

    public void ShowSoupPricing()
    {
        soupPricingUI.Open();

        dailyPrepTitle.SetActive(false);
        inventoryTitle.SetActive(false);
        purchasingList.SetActive(false);
        soupStatsTable.SetActive(false);
        soupStatsTitle.SetActive(false);
        purchasingDetailPanel.SetActive(false);
    }

    public void ShowTomatoAcquisition()
    {
        OpenAcquisition(IngredientType.TOMATO);
    }

    public void ShowCarrotAcquisition()
    {
        OpenAcquisition(IngredientType.CARROT);
    }

    public void ShowOnionAcquisition()
    {
        OpenAcquisition(IngredientType.ONION);
    }

    public void ShowChickenAcquisition()
    {
        OpenAcquisition(IngredientType.CHICKEN);
    }

    private void OpenAcquisition(IngredientType ingredient)
    {
        selectedIngredient = ingredient;

        acquisitionTitle.text = $"Acquisition: {GetPurchaseOptions().Plural}";

        UpdatePurchaseOptions();
        UpdateAcquisitionInfo();
        ShowAcquisition();
    }

    private (string Singular, string Plural, int PackPrice)
        GetPurchaseOptions()
    {
        int packPrice = currentLevel.ingredientPrices[selectedIngredient];

        return selectedIngredient switch
        {
            IngredientType.TOMATO => ("Tomato", "Tomatoes", packPrice),
            IngredientType.CARROT => ("Carrot", "Carrots", packPrice),
            IngredientType.ONION => ("Onion", "Onions", packPrice),
            IngredientType.CHICKEN => ("Chicken", "Chicken", packPrice),
            _ => default
        };
    }

    public void UpdatePurchaseOptions()
    {
        var options = GetPurchaseOptions();

        option1Text.text = $"5 {options.Plural} for ${options.PackPrice}";
        option2Text.text = $"10 {options.Plural} for ${options.PackPrice * 2}";
        option3Text.text = $"20 {options.Plural} for ${options.PackPrice * 4}";
    }

    public void UpdateAcquisitionInfo()
    {
        var options = GetPurchaseOptions();

        int count = inventoryManager.GetAvailableCount(selectedIngredient);

        string ingredientName = count == 1
            ? options.Singular
            : options.Plural;

        inventoryManager.acquisitionInfoText.text =
            $"You have {count} {ingredientName} and ${inventoryManager.GetCurrentBalance()}";
    }

    public void BuySelectedOption(int option)
    {
        int amount;

        switch (option)
        {
            case 1:
                amount = 5;
                break;

            case 2:
                amount = 10;
                break;

            case 3:
                amount = 20;
                break;

            default:
                return;
        }

        inventoryManager.BuyIngredient(selectedIngredient, amount);

        UpdateAcquisitionInfo();
    }

    public void BuyOption1()
    {
        BuySelectedOption(1);
    }

    public void BuyOption2()
    {
        BuySelectedOption(2);
    }

    public void BuyOption3()
    {
        BuySelectedOption(3);
    }

    public void PlayNextLevel()
    {
        currentLevel.endBalance = inventoryManager.GetCurrentBalance();

        LevelManager.Instance.NextLevel(
            inventoryManager.GetQuantityPurchased(),
            soupPricingUI.GetSelectedPrices()
        );
    }
}