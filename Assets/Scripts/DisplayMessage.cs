using System.Collections;
using TMPro;
using UnityEngine;

public class DisplayMessage : MonoBehaviour
{
    public static DisplayMessage Instance;

    private void Awake()
    {
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private IEnumerator DisplayErrorMessage(string message, TextMeshProUGUI infoText)
    {
        infoText.text = message;
        yield return new WaitForSeconds(2f);
        infoText.text = "";
    }

    public void DisplayInfo(string message, TextMeshProUGUI infoText)
    {
        StartCoroutine(DisplayErrorMessage(message, infoText));
    }
}
