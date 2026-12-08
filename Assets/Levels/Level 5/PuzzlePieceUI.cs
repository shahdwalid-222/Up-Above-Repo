using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using UnityEngine.EventSystems;
[RequireComponent(typeof(RectTransform))]
public class PuzzlePieceUI : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{

    public float snapDistance = 60f;   

    [HideInInspector] public Vector2 targetPos;   
    [HideInInspector] public bool locked = false; 

    private RectTransform rt;
    private Canvas canvas;
    private PuzzleBoard board;
    private bool initialized = false;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Init(PuzzleBoard b)
    {
        if (initialized) return;
        initialized = true;
        board = b;
        rt = GetComponent<RectTransform>();
        targetPos = rt.anchoredPosition;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (locked) return;
        if (canvas == null) canvas = GetComponentInParent<Canvas>();
        transform.SetAsLastSibling();   // draw the dragged piece on top
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (locked) return;
        rt.anchoredPosition += eventData.delta / transform.parent.lossyScale.x;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (locked) return;

        
        if (Vector2.Distance(rt.anchoredPosition, targetPos) <= snapDistance)
        {
            rt.anchoredPosition = targetPos;
            locked = true;
            board.PieceLocked();
        }
    }
}
