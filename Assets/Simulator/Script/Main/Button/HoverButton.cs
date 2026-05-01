using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class HoverButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public Texture2D customeCursor;
    // void Awake()
    // {
    //     Cursor.SetCursor(customeCursor, Vector2.zero, CursorMode.ForceSoftware);
    // }

    void IPointerEnterHandler.OnPointerEnter(PointerEventData eventData)
    {
        Vector2 vectorOffset = new Vector2(customeCursor.width / 2, customeCursor.height / 2);
        Cursor.SetCursor(customeCursor, vectorOffset, CursorMode.ForceSoftware);
    }

    void IPointerExitHandler.OnPointerExit(PointerEventData eventData)
    {
        Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
    }
}
