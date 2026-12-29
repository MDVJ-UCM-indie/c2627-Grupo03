using System.Collections.Generic;
using UnityEngine;
using Yarn.Unity;

public class AssemblyTutorial : MonoBehaviour
{
    [SerializeField] bool _isTutorialActive;
    [SerializeField] private DialogueRunner _runner;
    [SerializeField] private string _startNode = "AssemblyTutorial";
    public GameObject sideTable;
    private List<FragmentData> heroFragments = new();
    private List<FragmentData> beastFragments = new();

    async void Start()
    {
        if (_isTutorialActive)
        {
            FragmentData[] allFragments;
            allFragments = sideTable.GetComponentsInChildren<FragmentData>();
            if (allFragments.Length > 0)
            {
                foreach (FragmentData fragment in allFragments)
                {
                    fragment.gameObject.GetComponent<Draggable>().enabled = false;
                    if (fragment.GetFragmentType() == "Hero")
                    {
                        heroFragments.Add(fragment);
                    }
                    else if (fragment.GetFragmentType() == "Beast")
                    {
                        beastFragments.Add(fragment);
                    }
                }
            }
            else
            {
                Debug.Log("No children found");
            }
            _runner.AddCommandHandler<int>("tutorial_step", ApplyStep);
            await _runner.RunDialogue(_startNode, destroyCancellationToken);
        }

    }


    public void ApplyStep(int tutorialIndex)
    {
        if (tutorialIndex == 2)
        {
            foreach (FragmentData beastFragment in beastFragments)
            {
                beastFragment.gameObject.SetActive(false);
            }
        }
        if (tutorialIndex == 3)
        {
            foreach (FragmentData beastFragment in beastFragments)
            {
                beastFragment.gameObject.SetActive(true);
            }
            foreach (FragmentData heroFragment in heroFragments)
            {
                heroFragment.gameObject.SetActive(false);
            }
        }
        if (tutorialIndex > 3)
        {
            foreach (FragmentData heroFragment in heroFragments)
            {
                heroFragment.gameObject.SetActive(true);
                heroFragment.gameObject.GetComponent<Draggable>().enabled = true;
            }
            foreach (FragmentData beastFragment in beastFragments)
            {
                beastFragment.gameObject.SetActive(true);
                beastFragment.gameObject.GetComponent<Draggable>().enabled = true;
            }
        }
    }
}