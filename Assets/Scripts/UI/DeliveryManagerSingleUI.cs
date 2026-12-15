using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DeliveryManagerSingleUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI recipeNameText;
    [SerializeField] private TextMeshProUGUI recipePriceText;
    [SerializeField] private Transform ingredientContainer;
    [SerializeField] private Transform ingredientTemplate;
    [SerializeField] private Image soupIcon;

    private void Awake()
    {
        ingredientTemplate.gameObject.SetActive(false);
    }

    public void SetRecipeSO(RecipeSO recipeSO)
    {
        recipeNameText.text = recipeSO.recipeName;
        soupIcon.sprite = recipeSO.soupIcon;
        recipePriceText.text = "$" + DeliveryManager.Instance.GetSoupPrice(recipeSO.soupType);
        
        foreach (Transform child in ingredientContainer)
        {
            if (child == ingredientTemplate) continue;
            Destroy(child.gameObject);
        }

        foreach (KitchenObjectSO kitchenObjectSO 
                 in recipeSO.kitchenObjectSOList)
        {
            Transform ingredientTransform =
                Instantiate(ingredientTemplate, ingredientContainer);

            ingredientTransform.gameObject.SetActive(true);

            ingredientTransform.GetComponent<Image>().sprite =
                kitchenObjectSO.sprite;
        }
    }
}