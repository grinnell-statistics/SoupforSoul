using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    private LevelConfig currentLevel;

    private Dictionary<IngredientType, int> quantityPurchased;

    private int currentBalance;

    public TMP_Text tomatoText;
    public TMP_Text carrotText;
    public TMP_Text onionText;
    public TMP_Text chickenText;
    public TMP_Text acquisitionInfoText;
    public TMP_Text inventoryMoneyText;

    public TextMeshProUGUI infoText;

    private void Start()
    {
        if (LevelManager.Instance != null)
        {
            currentLevel = LevelManager.Instance.getCurrentLevel();
        }
        else
        {
            // TEST MODE
            currentLevel = new LevelConfig
            {
                ingredientCounts = new Dictionary<IngredientType, int>
            {
                { IngredientType.TOMATO, 5 },
                { IngredientType.CARROT, 5 },
                { IngredientType.ONION, 5 },
                { IngredientType.CHICKEN, 5 }
            },

                ingredientPrices = new Dictionary<IngredientType, int>
            {
                { IngredientType.TOMATO, 5 },
                { IngredientType.CARROT, 5 },
                { IngredientType.ONION, 5 },
                { IngredientType.CHICKEN, 15 }
            },

                begBalance = 100
            };
        }

        // Initialize quantity purchased
        quantityPurchased = new Dictionary<IngredientType, int>();
        foreach (IngredientType type in Enum.GetValues(typeof(IngredientType)))
        {
            quantityPurchased[type] = 0;
        }

        //the reason we check if levelManager is null is because of the test mode. TO BE REMOVED LATER

        currentBalance = currentLevel.begBalance + (LevelManager.Instance != null ? DataManager.Instance.revenue : 0) - currentLevel.dailyOtherCost;

        if (LevelManager.Instance != null)
        {
            DataManager.Instance.revenue = 0;
        }

        UpdateInventoryUI();
    }

    // amount: can only be 5,10, or 15
    public void BuyIngredient(IngredientType type, int amount)
    {
        if (amount <= 0 || amount % 5 != 0)
            return;

        int packPrice = currentLevel.ingredientPrices[type];
        int totalCost = (amount / 5) * packPrice;

        if (currentBalance < totalCost)
        {
            DisplayMessage.Instance.DisplayInfo("Not enough money for this item.", infoText);
            return;
        }

        currentBalance -= totalCost;
        quantityPurchased[type] += amount;

        UpdateInventoryUI();
    }

    public int GetAvailableCount(IngredientType type)
    {
        return currentLevel.ingredientCounts[type] + quantityPurchased[type];
    }

    public Dictionary<IngredientType, int> GetQuantityPurchased()
    {
        return quantityPurchased;
    }

    public int GetCurrentBalance()
    {
        return currentBalance;
    }

    public void UpdateInventoryUI()
    {
        tomatoText.text = $"{GetAvailableCount(IngredientType.TOMATO)} Tomatoes";
        carrotText.text = $"{GetAvailableCount(IngredientType.CARROT)} Carrots";
        onionText.text = $"{GetAvailableCount(IngredientType.ONION)} Onions";
        chickenText.text = $"{GetAvailableCount(IngredientType.CHICKEN)} Chicken";

        inventoryMoneyText.text = $"You have ${currentBalance} and:";
    }

    // returns the currentLevel to other managers in this scene so all of them are using the same data
    public LevelConfig GetCurrentLevel()
    {
        return currentLevel;
    }
}
