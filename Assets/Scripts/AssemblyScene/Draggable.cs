using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class Draggable : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{

    [Header("Configurable Parameters")]
    [SerializeField] private bool returnOnRelease;
    [Tooltip("How fast does the fragment follow the cursor once it's being dragged.")]
    [SerializeField] private float followSmoothness = 5.0f;
    [Tooltip("How fast the fragment goes back to the side table.")]
    [SerializeField] private float returnSpeed = 0.2f;
    [Tooltip("Size multiplier for fragment growth when being grabbed.")]
    [SerializeField] private float sizeMult = 1.2f;
    [Tooltip("Time in seconds it takes the fragment to grow or shrink.")]
    [SerializeField] private float sizeSpeed = 0.2f;
    [Tooltip("Radius for the fragment to detect the slot when dragging")]
    [SerializeField] private float dropRadius = 0.0f;
    
    private bool isDragging;
    private Vector3 grabOffset;
    private Vector3 originalPosition;
    private SpriteRenderer spriteRenderer;
    private int originalSortingOrder;
    private int dragSortingOrder = 1000;

    private bool attached;
    private DropTarget slotAttached;
    
    private Vector3 mousePositionToFollow;
    private Vector3 originalScale;
    private Vector3 newScale;
    private bool needScaleChange;
    private Vector3 scaleChangeVelocity = new Vector3(0.0f, 0.0f, 2.0f);
    private Transform originalParent;
    private Camera mainCamera;
    private bool isCheckingUpClose;
    private bool isOverSideTable;

    private bool TryGetMousePosition(PointerEventData eventData, out Vector3 worldPosition)
    {
        Plane dragPlane = new Plane(mainCamera.transform.forward, transform.position);
        Ray ray = mainCamera.ScreenPointToRay(eventData.position);

        if(!dragPlane.Raycast(ray, out float distance))
        {
            worldPosition = default;
            return false;
        }
        worldPosition = ray.GetPoint(distance);
        return true;
    }

    private void setMousePositionToFollow(Vector3 mouseWorldPos)
    {
        mousePositionToFollow = mouseWorldPos + grabOffset;
        mousePositionToFollow.z = transform.position.z;
    }
    private void DetachFromSlot()
    {
        attached = false;
        slotAttached.DetachPiece();
        slotAttached = null;
        transform.SetParent(originalParent);
    }

    private void MoveToFront()
    {
        if(spriteRenderer != null)
        {
            originalSortingOrder = spriteRenderer.sortingOrder;
            spriteRenderer.sortingOrder = dragSortingOrder;
        }
    }

    public void CheckFragmentUpClose()
    {
        isCheckingUpClose = true;
        MoveToFront();
        GameObject.Find("Canvas").GetComponent<FragmentCloseUp>().CheckFragmentUpClose(this.gameObject);
        transform.position = new Vector3(3.0f, 2.0f, transform.position.z);
        transform.localScale = new Vector3(3.0f, 3.0f, transform.localScale.z);
    }

    public void UncheckFragment()
    {
        isCheckingUpClose = false;
        RestoreOrder();
        GameObject.Find("Canvas").GetComponent<FragmentCloseUp>().UncheckFragmentUpClose();
        transform.position = originalPosition;
        transform.localScale = originalScale;
    }
    public void OnPointerDown(PointerEventData eventData)
    {
        if(eventData.button == PointerEventData.InputButton.Left && !isCheckingUpClose)
        {
            if (!TryGetMousePosition(eventData, out Vector3 mouseWorldPos))
                return;
            MoveToFront();
            if(attached)
            {
                DetachFromSlot();
            }
            newScale = new Vector3(originalScale.x * sizeMult, originalScale.y * sizeMult, originalScale.z);
            needScaleChange = true;
            
            grabOffset = transform.position - mouseWorldPos;
            setMousePositionToFollow(mouseWorldPos);
            isDragging = true;
        }else if(eventData.button == PointerEventData.InputButton.Right || (eventData.button == PointerEventData.InputButton.Left && isCheckingUpClose))
        {
            if (!attached  && !isDragging)
            {
                if (!isCheckingUpClose)
                    CheckFragmentUpClose();
                else
                    UncheckFragment();
            }
        }
    }

    private static long SortingValue(Collider2D collider)
    {
        var renderer = collider.GetComponentInParent<SpriteRenderer>();
        if(renderer == null)
            return 0;
        
        return (long)SortingLayer.GetLayerValueFromID(renderer.sortingLayerID) * 100000 + renderer.sortingOrder;
    }

    private DropTarget FindSlotToAttach(PointerEventData eventData)
    {
        if(!TryGetMousePosition(eventData, out Vector3 point))
            return null;
        
        Collider2D[] targetsHit = dropRadius > 0.0f
            ? Physics2D.OverlapCircleAll(point, dropRadius)
            : Physics2D.OverlapPointAll(point);
        DropTarget best = null;
        long bestSort = long.MinValue;

        foreach(Collider2D hit in targetsHit)
        {
            if(hit == null || hit.transform.IsChildOf(transform))
                continue;
            var target = hit.GetComponentInParent<DropTarget>();
            if(target == null)
                continue;
            
            long sort = SortingValue(hit);
            if(sort > bestSort)
            {
                bestSort = sort;
                best = target;
            }
        }
        return best;
    }
    
    private void SetOutline(bool enabled)
    {
        spriteRenderer.material.SetFloat("_OutlineThickness", enabled ? 4f : 0f);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if(!isDragging)
            return;
        if(!TryGetMousePosition(eventData, out Vector3 mouseWorldPos))
            return;

        setMousePositionToFollow(mouseWorldPos);

        DropTarget target = FindSlotToAttach(eventData);

        if(target != null && target.TryAcceptPiece(this, true) && Vector3.Distance (transform.position, mouseWorldPos) < 1.0f)
        {
            SetOutline(true);
        }else{
            SetOutline(false);
        }
    }

    private bool AttachToSlot(DropTarget targetSlot)
    {
        if(targetSlot == null || !targetSlot.TryAcceptPiece(this, false))
            return false;
        
        transform.SetParent(targetSlot.transform);
        transform.position = targetSlot.transform.position;
        slotAttached = targetSlot;
        SetOutline(false);
        return true;
    }

    private bool TryAttachToSlot(PointerEventData eventData)
    {
        DropTarget targetSlot = FindSlotToAttach(eventData);

        if(targetSlot != null)
            attached = AttachToSlot(targetSlot);
        return attached;
    }

    private void RestoreOrder()
    {
        if(spriteRenderer != null)
        {
            spriteRenderer.sortingOrder = originalSortingOrder;
        }
    }

    public bool FragmentOverTable(PointerEventData eventData)
    {
        if(!TryGetMousePosition(eventData, out Vector3 point))
            return false;
        Collider2D[] hits = Physics2D.OverlapPointAll(point);
        foreach(Collider2D hit in hits)
        {
            if(hit.gameObject == originalParent.gameObject)
            {
                return true;
            }
        }
        return false;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if(!isDragging)
            return;
        isOverSideTable = FragmentOverTable(eventData);
        RestoreOrder();
        isDragging = false;

        newScale = originalScale;
        needScaleChange = true;
        
        if(!TryAttachToSlot(eventData))
        {
            if(returnOnRelease)
            {
                Vector2 newOriginalPos = originalParent.GetComponent<FragmentSpawner>().RandomPointOnTable();
                originalPosition = new Vector3(newOriginalPos.x, newOriginalPos.y, originalPosition.z);
            }
            return;
        }
        GameObject.Find("Canvas").GetComponent<FragmentCloseUp>().FragmentGrabText(this.gameObject);
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        /*
         *This is done to adjust the collider shape to that of the fragment, 
         *since there will be different shapes for each fragment this is the easiest way
         *to do it that doesnt seem to break anything.
        */
        Destroy(GetComponent<PolygonCollider2D>());
        PolygonCollider2D myCollider = gameObject.AddComponent<PolygonCollider2D>();
        myCollider.isTrigger = true;

        isDragging = false;
        attached = false;
        isCheckingUpClose = false;
        spriteRenderer = GetComponent<SpriteRenderer>();
        mainCamera = mainCamera = Camera.main;
        originalScale = transform.localScale;
        needScaleChange = false;
        SetOutline(false);
        if(transform.parent != null)
            originalParent = transform.parent.transform;
        if(returnOnRelease)
            originalPosition = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        if(isDragging)
        {
            transform.position = Vector3.Lerp(transform.position, mousePositionToFollow, Time.deltaTime * followSmoothness);
        }else if (!isDragging && !attached && returnOnRelease && !isCheckingUpClose  && !isOverSideTable){
            transform.position = Vector3.Lerp(transform.position, originalPosition, Time.deltaTime * returnSpeed);
        }

        if(needScaleChange && !attached)
        {
            float changeSpeed = sizeSpeed / 2.5f;
            transform.localScale = Vector3.SmoothDamp(transform.localScale, newScale, ref scaleChangeVelocity, changeSpeed);
            if(scaleChangeVelocity.sqrMagnitude < 0.0001f)
            {
                needScaleChange = false;
                scaleChangeVelocity = new Vector3 (0.0f, 0.0f, 2.0f);
            }
        }
    }
}
