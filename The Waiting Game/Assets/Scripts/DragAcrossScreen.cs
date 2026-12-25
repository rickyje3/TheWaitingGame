using UnityEngine;
using UnityEngine.EventSystems;

public class DragAcrossScreen :
    MonoBehaviour,
    IDragHandler,
    IEndDragHandler
{
    public Transform cameraRig;

    public float dragSpeed = 0.01f;

    public bool isMoveDragging { get; private set; } = false;

    public void OnDrag(PointerEventData eventData)
    {
        isMoveDragging = true;

        // Calculate the movement based on drag delta and speed
        Vector3 move = new Vector3(
            -eventData.delta.x * dragSpeed,
            -eventData.delta.y * dragSpeed,
            0f
        );

        //Move the parent camera rig based on drag amount
        cameraRig.position += move;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        isMoveDragging = false;
    }
}