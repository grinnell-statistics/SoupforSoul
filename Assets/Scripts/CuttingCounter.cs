using System;
using UnityEngine;

public class CuttingCounter : BaseCounter, IHasProgress
{
    public event EventHandler<IHasProgress.OnProgressChangedEventArgs> OnProgressChanged;
    public event EventHandler OnCut;

    [SerializeField] private CuttingRecipeSO[] cuttingRecipeSOArray;
    [SerializeField] private float cuttingTime = 3f;

    // Tutorial
    [SerializeField] private KitchenObjectSO tutorialTomatoSlicesSO;

    private float cuttingTimer;
    private bool isCutting;

    private void Update()
    {
        if (!isCutting) return;

        cuttingTimer += Time.deltaTime;

        float progress = Mathf.Clamp01(cuttingTimer / cuttingTime);

        OnProgressChanged?.Invoke(
            this,
            new IHasProgress.OnProgressChangedEventArgs
            {
                progressNormalized = progress
            });

        if (cuttingTimer >= cuttingTime)
        {
            FinishCutting();
        }
    }

    public override void Interact(PlayerController player)
    {
        if (!HasKitchenObject())
        {
            if (player.HasKitchenObject())
            {
                if (HasRecipeWithInput(
                    player.GetKitchenObject().GetKitchenObjectSO()))
                {
                    player.GetKitchenObject().SetKitchenObjectParent(this);

                    cuttingTimer = 0f;
                    isCutting = false;

                    OnProgressChanged?.Invoke(
                        this,
                        new IHasProgress.OnProgressChangedEventArgs
                        {
                            progressNormalized = 0f
                        });
                }
            }
        }
        else
        {
            if (!player.HasKitchenObject())
            {
                // Don't allow pickup while cutting
                if (isCutting) return;

                // Save ingredient type before transferring
                KitchenObjectSO pickedIngredient =
                    GetKitchenObject().GetKitchenObjectSO();

                GetKitchenObject().SetKitchenObjectParent(player);

                cuttingTimer = 0f;

                OnProgressChanged?.Invoke(
                    this,
                    new IHasProgress.OnProgressChangedEventArgs
                    {
                        progressNormalized = 0f
                    });

                // Tutorial: player collected sliced tomato
                if (tutorialTomatoSlicesSO != null &&
                    pickedIngredient == tutorialTomatoSlicesSO)
                {
                    TutorialManager.Instance?.CompleteStep(1);
                }
            }
        }
    }

    public override void InteractAlternate(PlayerController player)
    {
        if (isCutting) return;

        if (HasKitchenObject() &&
            HasRecipeWithInput(GetKitchenObject().GetKitchenObjectSO()))
        {
            cuttingTimer = 0f;
            isCutting = true;

            OnCut?.Invoke(this, EventArgs.Empty);

            SoundManager.Instance.PlayChopSound(transform.position);
        }
    }

    private void FinishCutting()
    {
        isCutting = false;
        cuttingTimer = 0f;

        if (!HasKitchenObject()) return;

        KitchenObjectSO outputKitchenObjectSO =
            GetOutputForInput(
                GetKitchenObject().GetKitchenObjectSO());

        if (outputKitchenObjectSO == null) return;

        GetKitchenObject().DestroySelf();

        KitchenObject.SpawnKitchenObject(
            outputKitchenObjectSO, this);

        OnProgressChanged?.Invoke(
            this,
            new IHasProgress.OnProgressChangedEventArgs
            {
                progressNormalized = 1f
            });
    }

    private bool HasRecipeWithInput(KitchenObjectSO inputKitchenObjectSO)
    {
        CuttingRecipeSO cuttingRecipeSO =
            GetCuttingRecipeSOWithInput(inputKitchenObjectSO);

        return cuttingRecipeSO != null;
    }

    private KitchenObjectSO GetOutputForInput(
        KitchenObjectSO inputKitchenObjectSO)
    {
        CuttingRecipeSO cuttingRecipeSO =
            GetCuttingRecipeSOWithInput(inputKitchenObjectSO);

        if (cuttingRecipeSO != null)
        {
            return cuttingRecipeSO.output;
        }

        return null;
    }

    private CuttingRecipeSO GetCuttingRecipeSOWithInput(
        KitchenObjectSO inputKitchenObjectSO)
    {
        foreach (CuttingRecipeSO cuttingRecipeSO in cuttingRecipeSOArray)
        {
            if (cuttingRecipeSO.input == inputKitchenObjectSO)
            {
                return cuttingRecipeSO;
            }
        }

        return null;
    }
}