using Godot;
using System.Collections.Generic;

namespace RaWmen;

public partial class DialogueData : Node
{
    public DialogueData(string id, List<DialogueLineData> lines)
    {
        ID = id;
        Lines = lines;
    }

    public string ID;
    public List<DialogueLineData> Lines = new List<DialogueLineData>();
}
