using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

public class CoreFragmentController : MonoBehaviour
{
    public DropTarget[] slotList;
    [SerializeField] private List<HeroData> _availableHeroes = new();
    [SerializeField] private List<BeastData> _availableBeasts = new();

    [System.Serializable] public class CoreFragEvent : UnityEvent<CoreFragmentController>{}
    public CoreFragEvent onCoreFragmentFull = new CoreFragEvent();

    public IReadOnlyList<HeroData> AvailableHeroes => _availableHeroes;
    public IReadOnlyList<BeastData> AvailableBeasts => _availableBeasts;

    private bool slotsFilled()
    {
        if(slotList.Length > 0)
        {
            bool allFilled = true;
            foreach(DropTarget slot in slotList)
            {
                if(!slot.SlotStatus())
                    allFilled = false;
            }
            return allFilled;
        }
        return false;
    }
    public bool CheckSlotsFilled() {return slotsFilled();}
    public void OnSlotFilled()
    {
        if(slotsFilled())
        {
            HeroData heroToSet = null;
            BeastData beastToSet = null;
            foreach(DropTarget slot in slotList)
            {
                FragmentData slotFragmentInfo = slot.getPieceAttached().GetComponent<FragmentData>();
                switch(slotFragmentInfo.GetFragmentType())
                {
                    case "Hero":
                        heroToSet = slotFragmentInfo.GetHeroData();
                        break;
                    case "Beast":
                        beastToSet = slotFragmentInfo.GetBeastData();
                        break;
                    case "Other":
                        break; //In case we want object or the like in future versions
                    default:
                        break;
                }
            }
            GameManager.Instance.CurrentLevel.SelectCharacters(heroToSet, beastToSet);
            onCoreFragmentFull.Invoke(this);
        }
    }

    public void OnSlotCleared()
    {
        GameManager.Instance.CurrentLevel.SelectCharacters(null, null);
        //Code to set up to unprepare de scene change
    }

}
