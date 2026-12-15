using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class LevelConfig
{
    public int dayNumber;
    public float timeLimit;

    public Dictionary<IngredientType, int> ingredientCountsBeg;
    public Dictionary<IngredientType, int> ingredientCounts;

    // Each price represents the cost of 5 ingredients
    public Dictionary<IngredientType, int> ingredientPrices;
    public Dictionary<SoupType, int> soupPrices;

    public int begBalance;
    public int endBalance;
    public int dailyOtherCost;
    public int endingHappiness;
}

public class LevelManager : MonoBehaviour
{
    [SerializeField] private SubmitData submitData;
    [SerializeField] private int currentLevelIndex;

    public static LevelManager Instance;

    private List<LevelConfig> levels;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);

        currentLevelIndex = 0;
        levels = new List<LevelConfig>();

        InitializeLevel1();
    }

    public LevelConfig getCurrentLevel()
    {
        return levels[currentLevelIndex];
    }

    private void InitializeLevel1()
    {
        LevelConfig level1 = new LevelConfig
        {
            dayNumber = 1,
            timeLimit = 300f,

            ingredientCounts = new Dictionary<IngredientType, int>
            {
                { IngredientType.TOMATO, 2 },
                { IngredientType.CARROT, 2 },
                { IngredientType.ONION, 2 },
                { IngredientType.CHICKEN, 2 },
                { IngredientType.TOMATOSLICES, 0 },
                { IngredientType.CARROTSLICES, 0 },
                { IngredientType.ONIONSLICES, 0 },
                { IngredientType.COOKEDCHICKEN, 0 }
            },

            ingredientPrices = new Dictionary<IngredientType, int>
            {
                // Raw ingredients: price per 5-pack
                { IngredientType.CARROT, 5 },
                { IngredientType.ONION, 5 },
                { IngredientType.TOMATO, 10 },
                { IngredientType.CHICKEN, 15 },

                // Pre-prepared ingredients
                { IngredientType.CARROTSLICES, 10 },
                { IngredientType.ONIONSLICES, 10 },
                { IngredientType.TOMATOSLICES, 20 },
                { IngredientType.COOKEDCHICKEN, 25 }
            },

            soupPrices = new Dictionary<SoupType, int>
            {
                { SoupType.ONION_SOUP, 4 },
                { SoupType.TOMATO_SOUP, 5 },
                { SoupType.CARROT_SOUP, 5 },
                { SoupType.CHICKEN_SOUP, 7 },
                { SoupType.VEGGIE_SOUP, 6 }
            },

            begBalance = 50,
            endBalance = 0,
            dailyOtherCost = 5
        };

        level1.ingredientCountsBeg =
            new Dictionary<IngredientType, int>(
                level1.ingredientCounts
            );

        levels.Add(level1);
    }

    private void InitializeLevel2(
        Dictionary<IngredientType, int> ingredientCountsNextDay,
        Dictionary<SoupType, int> newSoupPrices)
    {
        LevelConfig previousLevel =
            levels[currentLevelIndex - 1];

        LevelConfig level2 = new LevelConfig
        {
            dayNumber = 2,
            timeLimit = 300f,

            ingredientCountsBeg =
                new Dictionary<IngredientType, int>(
                    ingredientCountsNextDay
                ),

            ingredientCounts =
                new Dictionary<IngredientType, int>(
                    ingredientCountsNextDay
                ),

            ingredientPrices =
                new Dictionary<IngredientType, int>(
                    previousLevel.ingredientPrices
                ),

            soupPrices =
                new Dictionary<SoupType, int>(
                    newSoupPrices
                ),

            begBalance = previousLevel.endBalance,
            dailyOtherCost = previousLevel.dailyOtherCost
        };

        levels.Add(level2);

        Debug.Log(level2.begBalance);

        foreach (var soup in level2.soupPrices)
        {
            Debug.Log(
                $"Soup: {soup.Key}, Price: {soup.Value}"
            );
        }

        foreach (var ingredient in level2.ingredientCounts)
        {
            Debug.Log(
                $"Ingredient: {ingredient.Key}, Count: {ingredient.Value}"
            );
        }
    }

    private void InitializeLevel3(
        Dictionary<IngredientType, int> ingredientCountsNextDay,
        Dictionary<SoupType, int> newSoupPrices)
    {
        LevelConfig previousLevel =
            levels[currentLevelIndex - 1];

        LevelConfig level3 = new LevelConfig
        {
            dayNumber = 3,
            timeLimit = 300f,

            ingredientCountsBeg =
                new Dictionary<IngredientType, int>(
                    ingredientCountsNextDay
                ),

            ingredientCounts =
                new Dictionary<IngredientType, int>(
                    ingredientCountsNextDay
                ),

            ingredientPrices =
                new Dictionary<IngredientType, int>(
                    previousLevel.ingredientPrices
                ),

            soupPrices =
                new Dictionary<SoupType, int>(
                    newSoupPrices
                ),

            begBalance = previousLevel.endBalance,
            dailyOtherCost = previousLevel.dailyOtherCost
        };

        levels.Add(level3);
    }

    private void Start()
    {
        // Initialize soup costs after Awake has completed
        // for all active managers in the starting scene.
        DataManager.Instance.UpdateSoupCosts(
            getCurrentLevel().ingredientPrices
        );
    }

    public void EndLevel()
    {
        LevelConfig currentLevel = getCurrentLevel();

        Debug.Log(
            "The level that just ended was day " +
            currentLevel.dayNumber
        );

        DeliveryManager.Instance.StopDelivery();

        DataManager.Instance.UpdateSoupPrices(
            currentLevel.soupPrices
        );

        DataManager.Instance.UpdateSoupCosts(
            currentLevel.ingredientPrices
        );

        DataManager.Instance.RecordIngredients(
            currentLevel.ingredientCounts,
            currentLevel.ingredientCountsBeg,
            currentLevel.ingredientPrices,
            currentLevel.dayNumber
        );

        currentLevel.endingHappiness =
            DeliveryManager.Instance.GetCustomerHappiness();

        submitData.SubmitUpload();

        // Game end
        if (currentLevelIndex >= 2)
        {
            Loader.Load(Loader.Scene.EndingScene);
        }
        else
        {
            Loader.Load(Loader.Scene.CafeSummary);
        }
    }

    public void NextLevel(
        Dictionary<IngredientType, int> quantityPurchased,
        Dictionary<SoupType, int> newSoupPrices)
    {
        StartCoroutine(
            AdvanceToNextLevel(
                quantityPurchased,
                newSoupPrices
            )
        );
    }

    private IEnumerator AdvanceToNextLevel(
        Dictionary<IngredientType, int> quantityPurchased,
        Dictionary<SoupType, int> newSoupPrices)
    {
        // Wait for the previous day's upload
        while (submitData.IsUploading)
        {
            yield return null;
        }

        DataManager.Instance.UpdateQuantityPurchased(
            quantityPurchased
        );

        if (currentLevelIndex + 1 >= 3)
        {
            yield break;
        }

        currentLevelIndex++;

        Dictionary<IngredientType, int> ingredientCountsNextDay =
            new Dictionary<IngredientType, int>();

        LevelConfig previousLevel =
            levels[currentLevelIndex - 1];

        // Remaining ingredients + purchased ingredients
        foreach (var ingredient in previousLevel.ingredientCounts)
        {
            IngredientType type = ingredient.Key;

            int purchasedAmount = 0;

            quantityPurchased.TryGetValue(
                type, out purchasedAmount
            );

            ingredientCountsNextDay[type] =
                ingredient.Value + purchasedAmount;
        }

        if (currentLevelIndex == 1)
        {
            InitializeLevel2(
                ingredientCountsNextDay,
                newSoupPrices
            );
        }
        else if (currentLevelIndex == 2)
        {
            InitializeLevel3(
                ingredientCountsNextDay,
                newSoupPrices
            );
        }

        // Reset previous day's data
        DataManager.Instance.ResetDailyData();

        // Initialize soup costs for the new day
        DataManager.Instance.UpdateSoupCosts(
            getCurrentLevel().ingredientPrices
        );

        // Load gameplay scene
        Loader.Load(Loader.Scene.CafeDemo_Design);
    }

    public float GetPreviousDayHappiness()
    {
        if (currentLevelIndex == 0)
        {
            return 50f;
        }

        return levels[currentLevelIndex - 1].endingHappiness;
    }
}