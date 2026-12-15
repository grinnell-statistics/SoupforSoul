using System.Collections.Generic;
using UnityEngine;

public class TrashCounter : BaseCounter
{
    public int trashCounter = 0;

    public Dictionary<IngredientType, int> wastedIngredients;

    public void Start()
    {
        wastedIngredients = new Dictionary<IngredientType, int>();

        foreach (IngredientType ingredientType in System.Enum.GetValues(typeof(IngredientType)))
        {
            wastedIngredients[ingredientType] = 0;
        }
    }
    public override void Interact(PlayerController player)
    {
        if (player.HasKitchenObject())
        {
            KitchenObject kitchenObject = player.GetKitchenObject();

            SoundManager.Instance.PlayTrashSound(transform.position);

            // Player is holding a Plate
            if (kitchenObject.TryGetPlate(out PlateKitchenObject plateKitchenObject))
            {
                foreach (KitchenObjectSO ingredientSO in plateKitchenObject.GetKitchenObjectSOList())
                {
                    if (wastedIngredients.ContainsKey(ingredientSO.ingredientType))
                    {
                        wastedIngredients[ingredientSO.ingredientType]++;
                    }
                }

                // Destroy the plate
                kitchenObject.DestroySelf();
                trashCounter++;
            }
            // Player is holding a single Ingredient
            else
            {
                IngredientType ingredientType = kitchenObject.GetKitchenObjectSO().ingredientType;
                // count the ingredients on the plate as wasted
                if (wastedIngredients.ContainsKey(ingredientType))
                {
                    wastedIngredients[ingredientType]++;
                }

                kitchenObject.DestroySelf();
                trashCounter++;
            }
        }
        else
        {
            // Player not carrying anything
        }
    }
}
