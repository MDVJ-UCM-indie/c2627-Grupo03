using UnityEngine;

public class FragmentData : MonoBehaviour
{
    private HeroData myHeroData;
    private BeastData myBeastData;


    public void SetMyHeroData(HeroData heroData){myHeroData = heroData;}
    public void SetMyBeastData(BeastData beastData){myBeastData = beastData;}

    public HeroData GetHeroData(){return myHeroData;}
    public BeastData GetBeastData(){return myBeastData;}

    public string GetFragmentType()
    {
        if(myHeroData == null && myBeastData != null)
        {
            return "Hero";
        }else if (myHeroData != null && myBeastData == null)
        {
            return "Beast";
        }
        else
        {
            return "Other";
        }
    }
}
