using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class SoupCompleteVisual : MonoBehaviour
{
    [Serializable] // since we're making our own type (struct) and wanting to make it visible in the editor
    public struct KitchenObjectSO_GameObject
    {
        public KitchenObjectSO kitchenObjectSO;
        public GameObject gameObject; 
    }

    [SerializeField] private PlateKitchenObject plateKitchenObject;
    //[SerializeField] private List<KitchenObjectSO_GameObject> KitchenObjectSO_GameObjectList;

    private void Start()
    {
        plateKitchenObject.OnSoupPickedUp = PlateKitchenObject_OnSoupPickedUp;
    }

    private void PlateKitchenObject_OnSoupPickedUp(object sender, EventArgs e)
    {
        // the souptype is sent in the arguments, we just need to change the visual
    }
}