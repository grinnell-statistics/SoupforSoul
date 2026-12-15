using UnityEngine;

public class StoveCounter : BaseCounter
{
    [SerializeField] public PotKitchenObject pot;

    public override void Interact(PlayerController player)
    {
        if (pot == null || !player.HasKitchenObject())
        {
            return;
        }

        KitchenObject heldObject = player.GetKitchenObject();

        // Player is holding a bowl
        if (heldObject.TryGetPlate(out PlateKitchenObject plate))
        {
            int ingredientCountBefore =
                plate.GetKitchenObjectSOList().Count;

            plate.GetIngredientsFromPot(pot);

            var ingredients = plate.GetKitchenObjectSOList();

            if (ingredients.Count > ingredientCountBefore &&
                ingredients.Count == 1 &&
                ingredients[0].ingredientType ==
                    IngredientType.TOMATOSLICES)
            {
                TutorialManager.Instance?.CompleteStep(4);
            }

            return;
        }

        KitchenObjectSO ingredient =
            heldObject.GetKitchenObjectSO();

        if (pot.TryAddIngredient(ingredient))
        {
            heldObject.DestroySelf();

            // Tutorial: successfully added tomato slices
            if (ingredient.ingredientType ==
                IngredientType.TOMATOSLICES)
            {
                Debug.Log("Tutorial: Tomato added to pot");

                TutorialManager.Instance?.CompletePotStep(
                    transform
                );
            }
        }
    }
}