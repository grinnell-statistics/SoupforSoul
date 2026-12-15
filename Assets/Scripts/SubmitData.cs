using System;
using System.Collections;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SocialPlatforms;

public class SubmitData : MonoBehaviour
{
    public void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }
    public bool IsUploading { get; private set; }

    public void SubmitUpload()
    {
        // testing
        SaveIngredientsToCSV();

        //StartCoroutine(Upload());
    }

    private IEnumerator Upload()
    {
        IsUploading = true;
        // INGREDIENTS DATABASE FORM
        string timestamp = DateTime.UtcNow.ToString("o");
        DataManager dataManager = DataManager.Instance;

        foreach (var ingredient in dataManager.begIngredients)
        {
            IngredientType type = ingredient.Key;
            WWWForm ingredientsForm = new WWWForm();

            ingredientsForm.AddField("GroupID", dataManager.groupID);
            ingredientsForm.AddField("PlayerID", dataManager.playerID);
            ingredientsForm.AddField("Time", timestamp);
            ingredientsForm.AddField("Day", dataManager.dayNumber);
            ingredientsForm.AddField("Ingredient", type.ToString());
            ingredientsForm.AddField("Start", ingredient.Value);
            ingredientsForm.AddField("Purchased", dataManager.quantityPurchased[type]);
            ingredientsForm.AddField("Used", dataManager.quantityUsed[type]);
            ingredientsForm.AddField("Waste", dataManager.quantityWasted[type]);
            ingredientsForm.AddField("End", dataManager.remainingIngredients[type]);
            ingredientsForm.AddField("Cost", dataManager.ingredientPrices[type]);
            ingredientsForm.AddField("TotalCost", dataManager.totalIngredientCosts[type]);

            // TO BE FILLED IN WITH THE PHP LINK
            yield return PostFormWithRetry(
            "https://stat2games.sites.grinnell.edu/php/Ingredients.php",
            ingredientsForm
            );
        }

        foreach (SoupType soupType in Enum.GetValues(typeof(SoupType)))
        {
            WWWForm soupSaleForm = new WWWForm();

            soupSaleForm.AddField("GroupID", dataManager.groupID);
            soupSaleForm.AddField("PlayerID", dataManager.playerID);
            soupSaleForm.AddField("TimeStamp", timestamp);
            soupSaleForm.AddField("Day", dataManager.dayNumber);
            soupSaleForm.AddField("SoupType", soupType.ToString());
            soupSaleForm.AddField("PricePerBowl", dataManager.soupPrices[soupType]);
            soupSaleForm.AddField("CostPerBowl", dataManager.soupCosts[soupType]);
            soupSaleForm.AddField("QuantityOrdered", dataManager.quantityOrdered[soupType]);
            soupSaleForm.AddField("QuantitySold", dataManager.quantitySold[soupType]);
            soupSaleForm.AddField("CustomIngredientAdded", "");
            soupSaleForm.AddField("TotalRevenue", dataManager.revenue);
            soupSaleForm.AddField("Profit", dataManager.profit);

            //TODO FROM HERE, FIX THIS.
            soupSaleForm.AddField("CustomerHappiness", dataManager.customerHappiness);
            soupSaleForm.AddField("DailyOtherCost", dataManager.dailyOtherCost);
            soupSaleForm.AddField("DailyStartingBalance", dataManager.dailyStartingBalance);
            soupSaleForm.AddField("DailyEndingBalance", dataManager.dailyEndingBalance);

            // TO BE FILLED IN WITH THE PHP LINK
            yield return PostFormWithRetry(
                "https://stat2games.sites.grinnell.edu/php/SoupSale.php",
                soupSaleForm
            );
        }

        IsUploading = false;

    }

    private const int MAX_RETRIES = 2;
    /* =============== helper networking wrappers ========================== */
    private IEnumerator PostFormWithRetry(string url, WWWForm form, Action<int> onSuccessInt = null)
    {
        int attempt = 0;
        while (attempt <= MAX_RETRIES)
        {
            using (var req = UnityWebRequest.Post(url, form))
            {
                yield return req.SendWebRequest();
                if (req.result == UnityWebRequest.Result.Success)
                {
                    if (onSuccessInt != null &&
                        TryParseLeadingInt(req.downloadHandler.text, out int n))
                        onSuccessInt(n);
                    yield break;
                }
                Debug.LogWarning($"[SubmitData] {url} failed (attempt {attempt + 1}): {req.error}");
                attempt++;
            }
        }
        Debug.LogError($"[SubmitData] giving up on {url} after {MAX_RETRIES + 1} attempts");
    }

    private IEnumerator PostJsonWithRetry(string url, string json, Action<int> onSuccessInt = null)
    {
        int attempt = 0;
        byte[] body = Encoding.UTF8.GetBytes(json);
        while (attempt <= MAX_RETRIES)
        {
            using (var req = new UnityWebRequest(url, "POST"))
            {
                req.uploadHandler = new UploadHandlerRaw(body);
                req.downloadHandler = new DownloadHandlerBuffer();
                req.SetRequestHeader("Content-Type", "application/json");
                yield return req.SendWebRequest();
                if (req.result == UnityWebRequest.Result.Success)
                {
                    if (onSuccessInt != null &&
                        TryParseLeadingInt(req.downloadHandler.text, out int n))
                        onSuccessInt(n);
                    yield break;
                }
                Debug.LogWarning($"[SubmitData] {url} failed (attempt {attempt + 1}): {req.error}");
                attempt++;
            }
        }
        Debug.LogError($"[SubmitData] giving up on {url} after {MAX_RETRIES + 1} attempts");
    }

    /* =============== helper builders ===================================== */
    private bool TryParseLeadingInt(string text, out int value)
    {
        value = 0;

        if (string.IsNullOrEmpty(text)) return false;
        if (int.TryParse(text.Trim(), out value)) return true;

        // If display_errors is on server-side the body is prefixed with HTML warning lines, so the
        // real payload is the last non-empty line. (The previous pattern was @"^\\d+", which in a
        // verbatim string is a literal backslash followed by 'd' - it could never match a number,
        // so GameNum silently stayed at its default and rows were submitted under a bogus key.)
        string[] lines = text.Split('\n');

        for (int i = lines.Length - 1; i >= 0; i--)
        {
            string line = lines[i].Trim();
            if (line.Length == 0) continue;

            if (int.TryParse(line, out value)) return true;

            Match m = Regex.Match(line, @"^\d+");
            if (m.Success && int.TryParse(m.Value, out value)) return true;

            break;
        }

        value = 0;
        return false;
    }

    //TESTING
    public void SaveIngredientsToCSV()
    {
        Debug.Log("CSV location: " + Application.persistentDataPath);
        DataManager dataManager = DataManager.Instance;

        string timestamp = DateTime.UtcNow.ToString("o");

        // ================= INGREDIENTS CSV =================

        string ingredientsPath = Path.Combine(
            Application.persistentDataPath,
            "Ingredients.csv"
        );

        StringBuilder ingredientsCSV = new StringBuilder();

        if (!File.Exists(ingredientsPath))
        {
            ingredientsCSV.AppendLine(
                "GroupID,PlayerID,Time,Day,Ingredient,Start,Purchased,Used,Waste,End,Cost,TotalCost"
            );
        }

        foreach (var ingredient in dataManager.begIngredients)
        {
            IngredientType type = ingredient.Key;

            ingredientsCSV.AppendLine(
                $"{dataManager.groupID}," +
                $"{dataManager.playerID}," +
                $"{timestamp}," +
                $"{dataManager.dayNumber}," +
                $"{type}," +
                $"{ingredient.Value}," +
                $"{dataManager.quantityPurchased[type]}," +
                $"{dataManager.quantityUsed[type]}," +
                $"{dataManager.quantityWasted[type]}," +
                $"{dataManager.remainingIngredients[type]}," +
                $"{dataManager.ingredientPrices[type]}," +
                $"{dataManager.totalIngredientCosts[type]}"
            );
        }

        File.AppendAllText(ingredientsPath, ingredientsCSV.ToString());


        // ================= SOUP SALE CSV =================

        string soupSalePath = Path.Combine(
            Application.persistentDataPath,
            "SoupSale.csv"
        );

        StringBuilder soupSaleCSV = new StringBuilder();

        if (!File.Exists(soupSalePath))
        {
            soupSaleCSV.AppendLine(
                "GroupID,PlayerID,TimeStamp,Day,SoupType,PricePerBowl,CostPerBowl,QuantityOrdered,QuantitySold,CustomIngredientAdded,TotalRevenue,Profit,CustomerHappiness,DailyOtherCost,DailyStartingBalance,DailyEndingBalance"
            );
        }

        foreach (SoupType soupType in Enum.GetValues(typeof(SoupType)))
        {
            soupSaleCSV.AppendLine(
                $"{dataManager.groupID}," +
                $"{dataManager.playerID}," +
                $"{timestamp}," +
                $"{dataManager.dayNumber}," +
                $"{soupType}," +
                $"{dataManager.soupPrices[soupType]}," +
                $"{dataManager.soupCosts[soupType]}," +
                $"{dataManager.quantityOrdered[soupType]}," +
                $"{dataManager.quantitySold[soupType]}," +
                $"" + "," +
                $"{dataManager.revenue}," +
                $"{dataManager.profit}," +
                $"{dataManager.customerHappiness}," +
                $"{dataManager.dailyOtherCost}," +
                $"{dataManager.dailyStartingBalance}," +
                $"{dataManager.dailyEndingBalance}"
            );
        }

        File.AppendAllText(soupSalePath, soupSaleCSV.ToString());

        Debug.Log($"Ingredients CSV saved to: {ingredientsPath}");
        Debug.Log($"Soup Sale CSV saved to: {soupSalePath}");
    }
}
