using System;
using UnityEngine;
using UnityEngine.UI;

public class PotIngredientDisplay : MonoBehaviour
{
    [Serializable]
    private class IngredientIcon
    {
        public KitchenObjectSO ingredient;
        public Sprite sprite;
    }

    [SerializeField] private PotKitchenObject pot;
    [SerializeField] private Image[] slots;
    [SerializeField] private IngredientIcon[] ingredientIcons;

    private void LateUpdate()
    {
        var ingredients = pot.GetKitchenObjectSOList();

        for (int i = 0; i < slots.Length; i++)
        {
            Sprite icon = i < ingredients.Count
                ? FindIcon(ingredients[i])
                : null;

            slots[i].sprite = icon;
            slots[i].enabled = icon != null;
        }
    }

    private Sprite FindIcon(KitchenObjectSO ingredient)
    {
        foreach (IngredientIcon entry in ingredientIcons)
        {
            if (entry.ingredient == ingredient)
            {
                return entry.sprite;
            }
        }

        return null;
    }
}