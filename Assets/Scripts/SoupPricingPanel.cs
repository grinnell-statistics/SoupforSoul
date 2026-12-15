
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public sealed class SoupPricingPanel : MonoBehaviour
{
    [Serializable]
    private sealed class SoupRow
    {
        public RecipeSO soup;
        public SoupType soupType;
        public TMP_InputField priceInput;
        [Min(1)] public int defaultPrice = 5;
    }

    [SerializeField] private GameObject panel;
    [SerializeField] private SoupRow[] rows;
    [SerializeField] private TMP_Text errorText;
    [SerializeField, Min(1)] private int maximumPrice = 99;
    [SerializeField] private UnityEvent onPricesConfirmed = new UnityEvent();

    private bool awaitingConfirmation;
    private Dictionary<SoupType, int> selectedPrices;

    public void Open()
    {
        errorText.text = "";

        Dictionary<SoupType, int> prices =
            LevelManager.Instance.getCurrentLevel().soupPrices;

        foreach (SoupRow row in rows)
        {
            int price = prices.TryGetValue(row.soupType, out int savedPrice)
                ? savedPrice
                : row.defaultPrice;

            row.priceInput.contentType = TMP_InputField.ContentType.IntegerNumber;
            row.priceInput.SetTextWithoutNotify(
                Mathf.Clamp(price, 1, maximumPrice).ToString()
            );
        }

        awaitingConfirmation = true;
        panel.SetActive(true);
    }

    public void ConfirmPrices()
    {
        if (!awaitingConfirmation)
            return;

        selectedPrices = new Dictionary<SoupType, int>();

        for (int i = 0; i < rows.Length; i++)
        {
            SoupRow row = rows[i];

            if (row.soup == null || selectedPrices.ContainsKey(row.soupType))
            {
                errorText.text = "Soup pricing is missing a recipe or has a duplicate soup type.";
                Debug.LogError(
                    $"Soup Pricing Panel: check Rows → Element {i}.",
                    this
                );
                return;
            }

            if (!int.TryParse(row.priceInput.text, out int price) ||
                price < 1 || price > maximumPrice)
            {
                errorText.text =
                    $"Enter a whole-dollar price from $1 to ${maximumPrice} for each soup.";
                return;
            }

            selectedPrices.Add(row.soupType, price);
        }

        awaitingConfirmation = false;
        panel.SetActive(false);
        onPricesConfirmed.Invoke();
    }

    public Dictionary<SoupType, int> GetSelectedPrices()
    {
        return selectedPrices;
    }
}
