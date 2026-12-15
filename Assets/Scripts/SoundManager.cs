using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; private set; }

    [SerializeField] private AudioClipRefsSO audioClipRefsSO;
    [SerializeField] private DeliveryCounter deliveryCounter;

    private float volume = 1f;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        DeliveryManager.Instance.OnRecipeSuccess += DeliveryManager_OnRecipeSuccess;
        DeliveryManager.Instance.OnRecipeFailed += DeliveryManager_OnRecipeFailed;
    }

    // Delivery success
    private void DeliveryManager_OnRecipeSuccess(
        object sender, System.EventArgs e)
    {
        PlaySound(audioClipRefsSO.deliverySuccess,
            deliveryCounter.transform.position);
    }

    // Delivery failure
    private void DeliveryManager_OnRecipeFailed(
        object sender, System.EventArgs e)
    {
        PlaySound(audioClipRefsSO.deliveryFail,
            deliveryCounter.transform.position);
    }

    // Chopping
    public void PlayChopSound(Vector3 position)
    {
        PlaySound(audioClipRefsSO.chop, position);
    }

    // Picking up objects
    public void PlayPickupSound(Vector3 position)
    {
        PlaySound(audioClipRefsSO.objectPickup, position);
    }

    // Placing objects
    public void PlayDropSound(Vector3 position)
    {
        PlaySound(audioClipRefsSO.objectDrop, position);
    }

    // Throwing away objects
    public void PlayTrashSound(Vector3 position)
    {
        PlaySound(audioClipRefsSO.trash, position);
    }

    // Walking
    public void PlayFootstepsSound(Vector3 position)
    {
        PlaySound(audioClipRefsSO.footstep, position);
    }

    // Burning warning
    public void PlayWarningSound(Vector3 position)
    {
        PlaySound(audioClipRefsSO.warning, position);
    }

    // Countdown
    public void PlayCountdownSound()
    {
        PlaySound(audioClipRefsSO.warning, Vector3.zero);
    }

    // Get cooking sound for stove AudioSource
    public AudioClip GetStoveSizzleClip()
    {
        return audioClipRefsSO.stoveSizzle;
    }

    // Randomly select an audio clip
    private void PlaySound(AudioClip[] audioClipArray,
        Vector3 position, float volumeMultiplier = 1f)
    {
        if (audioClipArray == null || audioClipArray.Length == 0)
        {
            Debug.LogWarning("Audio clip array is empty!");
            return;
        }

        int randomIndex = Random.Range(0, audioClipArray.Length);

        PlaySound(audioClipArray[randomIndex],
            position, volumeMultiplier);
    }

    // Play the selected audio clip
    private void PlaySound(AudioClip audioClip,
        Vector3 position, float volumeMultiplier = 1f)
    {
        if (audioClip == null)
        {
            Debug.LogWarning("Audio clip is missing!");
            return;
        }

        AudioSource.PlayClipAtPoint(
            audioClip, position, volumeMultiplier * volume);
    }

    private void OnDestroy()
    {
        if (DeliveryManager.Instance != null)
        {
            DeliveryManager.Instance.OnRecipeSuccess -= DeliveryManager_OnRecipeSuccess;
            DeliveryManager.Instance.OnRecipeFailed -= DeliveryManager_OnRecipeFailed;
        }

        if (Instance == this)
        {
            Instance = null;
        }
    }
}