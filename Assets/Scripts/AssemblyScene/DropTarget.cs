using UnityEngine;
using UnityEngine.Events;

public class DropTarget : MonoBehaviour
{

    [SerializeField] public string slotType;
    private bool slotFilled;
    private Draggable pieceAttached;
    //private CoreFragmentController myCoreController;
    

    [System.Serializable] public class DropEvent : UnityEvent<DropTarget> {}
    public DropEvent onPieceAttached = new DropEvent();
    public DropEvent onPieceDettached = new DropEvent();

    public bool holdsPiece;

    public Draggable getPieceAttached(){return pieceAttached;}
    private bool AttachPiece(Draggable piece)
    {
        if(piece == null)
            return false;
        slotFilled = true;
        pieceAttached = piece;
        onPieceAttached.Invoke(this);
        return true;
    }

    public void DetachPiece()
    {
        slotFilled = false;
        pieceAttached = null;
        onPieceDettached.Invoke(this);
    }
    public bool TryAcceptPiece(Draggable piece, bool justChecking)
    {
        if(slotFilled)
            return false;
        
        if(holdsPiece)
        {
            if(piece.GetComponent<FragmentData>().GetFragmentType() != slotType)
            {
                return false;
            }
        }
        if(justChecking)
        {
            return true;
        }
        else
        {
            return AttachPiece(piece);
        }
    }

    public bool SlotStatus()
    {return slotFilled;}

    void Start()
    {
        slotFilled = false;
    }
}
