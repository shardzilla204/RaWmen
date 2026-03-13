using Godot;

namespace RaWmen;

public partial class PlayerInterface : Control
{
    private Label _keybindLabel;

    public void AddInterface(Node nodeInterface)
    {
        HideKeybind();
        AddChild(nodeInterface);
    }

    public void ShowKeybind(string inputName, string actionEvent)
    {
        Vector2 offset = new Vector2(0, 40);
        Label keybindLabel = new Label()
        {
            Text = $"Press [{actionEvent}] to {inputName}"
        };
        keybindLabel.SetAnchorsAndOffsetsPreset(LayoutPreset.Center);
        keybindLabel.Position += offset;

        _keybindLabel = keybindLabel;
        AddChild(_keybindLabel);
    }

    public void HideKeybind()
    {
        if (IsInstanceValid(_keybindLabel))
        {
            _keybindLabel.QueueFree();
        }
    }
}
