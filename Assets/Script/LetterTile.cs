using UnityEngine;
using UnityEngine.EventSystems;

public class LetterTile : MonoBehaviour,
    IPointerDownHandler,
    IPointerEnterHandler,
    IPointerUpHandler
{
    public int letterId; // 1=C, 2=U, 3=P
    public WordleLogic logic;

    public void OnPointerDown(PointerEventData eventData)
    {
        logic.StartWord();
        logic.AddLetter(letterId);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (logic.IsDragging)
        {
            logic.AddLetter(letterId);
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        logic.EndWord();
    }
}
