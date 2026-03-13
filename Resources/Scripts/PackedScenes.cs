using Godot;

namespace RaWmen;

public partial class PackedScenes : Node
{
    [Export]
    private PackedScene _dialogueInterface;

    [Export]
    private PackedScene _dialogueChoice;

    [ExportGroup("Canvases")]
    [Export]
    private PackedScene _mainMenuCanvas;

    [Export]
    private PackedScene _settingsCanvas;

    [Export]
    private PackedScene _gameCanvas;

    public DialogueInterface GetDialogueInterface(NPC npc)
    {
        DialogueInterface dialogueInterface = _dialogueInterface.Instantiate<DialogueInterface>();
        dialogueInterface.SetDialogueData(npc);
        return dialogueInterface;
    }

    public DialogueChoice GetDialogueChoice(DialogueChoiceData dialogueChoiceData, int choiceIndex)
    {
        DialogueChoice dialogueChoice = _dialogueChoice.Instantiate<DialogueChoice>();
        dialogueChoice.SetData(dialogueChoiceData, choiceIndex);
        return dialogueChoice;
    }

    public Node GetCanvas(CanvasType canvasType) => canvasType switch
    {
        CanvasType.MainMenu => _mainMenuCanvas.Instantiate<MainMenuCanvas>(),
        CanvasType.Settings => _settingsCanvas.Instantiate<SettingsCanvas>(),
        CanvasType.Game => _gameCanvas.Instantiate<GameCanvas>(),
        _ => _mainMenuCanvas.Instantiate<MainMenuCanvas>()
    };
}
