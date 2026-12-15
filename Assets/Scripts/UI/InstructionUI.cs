using UnityEngine;

public class InstructionUI : MonoBehaviour
{
    [SerializeField] private GameObject instructionPanel;
    [SerializeField] private GameObject deliveryManagerUI;
    [SerializeField] private GameObject player;

    private bool gameStarted = false;

    private void Start()
    {
        LevelConfig currentLevel =
            LevelManager.Instance.getCurrentLevel();

        if (currentLevel.dayNumber == 1)
        {
            instructionPanel.SetActive(true);
            deliveryManagerUI.SetActive(false);
            player.SetActive(false);

            Time.timeScale = 0f;
        }
        else
        {
            StartGame();
        }
    }

    public void StartGame()
    {
        if (gameStarted) return;

        gameStarted = true;

        instructionPanel.SetActive(false);
        deliveryManagerUI.SetActive(true);
        player.SetActive(true);

        DeliveryManager.Instance.ResetDelivery();
        DeliveryManager.Instance.StartDelivery();

        Time.timeScale = 1f;

        // Start tutorial on Day 1
        if (LevelManager.Instance.getCurrentLevel().dayNumber == 1)
        {
            TutorialManager.Instance.StartTutorial();
        }
        else
        {
            // Start timer normally on other days
            TimerManager.Instance.StartTimer(
                LevelManager.Instance.getCurrentLevel().timeLimit
            );
        }
    }
}