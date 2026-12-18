using System;
using System.Collections.Generic;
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

    private String[] tutorialTips = {"Pues bueno, a reconstruir la tabla e interpretar los hechos. A ver qué tal se me da, espero que a los académicos les guste.",
     "Parece que hay una especie de casa o edificio, una luna y algo como si fueran olas. Tiene pinta de que representa una escena costera, tiene sentido siendo de Vigo.",
     "Y respecto a los fragmentos sueltos, por un lado tengo estos, que parecen ser del posible héroe de la historia.",
     "Y por otro, estos que representan más unas bestias. Los antagonistas principales de relatos así, sin duda.",
     "Solo tengo que arrastrarlos hasta su lugar en la tabla, y ver por qué combinación me decanto. Y además, siempre puedo inspeccionarlos más de cerca con el clic derecho."};
    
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
