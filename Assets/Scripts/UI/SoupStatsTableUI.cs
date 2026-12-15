using System.Collections.Generic;
using UnityEngine;

public class SoupStatsTableUI : MonoBehaviour
{
    [SerializeField] private SoupStatRowUI rowTemplate; // Drag the hidden SoupStatRow from the scene here
    [SerializeField] private RecipeListSO recipeListSO;

    private List<GameObject> spawnedRows = new List<GameObject>();

    private void Awake()
    {
        // Make sure the template itself stays hidden
        rowTemplate.gameObject.SetActive(false);
    }

    private void OnEnable()
    {
        RefreshTable();
    }

    public void RefreshTable()
    {
        // Delete only the spawned copies (never delete rowTemplate or HeaderRow)
        foreach (GameObject row in spawnedRows)
        {
            Destroy(row);
        }
        spawnedRows.Clear();

        foreach (RecipeSO recipe in recipeListSO.recipeSOList)
        {
            SoupStatRowUI newRow = Instantiate(rowTemplate, transform);
            newRow.gameObject.SetActive(true); // Turn the copy on
            spawnedRows.Add(newRow.gameObject);

            int ingredientCount = recipe.kitchenObjectSOList.Count;
            int costPerBowl = DataManager.Instance.soupCosts[recipe.soupType];
            int playerPrice = DeliveryManager.Instance.GetSoupPrice(recipe.soupType);
            int soldYesterday = DeliveryManager.Instance.deliveredSoups[recipe.soupType];

            newRow.SetRowData(recipe.recipeName, ingredientCount, costPerBowl, playerPrice, soldYesterday);
        }
    }
}