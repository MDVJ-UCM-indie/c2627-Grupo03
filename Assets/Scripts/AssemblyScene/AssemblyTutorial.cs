using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class AssemblyTutorial : MonoBehaviour, IPointerDownHandler
{
    public GameObject sideTable;
    private List<FragmentData> heroFragments = new();
    private List<FragmentData> beastFragments = new();
    private int tutorialIndex;
    private bool tutorialCanNext;

    private String[] tutorialTips = {"Ante tí tienes una mesa con una serie de fragmentos que cuentan una historia, intenta montarlos para empezar a interpretar.",
     "Para montar la tabla tienes que arrastrar los fragmentos a los lugares correctos.",
     "Los fragmentos brillan cuando pasan por encima del lugar al que pertenecen"};
    
    public AssemblyTypeWriter assemblyText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        tutorialIndex = 0;
        FragmentData[] allFragments;
        allFragments = sideTable.GetComponentsInChildren<FragmentData>();
        if(allFragments.Length > 0)
        {
            foreach(FragmentData fragment in allFragments)
            {
                fragment.gameObject.GetComponent<Draggable>().enabled = false;
                if(fragment.GetFragmentType() == "Hero")
                {
                    heroFragments.Add(fragment);
                }
                else if(fragment.GetFragmentType() == "Beast")
                {
                    beastFragments.Add(fragment);
                }
            }
        }else
        {
            Debug.Log("No children found");

        }
        assemblyText.PlayTypeWriter(tutorialTips[tutorialIndex]);
    }

    public void OnTextStarted()
    {
        tutorialCanNext = false;
    }

    public void OnTextWritten()
    {
        tutorialCanNext = true;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if(tutorialCanNext)
        {
            tutorialIndex++;
            if(tutorialIndex < tutorialTips.Length)
            {
                assemblyText.PlayTypeWriter(tutorialTips[tutorialIndex]);
                if(tutorialIndex > 1)
                {
                    foreach(FragmentData heroFragment in heroFragments)
                    {
                        heroFragment.gameObject.GetComponent<Draggable>().enabled = true;
                    }
                    foreach(FragmentData beastFragment in beastFragments)
                    {
                        beastFragment.gameObject.GetComponent<Draggable>().enabled = true;
                    }
                }
            }
        }
        
    }
}
