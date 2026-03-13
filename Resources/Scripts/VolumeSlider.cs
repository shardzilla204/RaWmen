using Godot;

namespace RaWmen;

public partial class VolumeSlider : VBoxContainer
{
    [Export] 
    private AudioBus _audioBus;

    [Export]
    private Label _busLabel;

    [Export]
    private HSlider _volumeSlider;

    public override void _Ready()
    {
        _volumeSlider.ValueChanged += VolumeChanged;

        _busLabel.Text = $"{_audioBus}";
        Texture2D grabberTexture = _volumeSlider.GetThemeIcon("Grabber");
        GD.Print(grabberTexture);
    }

    private void VolumeChanged(double value)
    {
        RaWmen.Signals.EmitSignal(Signals.SignalName.VolumeChanged, (int) _audioBus, value);
    }
}
