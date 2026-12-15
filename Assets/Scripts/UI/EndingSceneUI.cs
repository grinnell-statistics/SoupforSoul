using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EndingSceneUI : MonoBehaviour
{
    [SerializeField] private TMP_Text finalRevenueText;
    [SerializeField] private TMP_Text totalSoupsSoldText;
    [SerializeField] private Button quitButton;

    private void Start()
    {
        DataManager dm = DataManager.Instance;

        finalRevenueText.text = $"${dm.totalRevenue}";
        totalSoupsSoldText.text = $"{dm.totalQuantitySold}";

        quitButton.onClick.AddListener(() =>
        {
            Application.Quit();
        });
    }
}
