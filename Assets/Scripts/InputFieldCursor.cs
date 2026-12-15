using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;


public class InputFieldCursor : MonoBehaviour
{
    [SerializeField] private Texture2D textCursorTexture;
    [SerializeField] private Vector2 hotSpot = new Vector2(16f, 16f);

    public void OnPointerEnter(PointerEventData eventData)
    {
        Cursor.SetCursor(textCursorTexture, hotSpot, CursorMode.Auto);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        // Only reset if the pointer actually left the InputField AND all of its children
        if (eventData.pointerCurrentRaycast.gameObject == null ||
            !eventData.pointerCurrentRaycast.gameObject.transform.IsChildOf(transform))
        {
            Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
        }
    }

    private void OnDisable()
    {
        // Prevents the I-beam from getting stuck if the panel closes while hovering
        Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
    }
}
