using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class IDValidator : MonoBehaviour
{
    public TMP_InputField playerIDInput;
    public TMP_InputField groupIDInput;
    public Button playButton;

    void Start()
    {
        // Check both fields when the menu opens
        ValidateInputs();

        // Check again whenever the player types
        playerIDInput.onValueChanged.AddListener(delegate { ValidateInputs(); });
        groupIDInput.onValueChanged.AddListener(delegate { ValidateInputs(); });
    }

    void ValidateInputs()
    {
        bool hasPlayerID = !string.IsNullOrWhiteSpace(playerIDInput.text);
        bool hasGroupID = !string.IsNullOrWhiteSpace(groupIDInput.text);

        // Enable PLAY only when both IDs are entered
        playButton.interactable = hasPlayerID && hasGroupID;
    }
}