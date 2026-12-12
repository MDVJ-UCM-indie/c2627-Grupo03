using UnityEngine;

public class CoreFragmentController : MonoBehaviour
{
    public DropTarget[] slotList;

    private bool slotsFilled()
    {
        if(slotList.Length > 0)
        {
            bool allFilled = true;
            foreach(var slot in slotList)
            {
                if(!slot.SlotStatus())
                    allFilled = false;
            }
            return allFilled;
        }
        return false;
    }

    /*private OnSlotFilled()
    {
        if(slotsFilled())
        {
            GameManager.Instance.CurrentLevel.SelectedHero = 
        }
    }*/

}
