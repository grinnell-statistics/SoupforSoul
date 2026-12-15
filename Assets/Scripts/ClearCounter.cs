using UnityEngine;

public class ClearCounter : BaseCounter
{
     
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public override void Interact(PlayerController player)
    {
        // There is no KitchenObject here
        if(!HasKitchenObject())
        {
            if(player.HasKitchenObject())
            {
                player.GetKitchenObject().SetKitchenObjectParent(this);
            } else
            {
                // player not carrying anything
            }
        } else
        {
            // There is a KitchenObject here that the player can pick up
            if(player.HasKitchenObject())
            {
                // Player is carrying something
                
            } else
            {
                // Player is not carrying anything
                GetKitchenObject().SetKitchenObjectParent(player);
            }
        }
    }
}