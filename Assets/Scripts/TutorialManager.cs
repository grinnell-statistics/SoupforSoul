using TMPro;
using UnityEngine;

public class TutorialManager : MonoBehaviour
{
    public static TutorialManager Instance;

    [SerializeField] private GameObject tutorialArrow;
    [SerializeField] private TextMeshProUGUI tutorialText;

    [Header("Targets")]
    [SerializeField] private Transform tomatoCounter;
    [SerializeField] private Transform cuttingCounter;
    [SerializeField] private Transform potCounter;
    [SerializeField] private Transform bowlCounter;
    [SerializeField] private Transform deliveryCounter;

    [Header("Arrow Settings")]
    [SerializeField] private float arrowHeight = 2.5f;
    [SerializeField] private float bounceSpeed = 3f;
    [SerializeField] private float bounceAmount = 0.15f;

    private Transform currentTarget;
    private int currentStep;
    private bool tutorialActive;

    private void Awake()
    {
        Instance = this;

        tutorialArrow.SetActive(false);
        tutorialText.gameObject.SetActive(false);
    }

    public void StartTutorial()
    {
        currentStep = 0;
        tutorialActive = true;

        tutorialArrow.SetActive(true);
        tutorialText.gameObject.SetActive(true);

        ShowStep();
    }

    private void LateUpdate()
    {
        if (!tutorialActive || currentTarget == null)
            return;

        // Make the arrow bounce
        float bounce =
            Mathf.Sin(Time.time * bounceSpeed) * bounceAmount;

        // Position the arrow above the current counter
        tutorialArrow.transform.position =
            currentTarget.position +
            Vector3.up * (arrowHeight + bounce);

        // Always face the camera
        if (Camera.main != null)
        {
            tutorialArrow.transform.rotation =
                Camera.main.transform.rotation;
        }
    }

    public void CompleteStep(int step)
    {
        if (!tutorialActive || currentStep != step)
            return;

        currentStep++;
        ShowStep();
    }

    private void ShowStep()
    {
        switch (currentStep)
        {
            case 0:
                ShowTarget(
                    tomatoCounter,
                    "Press E to pick up a tomato"
                );
                break;

            case 1:
                ShowTarget(
                    cuttingCounter,
                    "Press F to slice, then E to collect"
                );
                break;

            case 2:
                ShowTarget(
                    potCounter,
                    "Press E to add tomato slices to the pot"
                );
                break;

            case 3:
                ShowTarget(
                    bowlCounter,
                    "Press E to pick up a bowl"
                );
                break;

            case 4:
                ShowTarget(
                    potCounter,
                    "When the soup is ready, press E to collect it"
                );
                break;

            case 5:
                ShowTarget(
                    deliveryCounter,
                    "Press E to deliver the tomato soup"
                );
                break;

            default:
                EndTutorial();
                break;
        }
    }

    private void ShowTarget(Transform target, string message)
    {
        currentTarget = target;
        tutorialText.text = message;
    }

    private void EndTutorial()
    {
        tutorialActive = false;
        currentTarget = null;

        tutorialArrow.SetActive(false);
        tutorialText.gameObject.SetActive(false);

        TimerManager.Instance.StartTimer(
            LevelManager.Instance.getCurrentLevel().timeLimit
        );
    }

    public void CompletePotStep(Transform usedPot)
    {
        if (!tutorialActive || currentStep != 2)
            return;

        potCounter = usedPot;

        CompleteStep(2);
    }

    public void FinishTutorial()
    {
        if (!tutorialActive) return;

        EndTutorial();
    }
}