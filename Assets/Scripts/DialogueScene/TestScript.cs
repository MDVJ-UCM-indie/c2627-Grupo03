using UnityEngine;
using Yarn.Unity;

enum HeroType
{
    Warrior,
    Other
}
public class TestScript : MonoBehaviour
{
    [SerializeField] 
    private HeroType heroType;
    [SerializeField]
    private DialogueRunner dialogueRunner;

    private void Start()
    {
        dialogueRunner.VariableStorage.SetValue("$heroType", heroType.ToString());
    }
}
