using UnityEngine;
using UnityEngine.EventSystems;

public class UIPopupCloseControl : MonoBehaviour, IPointerClickHandler
{
    public void OnPointerClick(PointerEventData eventData)
    {   
        // 팝업창 내부 Panel을 클릭했을 경우 return
        if (eventData.pointerPressRaycast.gameObject != gameObject)
        {
            return;
        }

        gameObject.SetActive(false);
    }
}
