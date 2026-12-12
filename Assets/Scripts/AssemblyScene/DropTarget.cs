using UnityEngine;
using UnityEngine.Events;

public class DropTarget : MonoBehaviour
{

    private bool slotFilled;
    private Draggable pieceAttached;
    //private CoreFragmentController myCoreController;
    //private SlotType to be defined but it will hold the type of fragment that goes on the slot

    [System.Serializable] public class DropEvent : UnityEvent<DropTarget> {}
    public DropEvent onPieceAttached = new DropEvent();
    public DropEvent onPieceDettached = new DropEvent();

    public bool holdsPiece;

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
        /*if(holdsPiece)
            tell myCoreController to remove the piece from the game manager
        */
        pieceAttached = null;
        onPieceDettached.Invoke(this);
    }
    public bool TryAcceptPiece(Draggable piece, bool justChecking)
    {
        if(slotFilled)
            return false;
        
        /*if(holdsPiece)
        {
            If type of piece is different to the type in the slot returns false
        }*/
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
