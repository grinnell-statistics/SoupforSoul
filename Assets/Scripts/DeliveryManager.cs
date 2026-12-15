using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class DeliveryManager : MonoBehaviour
{
    public Dictionary<SoupType, int> deliveredSoups;
    public Dictionary<SoupType, int> recipesOrdered;

    private bool isDeliveryActive = false;

    // Tutorial
    [SerializeField] private RecipeSO tomatoSoupRecipe;
    private bool tutorialActive = false;

    public event EventHandler OnRecipeSpawned;
    public event EventHandler OnRecipeCompleted;
    public event EventHandler OnRecipeSuccess;
    public event EventHandler OnRecipeFailed;

    public static DeliveryManager Instance { get; private set; }

    [SerializeField] private RecipeListSO recipeListSO;
    [SerializeField] private TextMeshProUGUI infoText;

    public int revenue = 0;

    private List<RecipeSO> waitingRecipeSOList;
    private float spawnRecipeTimer;
    private float spawnRecipeTimerMax = 8f;
    private int waitingRecipesMax = 4;

    // Soup pricing model
    private Dictionary<SoupType, float> demandScores =
        new Dictionary<SoupType, float>();

    private float averageMenuDemand = 1f;

    // Customer happiness
    [SerializeField] private float customerHappiness = 50f;
    [SerializeField] private float validRecipeBonus = 10f;
    [SerializeField] private float invalidRecipePenalty = 5f;
    [SerializeField] private float waitingPenalty = 5f;
    [SerializeField] private float maxWaitTime = 30f;

    private float timeSinceLastValidDelivery = 0f;

    private void Awake()
    {
        Instance = this;

        waitingRecipeSOList = new List<RecipeSO>();

        deliveredSoups = new Dictionary<SoupType, int>();
        recipesOrdered = new Dictionary<SoupType, int>();

        foreach (SoupType soupType in Enum.GetValues(typeof(SoupType)))
        {
            deliveredSoups[soupType] = 0;
            recipesOrdered[soupType] = 0;
        }

        spawnRecipeTimer = 2f;
    }

    private void Update()
    {
        // Pause random orders and waiting penalties during tutorial
        if (!isDeliveryActive || tutorialActive) return;

        if (demandScores.Count == 0)
        {
            InitializeDailyDemand();
        }

        // Penalize happiness if customers are waiting
        if (waitingRecipeSOList.Count > 0)
        {
            timeSinceLastValidDelivery += Time.deltaTime;

            if (timeSinceLastValidDelivery >= maxWaitTime)
            {
                customerHappiness -= waitingPenalty;

                customerHappiness = Mathf.Clamp(
                    customerHappiness, 0f, 100f
                );

                timeSinceLastValidDelivery = 0f;
            }
        }
        else
        {
            timeSinceLastValidDelivery = 0f;
        }

        // Everything is too expensive, nobody orders
        if (averageMenuDemand <= 0.01f) return;

        // Spawn recipes based on customer demand
        spawnRecipeTimer -= Time.deltaTime;

        if (spawnRecipeTimer <= 0)
        {
            // Higher demand = faster orders
            // Lower demand = slower orders
            spawnRecipeTimer =
                spawnRecipeTimerMax / averageMenuDemand;

            if (waitingRecipeSOList.Count < waitingRecipesMax)
            {
                if (SoupPricingModel.TryPickWeightedSoup(
                    demandScores, out SoupType chosenSoup))
                {
                    RecipeSO chosenRecipeSO = null;

                    foreach (RecipeSO recipe in recipeListSO.recipeSOList)
                    {
                        if (recipe.soupType == chosenSoup)
                        {
                            chosenRecipeSO = recipe;
                            break;
                        }
                    }

                    if (chosenRecipeSO != null)
                    {
                        waitingRecipeSOList.Add(chosenRecipeSO);

                        recipesOrdered[chosenRecipeSO.soupType]++;

                        OnRecipeSpawned?.Invoke(
                            this, EventArgs.Empty
                        );
                    }
                }
            }
        }
    }

    private void UpdateCustomerHappiness(bool validRecipe)
    {
        if (validRecipe)
        {
            customerHappiness += validRecipeBonus;
            timeSinceLastValidDelivery = 0f;
        }
        else
        {
            customerHappiness -= invalidRecipePenalty;
        }

        customerHappiness = Mathf.Clamp(
            customerHappiness, 0f, 100f
        );
    }

    public int GetCustomerHappiness()
    {
        return Mathf.RoundToInt(customerHappiness);
    }

    public int GetSoupPrice(SoupType soupType)
    {
        return LevelManager.Instance
            .getCurrentLevel().soupPrices[soupType];
    }

    private bool DoesPlateMatchRecipe(
        RecipeSO recipe,
        PlateKitchenObject plate)
    {
        List<KitchenObjectSO> unmatchedIngredients =
            new List<KitchenObjectSO>(
                plate.GetKitchenObjectSOList()
            );

        foreach (KitchenObjectSO recipeIngredient
                 in recipe.kitchenObjectSOList)
        {
            int matchIndex =
                unmatchedIngredients.IndexOf(recipeIngredient);

            if (matchIndex == -1)
            {
                return false;
            }

            unmatchedIngredients.RemoveAt(matchIndex);
        }

        return unmatchedIngredients.Count == 0;
    }

    public void DeliverRecipe(PlateKitchenObject plateKitchenObject)
    {
        if (!isDeliveryActive) return;

        for (int i = 0; i < waitingRecipeSOList.Count; i++)
        {
            RecipeSO waitingRecipeSO = waitingRecipeSOList[i];

            Debug.Log("Checking..." + waitingRecipeSO.recipeName);

            if (DoesPlateMatchRecipe(
                waitingRecipeSO, plateKitchenObject))
            {
                Debug.Log("Player delivered the correct recipe!");

                deliveredSoups[waitingRecipeSO.soupType]++;

                UpdateCustomerHappiness(true);

                waitingRecipeSOList.RemoveAt(i);

                revenue += GetSoupPrice(waitingRecipeSO.soupType);

                OnRecipeCompleted?.Invoke(
                    this, EventArgs.Empty
                );

                OnRecipeSuccess?.Invoke(
                    this, EventArgs.Empty
                );

                // Complete tutorial after delivering Tomato Soup
                if (tutorialActive &&
                    waitingRecipeSO.soupType == SoupType.TOMATO_SOUP)
                {
                    tutorialActive = false;

                    spawnRecipeTimer = 2f;
                    timeSinceLastValidDelivery = 0f;

                    // FIX: Finish tutorial regardless of current step
                    // Hide tutorial arrow and start countdown
                    if (TutorialManager.Instance != null)
                    {
                        TutorialManager.Instance.FinishTutorial();
                    }
                    else
                    {
                        Debug.LogError("TutorialManager is missing!");

                        TimerManager.Instance.StartTimer(
                            LevelManager.Instance
                                .getCurrentLevel().timeLimit
                        );
                    }

                    // Initialize normal price-based demand
                    InitializeDailyDemand();

                    Debug.Log("Tutorial completed!");
                }

                return;
            }
        }

        Debug.Log("Player did not deliver a correct recipe");

        // No happiness penalty during tutorial
        if (!tutorialActive)
        {
            UpdateCustomerHappiness(false);
        }

        OnRecipeFailed?.Invoke(this, EventArgs.Empty);

        DisplayMessage.Instance.DisplayInfo(
            "You did not deliver a valid recipe!",
            infoText
        );
    }

    public List<RecipeSO> GetWaitingRecipeSOList()
    {
        return waitingRecipeSOList;
    }

    public int CalculateRevenue()
    {
        int totalRevenue = 0;

        foreach (var recipe in recipeListSO.recipeSOList)
        {
            int amount = deliveredSoups[recipe.soupType];

            totalRevenue +=
                amount * GetSoupPrice(recipe.soupType);
        }

        return totalRevenue;
    }

    private void SetWaitingRecipesMax()
    {
        if (customerHappiness < 25f)
            waitingRecipesMax = 2;
        else if (customerHappiness < 50f)
            waitingRecipesMax = 3;
        else if (customerHappiness < 75f)
            waitingRecipesMax = 4;
        else
            waitingRecipesMax = 5;
    }

    // Initialize demand for each soup based on pricing
    private void InitializeDailyDemand()
    {
        demandScores.Clear();

        float totalDemand = 0f;

        Debug.Log(
            $"[DemandInit] Recipe count: {recipeListSO.recipeSOList.Count}"
        );

        foreach (RecipeSO recipe in recipeListSO.recipeSOList)
        {
            int playerPrice = GetSoupPrice(recipe.soupType);

            int ingredientCost =
                DataManager.Instance.soupCosts[recipe.soupType];

            float score = SoupPricingModel.GetDemandScore(
                playerPrice, ingredientCost
            );

            demandScores[recipe.soupType] = score;

            totalDemand += score;

            Debug.Log(
                $"[DemandInit] {recipe.soupType} | " +
                $"Price: ${playerPrice} | " +
                $"Cost: ${ingredientCost} | " +
                $"Fair: ${SoupPricingModel.GetFairPrice(ingredientCost)} | " +
                $"Score: {score}"
            );
        }

        averageMenuDemand = recipeListSO.recipeSOList.Count > 0
            ? totalDemand / recipeListSO.recipeSOList.Count
            : 0f;

        Debug.Log(
            $"[DemandInit] Average Menu Demand: {averageMenuDemand}"
        );
    }

    public void StartDelivery()
    {
        customerHappiness =
            LevelManager.Instance.GetPreviousDayHappiness();

        SetWaitingRecipesMax();

        isDeliveryActive = true;

        // Tutorial only happens on Day 1
        tutorialActive =
            LevelManager.Instance.getCurrentLevel().dayNumber == 1;

        if (tutorialActive)
        {
            // Validate Tomato Soup recipe
            if (tomatoSoupRecipe == null ||
                tomatoSoupRecipe.soupType != SoupType.TOMATO_SOUP)
            {
                Debug.LogError(
                    "Assign the Tomato Soup recipe in DeliveryManager!"
                );

                isDeliveryActive = false;
                tutorialActive = false;
                return;
            }

            // Guaranteed first order regardless of price
            waitingRecipeSOList.Add(tomatoSoupRecipe);

            recipesOrdered[tomatoSoupRecipe.soupType]++;

            OnRecipeSpawned?.Invoke(
                this, EventArgs.Empty
            );
        }
        else
        {
            // Normal price-based demand on Day 2 and Day 3
            InitializeDailyDemand();
        }
    }

    public void StopDelivery()
    {
        DataManager.Instance.UpdateQuantitySold(deliveredSoups);
        DataManager.Instance.UpdateQuantityOrdered(recipesOrdered);
        DataManager.Instance.UpdateRevenue(revenue);
        DataManager.Instance.UpdateProfit();

        DataManager.Instance.UpdateCustomerHappiness(
            GetCustomerHappiness()
        );

        isDeliveryActive = false;
        tutorialActive = false;
    }

    public void ResetDelivery()
    {
        waitingRecipeSOList.Clear();

        recipesOrdered = new Dictionary<SoupType, int>();

        revenue = 0;
        spawnRecipeTimer = 2f;

        isDeliveryActive = false;
        tutorialActive = false;

        // Reset pricing demand
        demandScores.Clear();
        averageMenuDemand = 1f;

        foreach (SoupType soupType in Enum.GetValues(typeof(SoupType)))
        {
            deliveredSoups[soupType] = 0;
            recipesOrdered[soupType] = 0;
        }

        timeSinceLastValidDelivery = 0f;
    }
}