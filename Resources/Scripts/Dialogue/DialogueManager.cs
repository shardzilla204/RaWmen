using Godot;
using GC = Godot.Collections;
using System.Collections.Generic;
using System.Linq;

namespace RaWmen;

public partial class DialogueManager : Node
{
    public static bool IsActive = false;
    
    public static List<DialogueData> DialoguesData = new List<DialogueData>();

    public override void _EnterTree()
    {
        DialoguesData = GetDialoguesData();
    }

    private List<DialogueData> GetDialoguesData()
    {
        string fileName = "Dialogues";
        GC.Dictionary<string, Variant> data = RaWmen.LoadFile(fileName).As<GC.Dictionary<string, Variant>>();
        GC.Array<Variant> days = data["Dialogues"].As<GC.Array<Variant>>();

        List<DialogueData> dialoguesData = new List<DialogueData>();
        foreach (GC.Array<string> dialogues in days)
        {
            foreach (string dialogueId in dialogues)
            {
                List<DialogueLineData> dialogueLinesData = GetDialogueLinesData(dialogueId);
                DialogueData dialogueData = new DialogueData(dialogueId, dialogueLinesData);
                dialoguesData.Add(dialogueData);
                PrintRich.PrintDialogue(dialogueData);
            }
        }
        return dialoguesData;
    }

    private List<DialogueLineData> GetDialogueLinesData(string dialogueId)
    {
        string fileName = "DialogueLines";
        GC.Array<GC.Dictionary<string, Variant>> data = RaWmen.LoadFile(fileName).As<GC.Array<GC.Dictionary<string, Variant>>>();
        GC.Dictionary<string, Variant> dialogue = data.FirstOrDefault(data => data["DialogueID"].As<string>() == dialogueId);
        GC.Array<Variant> dialogueLinesData = dialogue["DialogueLines"].As<GC.Array<Variant>>();

        List<DialogueLineData> dialogueLines = new List<DialogueLineData>();
        foreach (GC.Dictionary<string, Variant> dialogueLineData in dialogueLinesData)
        {
            string id = dialogueLineData["ID"].As<string>();
            string speaker = dialogueLineData["Speaker"].As<string>();
            string text = dialogueLineData["Text"].As<string>();
            List<DialogueChoiceData> choicesData = GetDialogueChoicesData(id);

            DialogueLineData dialogueLine = new DialogueLineData(id, speaker, text, choicesData);
            dialogueLines.Add(dialogueLine);
        }
        return dialogueLines;
    }

    private List<DialogueChoiceData> GetDialogueChoicesData(string dialogueLineId)
    {
        string fileName = "DialogueChoices";
        GC.Array<GC.Dictionary<string, Variant>> data = RaWmen.LoadFile(fileName).As<GC.Array<GC.Dictionary<string, Variant>>>();
        GC.Dictionary<string, Variant> dialogueLine = data.FirstOrDefault(data => data["DialogueLineID"].As<string>() == dialogueLineId);
        GC.Array<Variant> dialogueChoicesData = dialogueLine["DialogueChoices"].As<GC.Array<Variant>>();

        List<DialogueChoiceData> dialogueChoices = new List<DialogueChoiceData>();
        foreach (GC.Dictionary<string, Variant> dialogueChoiceData in dialogueChoicesData)
        {
            string response = dialogueChoiceData["Response"].As<string>();
            string nextId = dialogueChoiceData["NextID"].As<string>();
            List<string> conditions = dialogueChoiceData.ContainsKey("Conditions") ? dialogueChoiceData["Conditions"].As<GC.Array<string>>().ToList() : new List<string>();

            DialogueChoiceData dialogueChoice = new DialogueChoiceData(dialogueLineId, response, nextId, conditions);
            dialogueChoices.Add(dialogueChoice);
        }
        return dialogueChoices;
    }

    public static DialogueData FindDialogueData(NPC npc)
    {
        string targetID = $"{npc.SpeakerName.Replace(" ", "")}{RaWmen.DayCount}";
        GD.Print($"Target ID: {targetID}");
        DialogueData targetDialogueData = DialoguesData.Find(dialogueData => dialogueData.ID == targetID);
        PrintRich.PrintDialogue(targetDialogueData);
        return targetDialogueData;
    }
}
