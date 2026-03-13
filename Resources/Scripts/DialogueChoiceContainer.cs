using Godot;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace RaWmen;

public partial class DialogueChoiceContainer : VBoxContainer
{
    [Signal]
    public delegate void ConfirmedChoiceEventHandler();

    private List<DialogueChoice> _dialogueChoices = new List<DialogueChoice>();
    private DialogueChoice _currentDialogueChoice = new DialogueChoice();
    private int _choiceIndex = 0;

    public override void _Ready()
    {
        _currentDialogueChoice.Connect(DialogueChoice.SignalName.Confirmed, Callable.From(SendConfirmedChoiceSignal));
    }

    public override void _Process(double delta)
    {
        if (Input.IsActionJustPressed("PreviousChoice"))
        {
            _choiceIndex = ++_choiceIndex > _dialogueChoices.Count - 1 ? 0 : _choiceIndex;
            UpdateDialogueChoice(_choiceIndex);
        }
        else if (Input.IsActionJustPressed("NextChoice"))
        {
            _choiceIndex = --_choiceIndex < 0 ? _dialogueChoices.Count - 1 : _choiceIndex;
            UpdateDialogueChoice(_choiceIndex);
        }
        else if (Input.IsActionJustPressed("ConfirmChoice"))
        {
            SendConfirmedChoiceSignal();
        }
    }

    private void SetDialogueChoices()
    {
        foreach (DialogueChoice dialogueChoice in GetChildren())
        {
            _dialogueChoices.Add(dialogueChoice);
        }
        _currentDialogueChoice = _dialogueChoices[_choiceIndex];
    }

    private void SendConfirmedChoiceSignal()
    {
        EmitSignal(SignalName.ConfirmedChoice);
    }

    public void RefreshDialogueChoices(List<DialogueChoiceData> dialogueChoicesData)
    {
        foreach (Node child in GetChildren())
        {
            child.QueueFree();
        }
        _dialogueChoices.Clear();

        foreach (DialogueChoiceData dialogueChoiceData in dialogueChoicesData)
        {
            DialogueChoice dialogueChoice = RaWmen.PackedScenes.GetDialogueChoice(dialogueChoiceData, _dialogueChoices.Count);
            dialogueChoice.Confirmed += SendConfirmedChoiceSignal;
            dialogueChoice.Selected += UpdateDialogueChoice;
            AddChild(dialogueChoice);
            _dialogueChoices.Add(dialogueChoice);
        }

        _currentDialogueChoice = _dialogueChoices[_choiceIndex];
        UpdateDialogueChoice(_choiceIndex);
    }

    private void UpdateDialogueChoice(int choiceIndex)
    {
        _choiceIndex = choiceIndex;

        _currentDialogueChoice = _dialogueChoices[_choiceIndex];
        foreach (DialogueChoice dialogueChoice in _dialogueChoices)
        {
            dialogueChoice.SetSelection(false);
        }
        _currentDialogueChoice.SetSelection(true);
    }

    public async Task<string> SelectingChoice()
    {
        await ToSignal(this, SignalName.ConfirmedChoice);
        return _currentDialogueChoice.Data.NextID;
    }
}
