using Godot;

namespace RaWmen;

public partial class Signals : Node
{
    [Signal]
    public delegate void VolumeChangedEventHandler(int audioBusIndex, double value);

    [Signal]
    public delegate void CanvasChangedEventHandler(CanvasType canvasType);

    [Signal]
    public delegate void ShowKeybindEventHandler(Key keybind);

    [Signal]
    public delegate void HideKeybindEventHandler();
}
