using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ProgressBarUI : MonoBehaviour {


    [SerializeField] private MonoBehaviour hasProgressGameObject;
    [SerializeField] private Image barImage;
    [SerializeField] private Image backgroundImage;
    private IHasProgress hasProgress;
    [SerializeField] private Color cookingColor = Color.yellow;
    [SerializeField] private Color burningColor = Color.red;

    private PotKitchenObject pot;

    private void Start() {
        hasProgress = hasProgressGameObject as IHasProgress;
        pot = hasProgressGameObject as PotKitchenObject;

        if (hasProgress == null) {
            Debug.LogError("Assigned object does not implement IHasProgress!");
            return;
        }

        if (barImage == null) {
            Debug.LogError("Bar Image is not assigned!");
            return;
        }

        // Subscribe to progress changes
        hasProgress.OnProgressChanged += HasProgress_OnProgressChanged;

        barImage.fillAmount = 0f;

        Hide();
    }


    private void HasProgress_OnProgressChanged(object sender, IHasProgress.OnProgressChangedEventArgs e) {
        barImage.fillAmount = Mathf.Clamp01(e.progressNormalized);

        // Progress bar for the soup pot
        if (pot != null) {
            if (pot.IsSoupReady()) {
                // Soup is ready, show red countdown
                barImage.color = burningColor;
                Show();
            }
            else if (e.progressNormalized > 0f && e.progressNormalized < 1f) {
                // Soup is cooking, show yellow progress
                barImage.color = cookingColor;
                Show();
            }
            else {
                // Empty pot or burnt soup
                Hide();
            }

            return;
        }

        // Original behavior for CuttingCounter
        if (e.progressNormalized <= 0f || e.progressNormalized >= 1f) {
            Hide();
        }
        else {
            Show();
        }
    }


    // enable the visual
    private void Show() {
        barImage.gameObject.SetActive(true);
        backgroundImage.gameObject.SetActive(true);
    }

    // disable JUST the visual (so the ProgressBarUI component keeps its subscription to the event)
    private void Hide() {
        barImage.gameObject.SetActive(false);
        backgroundImage.gameObject.SetActive(false);
    }

        private void OnDestroy() {
        if (hasProgress != null) {
            hasProgress.OnProgressChanged -= HasProgress_OnProgressChanged;
        }
    }

}