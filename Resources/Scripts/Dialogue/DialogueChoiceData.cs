using Godot;
using System.Collections.Generic;

namespace RaWmen;

public partial class DialogueChoiceData : Node
{
    public DialogueChoiceData(string dialogueLineId, string text, string nextId, List<string> conditions = null)
    {
        DialogueLineID = dialogueLineId;
        Text = text;
        NextID = nextId;
        Conditions = conditions;
    }

    public string DialogueLineID;
    public string NextID;
    public string Text;
    public List<string> Conditions;
}
