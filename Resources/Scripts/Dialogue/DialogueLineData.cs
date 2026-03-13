using Godot;
using System.Collections.Generic;

namespace RaWmen;

public partial class DialogueLineData : Node
{
    public DialogueLineData(string id, string speaker, string text, List<DialogueChoiceData> choices = null)
    {
        ID = id;
        Speaker = speaker;
        Text = text;
        Choices = choices;
    }

    public string ID;
    public string Speaker;
    public string Text;
    public List<DialogueChoiceData> Choices = new List<DialogueChoiceData>();
}
