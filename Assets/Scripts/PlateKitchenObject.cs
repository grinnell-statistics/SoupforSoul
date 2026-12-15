using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class PlateKitchenObject : KitchenObject
{
    public EventHandler<OnSoupPickedUpEventArgs> OnSoupPickedUp;

    [FormerlySerializedAs("beef")]
    [SerializeField] private GameObject soupVisual;
    [SerializeField] private GameObject burntSoupVisual;

    private List<KitchenObjectSO> kitchenObjectSOList = new List<KitchenObjectSO>();

    public bool IsBurnt { get; private set; }

    public class OnSoupPickedUpEventArgs : EventArgs
    {
        public KitchenObjectSO soupType;
    }

    public bool HasSoup()
    {
        return IsBurnt || kitchenObjectSOList.Count > 0;
    }

    public void GetIngredientsFromPot(PotKitchenObject pot)
    {
        if (pot == null || HasSoup())
        {
            return;
        }
        Debug.Log($"Soup burnt = {pot.IsSoupBurnt()}", pot);
        if (pot.IsSoupBurnt())
        {
            IsBurnt = true;

            if (burntSoupVisual != null)
            {
                burntSoupVisual.SetActive(true);
            }
            else
            {
                Debug.LogWarning("Assign Burnt Soup Visual on the plate prefab.", this);
            }

            pot.ClearKitchenObjectSOList();
            return;
        }

        if (!pot.IsSoupReady())
        {
            return;
        }

        KitchenObjectSO soupType = pot.GetSoupType();
        kitchenObjectSOList = pot.GetKitchenObjectSOList();
        pot.ClearKitchenObjectSOList();

        if (soupVisual != null)
        {
            soupVisual.SetActive(true);
        }

        OnSoupPickedUp?.Invoke(this, new OnSoupPickedUpEventArgs
        {
            soupType = soupType
        });
    }

    public List<KitchenObjectSO> GetKitchenObjectSOList()
    {
        return kitchenObjectSOList;
    }
}