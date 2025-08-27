using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DraggableItem : MonoBehaviour, IDragHandler, IBeginDragHandler, IEndDragHandler
{
    [SerializeField] Image _image;
    [SerializeField] Transform _parentAfterDrag;

    public Transform ParentAfterDrag { get => _parentAfterDrag; set => _parentAfterDrag = value; }

    public void OnBeginDrag(PointerEventData eventData)
    {
        Debug.Log("드래그 시작");
        _parentAfterDrag = transform.parent; // 드래그 시작 시 부모 저장
        transform.SetParent(transform.root);
        transform.SetAsLastSibling(); // 최상위로 이동
        _image.raycastTarget = false; // 드래그 중에는 Raycast 무시
    }

    public void OnDrag(PointerEventData eventData)
    {
        Debug.Log("드래그 중");
        transform.position = Input.mousePosition;

    }

    public void OnEndDrag(PointerEventData eventData)
    {
        Debug.Log("드래그 종료");
        _image.raycastTarget = true; // 드래그 종료 후 Raycast 다시 활성화
        transform.SetParent(_parentAfterDrag);
        _image.rectTransform.anchoredPosition = Vector2.zero; // 부모의 중심으로 이동
    }
}
