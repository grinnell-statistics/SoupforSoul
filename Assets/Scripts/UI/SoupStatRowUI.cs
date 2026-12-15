using TMPro;
using UnityEngine;

public class SoupStatRowUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI soupNameText;
    [SerializeField] private TextMeshProUGUI ingredientsCountText;
    [SerializeField] private TextMeshProUGUI costPerBowlText;
    [SerializeField] private TextMeshProUGUI yourPriceText;
    [SerializeField] private TextMeshProUGUI soldCountText;
    [SerializeField] private TextMeshProUGUI netProfitText;

    public void SetRowData(string soupName, int ingredientCount, int costPerBowl, int playerPrice, int soldCount)
    {
        soupNameText.text = soupName;
        ingredientsCountText.text = ingredientCount.ToString();
        costPerBowlText.text = "$" + costPerBowl;
        yourPriceText.text = "$" + playerPrice;
        soldCountText.text = soldCount.ToString();

        int netProfit = (playerPrice - costPerBowl) * soldCount;

        if (netProfit > 0)
        {
            netProfitText.text = "+$" + netProfit;
            netProfitText.color = new Color32(34, 139, 34, 255); // Green
        }
        else if (netProfit < 0)
        {
            netProfitText.text = "-$" + Mathf.Abs(netProfit);
            netProfitText.color = new Color32(200, 40, 40, 255); // Red
        }
        else
        {
            netProfitText.text = "$0";
            netProfitText.color = Color.gray;
        }
    }
}
