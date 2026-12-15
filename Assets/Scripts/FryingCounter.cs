using System;
using UnityEngine;

public class FryingCounter : BaseCounter, IHasProgress
{
    public event EventHandler<IHasProgress.OnProgressChangedEventArgs>
        OnProgressChanged;

    public enum State
    {
        Idle,
        Frying,
        Fried
    }

    [SerializeField] private FryingRecipeSO[] fryingRecipeSOArray;
    [SerializeField] private ParticleSystem fryingParticles;

    private State state;
    private float fryingTimer;
    private FryingRecipeSO fryingRecipeSO;
    private AudioSource fryingAudioSource;

    private void Start()
    {   
        fryingAudioSource = gameObject.AddComponent<AudioSource>();
        fryingAudioSource.clip = SoundManager.Instance.GetStoveSizzleClip();
        fryingAudioSource.loop = true;
        fryingAudioSource.playOnAwake = false;
        fryingAudioSource.volume = 0.3f;
        state = State.Idle;

        if (fryingParticles != null)
        {
            fryingParticles.Stop();
        }
    }

    private void Update()
    {
        if (HasKitchenObject())
        {
            switch (state)
            {
                case State.Idle:
                    break;

                case State.Frying:
                    fryingTimer += Time.deltaTime;

                    OnProgressChanged?.Invoke(this,
                        new IHasProgress.OnProgressChangedEventArgs
                        {
                            progressNormalized = Mathf.Clamp01(
                                fryingTimer / fryingRecipeSO.fryingTimerMax)
                        });

                    if (fryingTimer >= fryingRecipeSO.fryingTimerMax)
                    {
                        GetKitchenObject().DestroySelf();

                        Transform kitchenObjectTransform =
                            Instantiate(fryingRecipeSO.output.prefab);

                        kitchenObjectTransform
                            .GetComponent<KitchenObject>()
                            .SetKitchenObjectParent(this);

                        state = State.Fried;

                        fryingAudioSource.Stop();
                        // Stop frying particles
                        if (fryingParticles != null)
                        {
                            fryingParticles.Stop();
                        }

                        OnProgressChanged?.Invoke(this,
                            new IHasProgress.OnProgressChangedEventArgs
                            {
                                progressNormalized = 0f
                            });
                    }

                    break;

                case State.Fried:
                    break;
            }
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
                    player.GetKitchenObject()
                        .SetKitchenObjectParent(this);

                    fryingRecipeSO = GetFryingRecipeSOWithInput(
                        GetKitchenObject().GetKitchenObjectSO());

                    state = State.Frying;
                    fryingTimer = 0f;
                    fryingAudioSource.Play();

                    // Start frying particles
                    if (fryingParticles != null)
                    {
                        fryingParticles.Play();
                    }

                    OnProgressChanged?.Invoke(this,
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
                GetKitchenObject().SetKitchenObjectParent(player);

                state = State.Idle;
                fryingTimer = 0f;
                fryingAudioSource.Stop();

                // Stop particles when chicken is removed
                if (fryingParticles != null)
                {
                    fryingParticles.Stop();
                }

                OnProgressChanged?.Invoke(this,
                    new IHasProgress.OnProgressChangedEventArgs
                    {
                        progressNormalized = 0f
                    });
            }
        }
    }

    private bool HasRecipeWithInput(KitchenObjectSO input)
    {
        return GetFryingRecipeSOWithInput(input) != null;
    }

    private FryingRecipeSO GetFryingRecipeSOWithInput(
        KitchenObjectSO input)
    {
        foreach (FryingRecipeSO recipe in fryingRecipeSOArray)
        {
            if (recipe.input == input)
            {
                return recipe;
            }
        }

        return null;
    }

    public bool IsFried()
    {
        return state == State.Fried;
    }
}