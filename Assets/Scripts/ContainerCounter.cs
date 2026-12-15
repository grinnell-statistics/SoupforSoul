using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class ContainerCounter : BaseCounter
{
    [SerializeField] private KitchenObjectSO kitchenObjectSO;
    [SerializeField] private GameObject containerIcon;
    [SerializeField] private Material grayMaterial;
    [SerializeField] private TextMeshProUGUI infoText;

    // Tutorial
    [SerializeField] private bool isTutorialTomatoCounter;

    public override void Interact(PlayerController player)
    {
        if (!player.HasKitchenObject())
        {
            IngredientType curIngredientType =
                kitchenObjectSO.ingredientType;

            if (LevelManager.Instance == null)
            {
                Debug.LogError("LevelManager is missing!");
                return;
            }

            if (LevelManager.Instance.getCurrentLevel()
                .ingredientCounts[curIngredientType] > 0)
            {
                // Decrease ingredient count
                LevelManager.Instance.getCurrentLevel()
                    .ingredientCounts[curIngredientType] -= 1;

                // Make icon gray when ingredient runs out
                if (LevelManager.Instance.getCurrentLevel()
                    .ingredientCounts[curIngredientType] == 0)
                {
                    Transform iconVisual =
                        containerIcon.transform.GetChild(0);

                    iconVisual.GetComponent<MeshRenderer>()
                        .material = grayMaterial;
                }

                // Give ingredient to player
                Transform kitchenObjectTransform =
                    Instantiate(kitchenObjectSO.prefab);

                kitchenObjectTransform
                    .GetComponent<KitchenObject>()
                    .SetKitchenObjectParent(player);

                // Tutorial: tomato successfully picked up
                if (isTutorialTomatoCounter)
                {
                    TutorialManager.Instance?.CompleteStep(0);
                }
            }
            else
            {
                DisplayMessage.Instance.DisplayInfo(
                    "You are out of this ingredient!",
                    infoText
                );
            }
        }
    }
}