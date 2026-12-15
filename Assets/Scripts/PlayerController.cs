
using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour, IKitchenObjectParent
{
    public static PlayerController Instance { get; private set; }

    public event EventHandler<OnSelectedCounterChangedEventArgs>
        OnSelectedCounterChanged;

    [SerializeField] private LayerMask countersLayerMask;

    // Interaction settings
    [SerializeField] private float interactHeight = 0.4f;
    [SerializeField] private float interactDistance = 2f;

    public class OnSelectedCounterChangedEventArgs : EventArgs
    {
        public BaseCounter selectedCounter;
    }

    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float rotateSpeed = 10f;

    private float footstepTimer = 0f;
    [SerializeField] private float footstepTimerMax = 0.3f;

    [SerializeField] private GameInput gameInput;
    [SerializeField] private LayerMask collisionLayer;
    [SerializeField] private Transform kitchenObjectHoldPoint;

    private Vector3 lastInteractDir;
    private KitchenObject kitchenObject;
    private BaseCounter selectedCounter;

    private void Awake()
    {
        if (Instance != null)
        {
            Debug.LogError("There is more than one Player instance");
        }

        Instance = this;

        // Initialize interaction direction
        lastInteractDir = transform.forward;
    }

    private void Start()
    {
        gameInput.OnInteractAction += GameInput_OnInteractAction;

        gameInput.OnInteractAlternateAction +=
            GameInput_OnInteractAlternateAction;
    }

    // Normal interaction (E)
    private void GameInput_OnInteractAction(
        object sender, System.EventArgs e)
    {
        Vector3 moveDir = GetCameraRelativeMoveDir();

        if (moveDir != Vector3.zero)
        {
            lastInteractDir = moveDir;
        }

        Vector3 rayOrigin =
            transform.position + Vector3.up * interactHeight;

        Debug.DrawRay(
            rayOrigin,
            lastInteractDir * interactDistance,
            Color.green,
            2f
        );

        if (Physics.Raycast(
            rayOrigin,
            lastInteractDir,
            out RaycastHit raycastHit,
            interactDistance,
            countersLayerMask))
        {
            if (raycastHit.transform.TryGetComponent(
                out BaseCounter baseCounter))
            {
                baseCounter.Interact(this);
            }
            else
            {
                Debug.Log(
                    $"Raycast hit '{raycastHit.transform.name}' " +
                    "(no BaseCounter attached directly).",
                    raycastHit.transform.gameObject
                );
            }
        }
        else
        {
            Debug.Log("Raycast hit nothing");
        }
    }

    // Alternate interaction (F)
    private void GameInput_OnInteractAlternateAction(
        object sender, System.EventArgs e)
    {
        Vector3 moveDir = GetCameraRelativeMoveDir();

        if (moveDir != Vector3.zero)
        {
            lastInteractDir = moveDir;
        }

        Vector3 rayOrigin =
            transform.position + Vector3.up * interactHeight;

        Debug.DrawRay(
            rayOrigin,
            lastInteractDir * interactDistance,
            Color.red,
            2f
        );

        if (Physics.Raycast(
            rayOrigin,
            lastInteractDir,
            out RaycastHit raycastHit,
            interactDistance,
            countersLayerMask))
        {
            if (raycastHit.transform.TryGetComponent(
                out BaseCounter baseCounter))
            {
                baseCounter.InteractAlternate(this);
            }
            else
            {
                Debug.Log(
                    $"Alternate Raycast hit '{raycastHit.transform.name}' " +
                    "(no BaseCounter attached directly).",
                    raycastHit.transform.gameObject
                );
            }
        }
        else
        {
            Debug.Log("Alternate Raycast hit nothing.");
        }
    }

    private void Update()
    {
        HandleMovement();
        HandleInteractions();
    }

    private void HandleInteractions()
    {
        Vector3 moveDir = GetCameraRelativeMoveDir();

        if (moveDir != Vector3.zero)
        {
            lastInteractDir = moveDir;
        }

        Vector3 rayOrigin =
            transform.position + Vector3.up * interactHeight;

        Debug.DrawRay(
            rayOrigin,
            lastInteractDir * interactDistance,
            Color.yellow
        );

        if (Physics.Raycast(
            rayOrigin,
            lastInteractDir,
            out RaycastHit raycastHit,
            interactDistance,
            countersLayerMask))
        {
            if (raycastHit.transform.TryGetComponent(
                out BaseCounter baseCounter))
            {
                if (baseCounter != selectedCounter)
                {
                    SetSelectedCounter(baseCounter);
                }
            }
            else
            {
                SetSelectedCounter(null);
            }
        }
        else
        {
            SetSelectedCounter(null);
        }
    }

    private void SetSelectedCounter(BaseCounter selectedCounter)
    {
        this.selectedCounter = selectedCounter;

        OnSelectedCounterChanged?.Invoke(
            this,
            new OnSelectedCounterChangedEventArgs
            {
                selectedCounter = selectedCounter
            }
        );
    }

    public BaseCounter GetSelectedCounter()
    {
        return selectedCounter;
    }

    private void HandleMovement()
    {
        Vector3 moveDir = GetCameraRelativeMoveDir();

        // Remember original direction for rotation
        Vector3 facingDir = moveDir;

        float playerRadius = 0.3f;
        float moveDistance = moveSpeed * Time.deltaTime;
        float playerHeight = 2f;

        // Detect obstacles
        bool canMove = !Physics.CapsuleCast(
            transform.position,
            transform.position + (Vector3.up * playerHeight),
            playerRadius,
            moveDir,
            moveDistance,
            collisionLayer
        );

        // Try sliding against obstacles
        if (!canMove)
        {
            Vector3 moveDirX =
                new Vector3(moveDir.x, 0, 0).normalized;

            canMove =
                moveDir.x != 0 &&
                !Physics.CapsuleCast(
                    transform.position,
                    transform.position + (Vector3.up * playerHeight),
                    playerRadius,
                    moveDirX,
                    moveDistance,
                    collisionLayer
                );

            if (canMove)
            {
                moveDir = moveDirX;
            }
            else
            {
                Vector3 moveDirZ =
                    new Vector3(0, 0, moveDir.z).normalized;

                canMove =
                    moveDir.z != 0 &&
                    !Physics.CapsuleCast(
                        transform.position,
                        transform.position + (Vector3.up * playerHeight),
                        playerRadius,
                        moveDirZ,
                        moveDistance,
                        collisionLayer
                    );

                if (canMove)
                {
                    moveDir = moveDirZ;
                }
            }
        }

        // Move player
        if (canMove && moveDir != Vector3.zero && moveDistance > 0f)
        {
            transform.position += moveDir * moveDistance;

            // Play footsteps
            footstepTimer -= Time.deltaTime;

            if (footstepTimer <= 0f)
            {
                SoundManager.Instance.PlayFootstepsSound(
                    transform.position
                );

                footstepTimer = footstepTimerMax;
            }
        }
        else
        {
            footstepTimer = 0f;
        }

        // Rotate player even when movement is blocked
        if (facingDir != Vector3.zero)
        {
            Quaternion targetRotation =
                Quaternion.LookRotation(facingDir);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                Time.deltaTime * rotateSpeed
            );
        }
    }

    public Transform GetKitchenObjectFollowTransform()
    {
        return kitchenObjectHoldPoint;
    }

    public void SetKitchenObject(KitchenObject kitchenObject)
    {
        this.kitchenObject = kitchenObject;

        // Play pickup sound
        if (kitchenObject != null)
        {
            SoundManager.Instance.PlayPickupSound(
                transform.position
            );
        }
    }

    public KitchenObject GetKitchenObject()
    {
        return kitchenObject;
    }

    public void ClearKitchenObject()
    {
        kitchenObject = null;
    }

    public bool HasKitchenObject()
    {
        return kitchenObject != null;
    }

    // Get movement direction relative to camera
    private Vector3 GetCameraRelativeMoveDir()
    {
        Vector2 inputVector =
            gameInput.GetMovementVectorNormalized();

        Vector3 cameraForward = Camera.main.transform.forward;
        Vector3 cameraRight = Camera.main.transform.right;

        // Ignore camera tilt
        cameraForward.y = 0f;
        cameraRight.y = 0f;

        cameraForward.Normalize();
        cameraRight.Normalize();

        return (
            cameraForward * inputVector.y +
            cameraRight * inputVector.x
        ).normalized;
    }

    private void OnDestroy()
    {
        if (gameInput != null)
        {
            gameInput.OnInteractAction -=
                GameInput_OnInteractAction;

            gameInput.OnInteractAlternateAction -=
                GameInput_OnInteractAlternateAction;
        }

        if (Instance == this)
        {
            Instance = null;
        }
    }
}
