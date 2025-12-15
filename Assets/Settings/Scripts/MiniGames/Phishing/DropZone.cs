using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DropZone : MonoBehaviour, IDropHandler, IPointerEnterHandler, IPointerExitHandler
{
    public enum ZoneType { Safe, Suspicious }
    [Header("Zone setup")]
    public ZoneType zoneType = ZoneType.Safe;

    [Tooltip("L'image de fond du panel (sera éclaircie au survol).")]
    public Image bg;

    Color _base;

    void Awake()
    {
        // Si aucun bg assigné, essaie de prendre l'Image sur le même objet
        if (!bg) bg = GetComponent<Image>();
        if (bg) _base = bg.color;

        // Important : la zone doit pouvoir recevoir les raycasts
        if (bg) bg.raycastTarget = true;
    }

    // Quand on lâche une carte sur la zone
    public void OnDrop(PointerEventData eventData)
    {
        var card = eventData.pointerDrag ? eventData.pointerDrag.GetComponent<EmailCard>() : null;
        if (!card) return;

        bool isCorrect =
            (zoneType == ZoneType.Suspicious && card.data.isPhishing) ||
            (zoneType == ZoneType.Safe       && !card.data.isPhishing);

        // V2
        if (PhishingGameManager.Instance != null)
        {
            PhishingGameManager.Instance.Resolve(card, isCorrect);
            return;
        }

        // Version simple (si tu utilises encore PhishingGameManager classique)
        var gm = FindObjectOfType<PhishingGameManager>();
        if (gm != null)
        {
            gm.Resolve(card, isCorrect);
        }
    }

    // Petit feedback visuel au survol
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (bg) bg.color = _base * 3.05f; // éclaircit légèrement
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (bg) bg.color = _base;
    }
}
