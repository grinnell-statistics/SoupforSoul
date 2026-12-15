using System.Collections.Generic;
using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class EndOfDaySummaryUI : MonoBehaviour
{
    [Header("Header")]
    [SerializeField] private TMP_Text dayTitleText;
    [SerializeField] private TMP_Text balanceText;

    [Header("Financial Overview")]
    [SerializeField] private TMP_Text revenueText;
    [SerializeField] private TMP_Text utilityCosts;
    [SerializeField] private TMP_Text totalProfitText;

    [Header("Restaurant Performance")]
    [SerializeField] private TMP_Text totalOrdersText;
    [SerializeField] private TMP_Text happinessText;
    [SerializeField] private Slider happinessSlider;
    [SerializeField] private Transform soupListContainer;

    [Header("Ingredient Waste")]
    [SerializeField] private TMP_Text totalWastedText;
    [SerializeField] private Transform wasteListContainer;

    [Header("Shared Row Prefab")]
    [SerializeField] private GameObject statRowPrefab;

    [Header("Navigation")]
    [SerializeField] private Button continueButton;

    private void OnEnable()
    {
        if (DataManager.Instance != null)
        {
            RefreshSummary();
        }
    }

    private void Start()
    {
        if (continueButton != null)
        {
            continueButton.onClick.AddListener(OnContinueClicked);
        }
    }

    public void RefreshSummary()
    {
        DataManager dm = DataManager.Instance;

        // Header
        dayTitleText.text = $"DAY {dm.dayNumber} — END OF DAY SUMMARY";
        balanceText.text = "$" + DataManager.Instance.GetLevelEndBalance();

        // Financial Overview (read straight from DataManager)
        revenueText.text = $"+${dm.revenue}";
        utilityCosts.text = $"-${dm.dailyOtherCost}";

        string profitSign = dm.profit >= 0 ? "+" : "-";
        totalProfitText.text = $"{profitSign}${Mathf.Abs(dm.profit)}";

        // Restaurant Performance
        int totalOrders = 0;
        foreach (var order in dm.quantityOrdered) totalOrders += order.Value;
        totalOrdersText.text = totalOrders.ToString();

        happinessText.text = $"{dm.customerHappiness}%";
        if (happinessSlider != null)
        {
            happinessSlider.value = dm.customerHappiness / 100f;
        }

        PopulateDictionaryList(soupListContainer, dm.quantitySold, " bowl(s)");

        // Ingredient Waste
        int totalWasted = 0;
        foreach (var wasted in dm.quantityWasted) totalWasted += wasted.Value;
        totalWastedText.text = $"{totalWasted} unit(s)";

        PopulateDictionaryList(wasteListContainer, dm.quantityWasted, " unit(s)");
    }

    private void PopulateDictionaryList<TKey>(Transform container, Dictionary<TKey, int> data, string suffix)
    {
        foreach (Transform child in container) Destroy(child.gameObject);

        foreach (var entry in data)
        {
            if (entry.Value <= 0) continue;

            GameObject row = Instantiate(statRowPrefab, container);
            TMP_Text[] texts = row.GetComponentsInChildren<TMP_Text>();

            if (texts.Length >= 2)
            {
                texts[0].text = FormatEnumName(entry.Key.ToString());
                texts[1].text = $"{entry.Value}{suffix}";
            }
        }
    }

    private string FormatEnumName(string rawName)
    {
        string withSpaces = rawName.Replace("_", " ").ToLower();
        return CultureInfo.CurrentCulture.TextInfo.ToTitleCase(withSpaces);
    }

    private void OnContinueClicked()
    {
        Loader.Load(Loader.Scene.DailyPrepScene);
    }
}


