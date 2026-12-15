using System;
using System.Collections.Generic;
using UnityEngine;

public class DataManager : MonoBehaviour
{
    public static DataManager Instance;


    // for in-game summary
    public int totalQuantitySold = 0;
    public int totalRevenue = 0;

    // Ingredients Database

    public Dictionary<IngredientType, int> curIngredients;
    public Dictionary<IngredientType, int> begIngredients;
    public Dictionary<IngredientType, int> ingredientPrices;

    public Dictionary<IngredientType, int> quantityPurchased;
    public Dictionary<IngredientType, int> quantityUsed;

    public Dictionary<IngredientType, int> quantityWasted;

    public Dictionary<IngredientType, int> remainingIngredients;
    public Dictionary<IngredientType, int> totalIngredientCosts;

    public string groupID;
    public string playerID;

    public int dayNumber = 0;

    public int moneyEarned = 0;

    // SoupSale Database
    [SerializeField] RecipeListSO recipeListSO;
    public Dictionary<SoupType, int> soupPrices;
    public Dictionary<SoupType, int> soupCosts;
    public Dictionary<SoupType, int> quantityOrdered;
    public Dictionary<SoupType, int> quantitySold;
    public int revenue;

    public int dailyOtherCost;
    public int dailyStartingBalance;
    public int dailyEndingBalance;
    public int profit;
    public int customerHappiness;


    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        // this script should be persistent across scenes
        DontDestroyOnLoad(gameObject);

    }

    public void Start()
    {
        ResetDailyData();
    }

    public void RecordIngredients(
        Dictionary<IngredientType, int> curIngredients, 
        Dictionary<IngredientType, int> begIngredients,
        Dictionary<IngredientType, int> ingredientPrices,
        int dayNumber)
    {
        this.begIngredients = new Dictionary<IngredientType, int>(begIngredients);

        InitializeIngredientData();

        // only for day one, set quantityPurchased to 0, since there is no purchase for the first day
        if (dayNumber == 1)
        {
            foreach (var ingredient in begIngredients)
            {
                quantityPurchased[ingredient.Key] = 0;
            }
        }

        this.curIngredients = new Dictionary<IngredientType, int>(curIngredients);
        this.ingredientPrices = new Dictionary<IngredientType, int>(ingredientPrices);
        this.dayNumber = dayNumber;
        this.remainingIngredients = new Dictionary<IngredientType, int>(curIngredients);


        foreach (var ingredient in curIngredients)
        {
            quantityUsed[ingredient.Key] = begIngredients[ingredient.Key] - ingredient.Value;
        }

        LevelConfig currentLevel = LevelManager.Instance.getCurrentLevel();
        dailyOtherCost = currentLevel.dailyOtherCost;
        dailyStartingBalance = currentLevel.begBalance;
        dailyEndingBalance = currentLevel.endBalance;

        UpdateTotalIngredientCosts();
        UpdateQuantityWasted();
    }

    // TO BE called at the intro screen button
    public void UpdateIDNumbers (string groupID, string playerID)
    {
        this.playerID = playerID;
        this.groupID = groupID;
    }

    // TO BE called at the shop screen
    public void UpdateQuantityPurchased (Dictionary<IngredientType, int> quantityPurchased)
    {
        this.quantityPurchased = new Dictionary<IngredientType, int>(quantityPurchased);
    }

    private IngredientType GetRawIngredientType(IngredientType type)
    {
        return type switch
        {
            IngredientType.TOMATOSLICES => IngredientType.TOMATO,
            IngredientType.CARROTSLICES => IngredientType.CARROT,
            IngredientType.ONIONSLICES => IngredientType.ONION,
            IngredientType.COOKEDCHICKEN => IngredientType.CHICKEN,
            _ => type
        };
    }

    // Calculates wasted ingredients as: total picked up from storage minus ingredients used in delivered soups.
    // Requires quantityUsed and quantitySold to be updated beforehand.

    private void UpdateQuantityWasted()
    {
        // Start with all raw ingredients taken out of storage today
        quantityWasted = new Dictionary<IngredientType, int>(quantityUsed);

        // Subtract ingredients used in soups actually delivered to customers
        foreach (RecipeSO recipe in recipeListSO.recipeSOList)
        {
            int bowlsSold = quantitySold[recipe.soupType];

            foreach (KitchenObjectSO ingredientSO in recipe.kitchenObjectSOList)
            {
                // if 5 bowls were sold of the soup, subtract 5 of this ingredient
                // so 5 of this ingredient was NOT wasted
                IngredientType rawType = GetRawIngredientType(ingredientSO.ingredientType);
                quantityWasted[rawType] -= bowlsSold;
            }
        }
    }
  
    private void UpdateTotalIngredientCosts()
    {
        foreach (var ingredient in quantityPurchased)
        {
            int ingredientCost = ingredient.Value * ingredientPrices[ingredient.Key];

            totalIngredientCosts[ingredient.Key] = ingredientCost;
        }
    }

    public void ResetDailyData()
    {
        //ingredient data
        curIngredients = new Dictionary<IngredientType, int>();
        begIngredients = new Dictionary<IngredientType, int>();
        ingredientPrices = new Dictionary<IngredientType, int>();

        // we don't reset quantityPurchased every day, because it is needed for the next day instead of the current one
        if (quantityPurchased == null)
        {
            quantityPurchased = new Dictionary<IngredientType, int>();
        }

        quantityUsed = new Dictionary<IngredientType, int>();
        quantityWasted = new Dictionary<IngredientType, int>();

        remainingIngredients = new Dictionary<IngredientType, int>();
        totalIngredientCosts = new Dictionary<IngredientType, int>();

        dayNumber = 0;

        //soup data
        soupPrices = new Dictionary<SoupType, int>();
        // we don't reset this to reach it from the delivery manager
        // if in the future ingredient prices also change, this needs to be updated
        //soupCosts = new Dictionary<SoupType, int>();
        quantityOrdered = new Dictionary<SoupType, int>();
        quantitySold = new Dictionary<SoupType, int>();

        foreach (SoupType type in Enum.GetValues(typeof(SoupType)))
        {
            soupPrices[type] = 0;
            // we don't reset this to reach it from the delivery manager
            // if in the future ingredient prices also change, this needs to be updated
            //soupCosts[type] = 0;
            quantityOrdered[type] = 0;
            quantitySold[type] = 0;
        }

        revenue = 0;
        profit = 0;
        customerHappiness = 0;
        dailyOtherCost = 0;
        dailyStartingBalance = 0;
        dailyEndingBalance = 0;
        moneyEarned = 0;
    }

    // each dictionary should have an entry per ingredient
    private void InitializeIngredientData()
    {
        // we don't reset it since it's needed for the next day, we just overwrite it
        //quantityPurchased = new Dictionary<IngredientType, int>();
        quantityUsed = new Dictionary<IngredientType, int>();
        quantityWasted = new Dictionary<IngredientType, int>();
        remainingIngredients = new Dictionary<IngredientType, int>();
        totalIngredientCosts = new Dictionary<IngredientType, int>();

        foreach (var ingredient in begIngredients)
        {
            IngredientType type = ingredient.Key;

            //quantityPurchased[type] = 0;
            quantityUsed[type] = 0;
            quantityWasted[type] = 0;
            remainingIngredients[type] = 0;
            totalIngredientCosts[type] = 0;
        }
    }

    public void UpdateSoupPrices(Dictionary<SoupType, int> soupPrices)
    {
        this.soupPrices = new Dictionary<SoupType, int>(soupPrices);
    }

    public void UpdateQuantitySold(Dictionary<SoupType, int> deliveredSoups)
    {
        quantitySold = new Dictionary<SoupType, int>(deliveredSoups);

        // update total soups sold variable
        foreach (int count in deliveredSoups.Values)
        {
            totalQuantitySold += count;
        }
    }

    public void UpdateQuantityOrdered(Dictionary<SoupType, int> deliveredSoups)
    {
        quantityOrdered = new Dictionary<SoupType, int>(deliveredSoups);
    }

    public void UpdateRevenue(int revenue)
    {
        this.revenue = revenue;
        totalRevenue += revenue;
    }

    public void UpdateSoupCosts(Dictionary<IngredientType, int> ingredientPrices)
    {
        Dictionary<SoupType, int> costsPerBowl = new Dictionary<SoupType, int>();
        float packAmount = 5f;

        foreach (RecipeSO recipe in recipeListSO.recipeSOList)
        {
            int totalCost = 0;
            foreach (KitchenObjectSO ingredient in recipe.kitchenObjectSOList)
            {
                // get the price of an individual ingredient and add it to the soup cost
                totalCost += Mathf.CeilToInt(ingredientPrices[ingredient.ingredientType] / packAmount);
            }
            costsPerBowl[recipe.soupType] = totalCost;
        }
        soupCosts = costsPerBowl;

        foreach (var entry in soupCosts)
        {
            SoupType soup = entry.Key;
            int cost = entry.Value;
            Debug.Log($"{soup} | Cost: ${cost}");
        }
    }


    // profit = souprevenue - the cost of ingredients picked up overall.
    public void UpdateProfit()
    {
        LevelConfig currentLevel = LevelManager.Instance.getCurrentLevel();
        int totalIngredientCost = 0;

        foreach (var ingredient in quantityUsed)
        {
            IngredientType type = ingredient.Key;
            int costPerIngredient = Mathf.CeilToInt(ingredientPrices[type] / 5f);
            totalIngredientCost += ingredient.Value * costPerIngredient;
        }

        profit = revenue - totalIngredientCost - currentLevel.dailyOtherCost;
    }

    public int GetLevelEndBalance()
    {
        LevelConfig currentLevel = LevelManager.Instance.getCurrentLevel();
        int balance = currentLevel.begBalance + revenue - currentLevel.dailyOtherCost;
        return balance;
    }

    public void UpdateCustomerHappiness(int customerHappiness)
    {
        this.customerHappiness = customerHappiness;
    }
}
