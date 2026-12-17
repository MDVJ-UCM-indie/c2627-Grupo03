using TMPro;
using UnityEngine;

public class FragmentCloseUp : MonoBehaviour
{
    public GameObject fragmentZoomPanel;
    public TMP_Text fragmentZoomText;
    public TMP_Text fragmentTextText;
    public void CheckFragmentUpClose(GameObject fragment)
    {
        fragmentZoomPanel.SetActive(true);
        string fragmentName;
        if(fragment.GetComponent<FragmentData>().GetFragmentType() == "Hero")
        {
            fragmentName = fragment.GetComponent<FragmentData>().GetHeroData().DisplayName;
        }else if (fragment.GetComponent<FragmentData>().GetFragmentType() == "Beast")
        {
            fragmentName = fragment.GetComponent<FragmentData>().GetBeastData().DisplayName;
        }
        else
        {
            fragmentName = "";
        }
        switch (fragmentName)
        {
            case "Urco":
                fragmentZoomText.GetComponent<AssemblyTypeWriter>().PlayTypeWriter("Una bestia, un animal. Parece cuadrúpedo, peludo y gigantesco. No hay muchas criaturas mitológicas así en España… ¿Podría ser un Urco? Lobo gigantesco, sale del océano, es un presagio de muerte… Tiene un aspecto ominoso, y con lo que parece mostrar la tabla no sería descabellado.");
                break;
            case "Ariel":
                fragmentZoomText.GetComponent<AssemblyTypeWriter>().PlayTypeWriter("Parece casi una persona, pero no del todo. Tiene rasgos que no son los característicos de una representación humana. ¿Un híbrido? Con lo que muestra la tabla, ¿Tal vez una sirena? Viles asesinas, con una voz que cautiva hasta al más puro de corazón… Hay culturas en las que eran seres acuáticos, no voladores. Podría ser el caso.");
                break;
            case "Biriato":
                fragmentZoomText.GetComponent<AssemblyTypeWriter>().PlayTypeWriter("Este es definitivamente humano. Aunque tiene añadidos en algunas partes del cuerpo, como si fuera equipo de algún tipo. Muchos guerreros eran representados en tablas de este estilo, podría ser uno. Con un casco y un arma, sería un oponente plausible para una bestia mitológica.");
                break;
            default:
                break;
        }
        
    }

    public void FragmentGrabText(GameObject fragment)
    {
        string fragmentName;
        if(fragment.GetComponent<FragmentData>().GetFragmentType() == "Hero")
        {
            fragmentName = fragment.GetComponent<FragmentData>().GetHeroData().DisplayName;
        }else if (fragment.GetComponent<FragmentData>().GetFragmentType() == "Beast")
        {
            fragmentName = fragment.GetComponent<FragmentData>().GetBeastData().DisplayName;
        }
        else
        {
            fragmentName = "";
        }
        int random = Random.Range(0,3);
        switch (fragmentName)
        {
            case "Urco":
                if(random == 0)
                {
                    fragmentTextText.GetComponent<AssemblyTypeWriter>().PlayTypeWriter("Algo camina por la costa, pesado y amenazante. Un ser lúgubre. Encaja en el hueco, es posible que fuera así.");
                }else if(random == 1)
                {
                    fragmentTextText.GetComponent<AssemblyTypeWriter>().PlayTypeWriter("Supongo que tiene sentido; una bestia marítima gigante saliendo del agua. Es algo que llamaría la atención.");
                }else
                {
                    fragmentTextText.GetComponent<AssemblyTypeWriter>().PlayTypeWriter("La figura de un animal grande y sombrío, avanzando en la noche. ¿Podría ser ese el caso?");
                }
                break;
            case "Ariel":
                if(random == 0)
                {
                    fragmentTextText.GetComponent<AssemblyTypeWriter>().PlayTypeWriter("Figura antropomórfica cerca del agua… Me parece que encaja con el contexto de los demás grabados.");
                }else if(random == 1)
                {
                    fragmentTextText.GetComponent<AssemblyTypeWriter>().PlayTypeWriter("Un ser con aletas… Zona que podría interpretarse como un mar… Resulta lógico que esta pieza forme parte de esta historia.");
                }else
                {
                    fragmentTextText.GetComponent<AssemblyTypeWriter>().PlayTypeWriter("¿Y si esto es algo que atrae hacia el agua en lugar de salir del mismo? El héroe podría sufrir de su tentación.");
                }
                break;
            case "Biriato":
                if(random == 0)
                {
                    fragmentTextText.GetComponent<AssemblyTypeWriter>().PlayTypeWriter("¿Tal vez un soldado haciendo guardia? Aunque es un edificio pequeño… ¿Su casa? ¿Algo alertó sus sentidos?");
                }else if(random == 1)
                {
                    fragmentTextText.GetComponent<AssemblyTypeWriter>().PlayTypeWriter("Esto podría ser un hombre dispuesto a defender su hogar ante todo, con las habilidades necesarias para ello. Listo incluso en la oscuridad de la noche.");
                }else
                {
                    fragmentTextText.GetComponent<AssemblyTypeWriter>().PlayTypeWriter("Alguien no solo despierto por la noche, sino preparado para estarlo, como si estuviera acostumbrado… La pieza parece que cuadra en el sitio, ¿No?");
                }
                
                break;
            default:
                break;
        }
    }
    public void UncheckFragmentUpClose()
    {
        fragmentZoomPanel.SetActive(false);
    }
}
