using UnityEngine;

public class FragmentCloseUp : MonoBehaviour
{
    [SerializeField] private AssemblyMessages _inspectMessages;
    [SerializeField] private AssemblyMessages _assemblyMessages;
    [SerializeField] private TextTable _table;

    public void CheckFragmentUpClose(GameObject fragment)
    {
        _inspectMessages.ShowText(_table.Pick(BuildQuery(fragment, TextId.PieceInspected)));
    }

    public void FragmentGrabText(GameObject fragment)
    {
        //  _assemblyMessages.ShowText(_table.Pick(BuildQuery(fragment, TextId.PieceGrabbed)));

        //     case "Urco": Urco
        //         fragmentZoomText.GetComponent<AssemblyTypeWriter>().PlayTypeWriter("Una bestia, un animal. Parece cuadrúpedo, peludo y gigantesco. No hay muchas criaturas mitológicas así en España… ¿Podría ser un Urco? Lobo gigantesco, sale del océano, es un presagio de muerte… Tiene un aspecto ominoso, y con lo que parece mostrar la tabla no sería descabellado.");
        //         break;
        //     case "Ariel": Siren
        //         fragmentZoomText.GetComponent<AssemblyTypeWriter>().PlayTypeWriter("Parece casi una persona, pero no del todo. Tiene rasgos que no son los característicos de una representación humana. ¿Un híbrido? Con lo que muestra la tabla, ¿Tal vez una sirena? Viles asesinas, con una voz que cautiva hasta al más puro de corazón… Hay culturas en las que eran seres acuáticos, no voladores. Podría ser el caso.");
        //         break;
        //     case "Biriato": Warrior
        //         fragmentZoomText.GetComponent<AssemblyTypeWriter>().PlayTypeWriter("Este es definitivamente humano. Aunque tiene añadidos en algunas partes del cuerpo, como si fuera equipo de algún tipo. Muchos guerreros eran representados en tablas de este estilo, podría ser uno. Con un casco y un arma, sería un oponente plausible para una bestia mitológica.");
        //         break;
    }

    public void UncheckFragmentUpClose()
    {
        _inspectMessages.StopNow();
    }

    private TextQuery BuildQuery(GameObject fragment, TextId id)
    {
        FragmentData data = fragment.GetComponent<FragmentData>();
        TextQuery query = new() { Id = id };

        if (data.GetFragmentType() == "Hero")
        {
            query.HeroRole = data.GetHeroData().Role;
        }
        else if (data.GetFragmentType() == "Beast")
        {
            query.BeastRole = data.GetBeastData().Role;
        }

        return query;
    }
}