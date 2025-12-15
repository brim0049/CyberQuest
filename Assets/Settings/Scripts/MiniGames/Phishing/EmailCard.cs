using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

public class EmailCard : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [Header("Refs")]
    public TMP_Text fromText;
    public TMP_Text subjectText;
    public TMP_Text linkText;

    [HideInInspector] public EmailData data;

    RectTransform rt;
    Canvas rootCanvas;
    CanvasGroup cg;
    Transform originalParent;
    int originalIndex;
    Vector2 startAnchoredPos;

    void Awake(){
        rt = GetComponent<RectTransform>();
        cg = GetComponent<CanvasGroup>();
        if (!cg) cg = gameObject.AddComponent<CanvasGroup>();
        rootCanvas = GetComponentInParent<Canvas>();
    }

    public void OnBeginDrag(PointerEventData eventData){
        originalParent = transform.parent;
        originalIndex  = transform.GetSiblingIndex();
        startAnchoredPos = rt.anchoredPosition;

        // met la carte tout en haut pour ne rien masquer
        transform.SetParent(rootCanvas.transform, true);
        transform.SetAsLastSibling();

        // coupe les raycasts de la carte pendant le drag (sinon la zone ne reçoit pas OnDrop)
        cg.blocksRaycasts = false;
    }

    public void OnDrag(PointerEventData eventData){
        rt.position = eventData.position; // suit le doigt/souris
    }

    public void OnEndDrag(PointerEventData eventData){
        // réactive les raycasts
        cg.blocksRaycasts = true;

        // si aucune zone n’a pris la carte, on la remet à sa place
        transform.SetParent(originalParent, true);
        transform.SetSiblingIndex(originalIndex);
        rt.anchoredPosition = startAnchoredPos;
    }

    // utilitaire pour remplir les textes
    public void Bind(EmailData d){
        data = d;
        if (fromText)    fromText.text    = d.from;
        if (subjectText) subjectText.text = d.subject;
        if (linkText)    linkText.text    = d.link;
    }
}
