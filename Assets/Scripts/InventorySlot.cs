using UnityEngine;
using UnityEngine.EventSystems;

public class InventorySlot : MonoBehaviour, IDropHandler
{
    public void OnDrop(PointerEventData eventData)
    {
        GameObject dropptedItem = eventData.pointerDrag;
        DraggableItem draggableItem = dropptedItem.GetComponent<DraggableItem>();

        if (draggableItem != null)
        {
            draggableItem.ParentAfterDrag = transform;
        }
    }
}
