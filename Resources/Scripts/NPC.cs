using Godot;
using System.Collections.Generic;
using System.Linq;

namespace RaWmen;

public partial class NPC : MeshInstance3D
{
    [Export(PropertyHint.Enum, "Old Man, Chad Thundercock")]
    private string _speakerName;

    [Export]
    private Area3D _interactArea;

    private bool _isInteractable = false;
    public string SpeakerName => _speakerName;

    public override void _Ready()
    {
    }

    public override void _Process(double delta)
    {
    }
}
