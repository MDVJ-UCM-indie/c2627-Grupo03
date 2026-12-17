using System;
using UnityEngine;

[Serializable]
public class HeroTextPools
{
    [Header("Action Options")]
    public TextPool AttackOptionPool;
    public TextPool DefendOptionPool;
    public TextPool TalkOptionPool;

    [Header("Combat Dialogues")]
    public TextPool AttackDialoguePool;
    public TextPool DefendDialoguePool;
    public TextPool TalkDialoguePool;
}
