using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class MainMenuUI : MonoBehaviour
{
    [SerializeField] private Button playButton;
    [SerializeField] private Button quitButton;
    [SerializeField] private TMP_InputField playerID;
    [SerializeField] private TMP_InputField groupID;

    private void Awake()
    {
        playButton.onClick.AddListener(() =>
        {
            // clean up any accidental leading/trailing spaces
            string player = playerID.text.Trim();
            string group = groupID.text.Trim();

            DataManager.Instance.UpdateIDNumbers(group, player);
            Loader.Load(Loader.Scene.CafeDemo_Design);
            
        });

        quitButton.onClick.AddListener(() =>
        {
            Application.Quit();
        });
    }
}