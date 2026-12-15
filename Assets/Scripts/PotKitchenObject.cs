using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PotKitchenObject : KitchenObject, IHasProgress
{
    public event EventHandler<IHasProgress.OnProgressChangedEventArgs> OnProgressChanged;

    private const int MaxIngredients = 4;

    [SerializeField] private List<KitchenObjectSO> validKitchenObjectSOList;
    [SerializeField] private List<KitchenObjectSO> kitchenObjectSOList;
    [SerializeField] private KitchenObjectSO soupType;

    [Header("Cooking Settings")]
    [SerializeField, Min(0.01f)] private float cookingTimerMax = 10f;
    [SerializeField, Min(0f)] private float cookingTimeRollback = 3f;

    [Header("Burning Settings")]
    [SerializeField, Min(0.01f)] private float burningTimerMax = 10f;

    [Header("Pot UI")]
    [SerializeField] private TMP_Text potStatusText;

    private float cookingTimer;
    private float burningTimer;
    private bool isCooking;
    private bool isCooked;
    private bool isBurnt;
    private AudioSource cookingAudioSource;
    private float warningSoundTimer = 0f;
    private float warningSoundTimerMax = 0.5f;

    private void Start()
    {
        cookingAudioSource = gameObject.AddComponent<AudioSource>();
        cookingAudioSource.clip = SoundManager.Instance.GetStoveSizzleClip();
        cookingAudioSource.loop = true;
        cookingAudioSource.playOnAwake = false;
        cookingAudioSource.volume = 0.3f;
    }

    private void Awake()
    {
        kitchenObjectSOList = new List<KitchenObjectSO>();
        soupType = null;
        UpdatePotStatus();
    }

    private void Update()
    {
        if (isCooking)
        {
            cookingTimer += Time.deltaTime;

            if (cookingTimer >= cookingTimerMax)
            {
                cookingTimer = cookingTimerMax;
                isCooking = false;
                isCooked = true;
                burningTimer = 0f;
                warningSoundTimer = 0f; // NEW
                UpdatePotStatus();
            }

            UpdateProgress();
        }
        else if (isCooked)
        {
            burningTimer += Time.deltaTime;

            if (burningTimer >= burningTimerMax)
            {
                burningTimer = burningTimerMax;
                isCooked = false;
                isBurnt = true;
                cookingAudioSource.Stop();
                UpdatePotStatus();
            }

            // NEW: Play warning sound before burning
            else if (burningTimer >= burningTimerMax * 0.5f)
            {
                warningSoundTimer -= Time.deltaTime;

                if (warningSoundTimer <= 0f)
                {
                    SoundManager.Instance.PlayWarningSound(transform.position);
                    warningSoundTimer = warningSoundTimerMax;
                }
            }

            UpdateProgress();
        }
    }

    public bool TryAddIngredient(KitchenObjectSO ingredient)
    {
        if (isBurnt || kitchenObjectSOList.Count >= MaxIngredients)
        {
            return false;
        }

        if (ingredient == null ||
            validKitchenObjectSOList == null ||
            !validKitchenObjectSOList.Contains(ingredient))
        {
            return false;
        }

        kitchenObjectSOList.Add(ingredient);

        if (ingredient.isProteinIngredient)
        {
            soupType = ingredient;
        }

        if (kitchenObjectSOList.Count == 1)
        {
            cookingTimer = 0f;
        }
        else
        {
            cookingTimer = Mathf.Max(0f, cookingTimer - cookingTimeRollback);
        }

        if (isCooked)
        {
            burningTimer = 0f;
        }

        isCooked = false;
        isCooking = true;
        if (!cookingAudioSource.isPlaying)
            {
                cookingAudioSource.Play();
            }

        UpdatePotStatus();
        UpdateProgress();
        return true;
    }

    public bool IsSoupReady()
    {
        return isCooked && !isBurnt && kitchenObjectSOList.Count > 0;
    }

    public bool IsSoupBurnt()
    {
        return isBurnt && kitchenObjectSOList.Count > 0;
    }

    public List<KitchenObjectSO> GetKitchenObjectSOList()
    {
        return new List<KitchenObjectSO>(kitchenObjectSOList);
    }

    public KitchenObjectSO GetSoupType()
    {
        return soupType;
    }

    public void ClearKitchenObjectSOList()
    {
        kitchenObjectSOList.Clear();
        soupType = null;
        cookingTimer = 0f;
        burningTimer = 0f;
        warningSoundTimer = 0f; // NEW
        isCooking = false;
        isCooked = false;
        cookingAudioSource.Stop();
        isBurnt = false;

        UpdatePotStatus();
        UpdateProgress();
    }

    public float GetCookingProgressNormalized()
    {
        if (isCooking)
        {
            return Mathf.Clamp01(cookingTimer / cookingTimerMax);
        }

        if (isCooked)
        {
            return Mathf.Clamp01(1f - burningTimer / burningTimerMax);
        }

        return 0f;
    }

    private void UpdateProgress()
    {
        OnProgressChanged?.Invoke(
            this,
            new IHasProgress.OnProgressChangedEventArgs
            {
                progressNormalized = GetCookingProgressNormalized()
            }
        );
    }

    private void UpdatePotStatus()
    {
        if (potStatusText == null)
        {
            return;
        }

        if (kitchenObjectSOList.Count == 0)
        {
            potStatusText.text = "Empty";
            return;
        }

        List<string> ingredientNames = new List<string>();

        foreach (KitchenObjectSO ingredient in kitchenObjectSOList)
        {
            ingredientNames.Add(ingredient.name);
        }

        string status = $"Cooking ({kitchenObjectSOList.Count}/{MaxIngredients})";

        if (isCooked)
        {
            status = "Ready";
        }
        else if (isBurnt)
        {
            status = "Burnt";
        }

        potStatusText.text = string.Join(" + ", ingredientNames) + "\n" + status;
    }
}