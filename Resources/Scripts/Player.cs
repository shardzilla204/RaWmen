using System.Linq;
using Godot;

namespace RaWmen;

public partial class Player : CharacterBody3D
{
    [Signal]
    public delegate void InteractedEventHandler(Node node);

    [Export]
    private PlayerController _playerController;

    [Export]
    private Area3D _playerInteract;

    [Export]
    private PlayerInterface _playerInterface;

    [Export]
    private PlayerCamera _playerCamera;

    public bool CanInteract = true;
    public Node _currentInteraction;

    public override void _Ready()
    {
        _playerInteract.AreaEntered += OnAreaEntered;
        _playerInteract.AreaExited += OnAreaExited;
        _playerController.Interacted += OnInteracted;
        _playerController.Moved += OnMoved;
    }

    private void OnInteracted()
    {
        if (_currentInteraction is NPC npc)
        {
            DialogueInterface dialogueInterface = RaWmen.PackedScenes.GetDialogueInterface(npc);
            dialogueInterface.Finished += () => _playerCamera.Zoom(false);
            _playerInterface.AddInterface(dialogueInterface);
            _playerCamera.Zoom(true);
        }

        EmitSignal(SignalName.Interacted, _currentInteraction);
    }

    private void OnMoved()
    {
        _playerCamera.Wobble();
    }

    private void OnAreaEntered(Area3D area)
    {
        if (DialogueManager.IsActive) return;
        
        string inputName = "Interact";
        string actionEvent = InputMap.ActionGetEvents(inputName).FirstOrDefault().AsText();
        _playerInterface.ShowKeybind(inputName, actionEvent);

        _currentInteraction = area.GetParent();

        CanInteract = true;
    }

    private void OnAreaExited(Area3D area)
    {
        _playerInterface.HideKeybind();

        _currentInteraction = null;

        CanInteract = false;
    }
}
