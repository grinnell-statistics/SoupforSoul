using TMPro;
using UnityEngine;

public class DeliveryCounter : BaseCounter
{

    [SerializeField] private TextMeshProUGUI infoText;
    public override void Interact(PlayerController player)
    {
        if (!player.HasKitchenObject())
        {
            return;
        }

        KitchenObject heldObject = player.GetKitchenObject();

        if (!heldObject.TryGetPlate(out PlateKitchenObject plate))
        {
            return;
        }

        if (!plate.HasSoup())
        {
            Debug.Log("This bowl is empty.");
            return;
        }

        if (plate.IsBurnt)
        {
            DisplayMessage.Instance.DisplayInfo("This soup is burnt. Take it to the trash.", infoText);
            return;
        }

        DeliveryManager.Instance.DeliverRecipe(plate);
        heldObject.DestroySelf();
    }
}