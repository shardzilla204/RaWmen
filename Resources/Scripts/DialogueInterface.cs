using System.Collections.Generic;
using System.Linq;
using Godot;

namespace RaWmen;

public partial class DialogueInterface : MarginContainer
{
    [Signal]
    public delegate void FinishedEventHandler();

    [Export(PropertyHint.Range, "0.01,1,0.01")]
    private float _delay = 0.1f;

    [Export]
    private Timer _delayTimer;
    
    [Export]
    private Label _speakerLabel;

    [Export]
    private Label _dialogueLabel;

    [Export]
    private DialogueChoiceContainer _dialogueChoiceContainer;

    private DialogueData _dialogueData;
    private List<char> _characters = new List<char>();

    public override void _ExitTree()
    {
        DialogueManager.IsActive = false;
        Input.MouseMode = Input.MouseModeEnum.Captured;

        EmitSignal(SignalName.Finished);
    }

    public override void _EnterTree()
    {
        DialogueManager.IsActive = true;
        Input.MouseMode = Input.MouseModeEnum.Confined;
    }

    public override void _Ready()
    {
        _delayTimer.Timeout += AddCharacter;
        _delayTimer.WaitTime = _delay;
        TalkToNPC();
    }

    public async void TalkToNPC()
    {
        string nextID = "0";
        while (!string.IsNullOrEmpty(nextID))
        {
            LoadText(nextID);

            DialogueLineData dialogueLineData = _dialogueData.Lines.Find(line => line.ID == $"{_dialogueData.ID}{nextID}");
            _dialogueChoiceContainer.RefreshDialogueChoices(dialogueLineData.Choices);
            
            nextID = await _dialogueChoiceContainer.SelectingChoice();
        }

        QueueFree();
    }

    // Have the dialogue and add a letter and update the label. Having a delay for each iteration
    public async void LoadText(string nextID)
    {
        _characters = new List<char>();

        _delayTimer.Stop();

        bool result = int.TryParse(nextID, out int id);
        if (!result)
        {
            GD.Print("ERROR: Loading Text");
            return;
        }

        _dialogueLabel.Text = "";

        DialogueLineData dialogueLineData = _dialogueData.Lines.Find(line => line.ID == $"{_dialogueData.ID}{id}");
        _speakerLabel.Text = $"{dialogueLineData.Speaker}";

        string speakerText = $"{dialogueLineData.Text}";
        GD.Print($"Speaker Text: {speakerText}");
        string[] words = speakerText.Split();

        foreach (string word in words)
        {
            GD.Print($"Word: {word}");
            foreach (char character in word)
            {
                _characters.Add(character);
            }
            _characters.Add(' ');
        }
        _delayTimer.Start();
    }

    private void AddCharacter()
    {
        if (_characters.Count == 0)
        {
            _delayTimer.Stop();
            return;
        }
        char character = _characters[0];
        _dialogueLabel.Text += character;
        _characters.RemoveAt(0);
    }

    public void SetDialogueData(NPC npc)
    {
        _dialogueData = DialogueManager.FindDialogueData(npc);
    }
}
