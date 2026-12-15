using UnityEngine;

public class FaceGameCamera : MonoBehaviour
{
    [SerializeField] private Camera gameCamera;

    private void LateUpdate()
    {
        if (gameCamera != null)
        {
            transform.rotation = gameCamera.transform.rotation;
        }
    }
}