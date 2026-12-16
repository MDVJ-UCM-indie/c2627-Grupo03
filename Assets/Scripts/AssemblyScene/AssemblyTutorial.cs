using System;
using System.Collections.Generic;
using Microsoft.Unity.VisualStudio.Editor;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class AssemblyTutorial : MonoBehaviour, IPointerDownHandler
{
    [SerializeField] bool _isTutorialActive;
    public GameObject sideTable;
    public GameObject dialogTriangle;
    private List<FragmentData> heroFragments = new();
    private List<FragmentData> beastFragments = new();
    private int tutorialIndex;
    private bool tutorialCanNext;

    private String[] tutorialTips = {"Ante tí tienes una mesa con una serie de fragmentos que cuentan una historia, intenta montarlos para empezar a interpretar.",
     "Para montar la tabla tienes que arrastrar los fragmentos a los lugares correctos.",
     "Hay dos tipos de fragmentos, los héroes, que representan a la figura que protagoniza la historia",
     "Y las bestias, que son quien plantea el drama de la historia",
     "Prueba a arrastrar uno de los fragmentos, verás que brillan al pasar por encima del lugar al que pertenecen"};
    
    public AssemblyTypeWriter assemblyText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(_isTutorialActive)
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
        
    }

    public void OnTextStarted()
    {
        tutorialCanNext = false;
        dialogTriangle.SetActive(false);
    }

    public void OnTextWritten()
    {
        tutorialCanNext = true;
        dialogTriangle.SetActive(true);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if(tutorialCanNext)
        {
            tutorialIndex++;
            if(tutorialIndex < tutorialTips.Length)
            {
                assemblyText.PlayTypeWriter(tutorialTips[tutorialIndex]);
                if (tutorialIndex == 2)
                {
                    foreach(FragmentData beastFragment in beastFragments)
                    {
                        beastFragment.gameObject.SetActive(false);
                    }
                }
                if (tutorialIndex == 3)
                {
                    foreach(FragmentData beastFragment in beastFragments)
                    {
                        beastFragment.gameObject.SetActive(true);
                    }
                    foreach(FragmentData heroFragment in heroFragments)
                    {
                        heroFragment.gameObject.SetActive(false);
                    }
                }
                if(tutorialIndex > 3)
                {
                    foreach(FragmentData heroFragment in heroFragments)
                    {
                        heroFragment.gameObject.SetActive(true);
                        heroFragment.gameObject.GetComponent<Draggable>().enabled = true;
                    }
                    foreach(FragmentData beastFragment in beastFragments)
                    {
                        beastFragment.gameObject.SetActive(true);
                        beastFragment.gameObject.GetComponent<Draggable>().enabled = true;
                    }
                    dialogTriangle.SetActive(false);
                }
            }
        }
        
    }
}
