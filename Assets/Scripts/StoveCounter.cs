using UnityEngine;

public class StoveCounter : BaseCounter
{
    [SerializeField] public PotKitchenObject pot;

    // Tutorial
    [SerializeField] private KitchenObjectSO tutorialTomatoSlicesSO;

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

            // Check if tomato soup was successfully collected
            var ingredients = plate.GetKitchenObjectSOList();

            if (ingredients.Count > ingredientCountBefore &&
                ingredients.Count == 1 &&
                ingredients.Contains(tutorialTomatoSlicesSO))
            {
                TutorialManager.Instance?.CompleteStep(4);
            }

            return;
        }

        KitchenObjectSO ingredient =
            heldObject.GetKitchenObjectSO();

        // Player successfully adds ingredient to pot
        if (pot.TryAddIngredient(ingredient))
        {
            heldObject.DestroySelf();

            // Tutorial: tomato slices added to pot
            if (tutorialTomatoSlicesSO != null &&
                ingredient == tutorialTomatoSlicesSO)
            {
                TutorialManager.Instance?.CompletePotStep(transform);
            }
        }
    }
}