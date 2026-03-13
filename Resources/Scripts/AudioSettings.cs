using Godot;

namespace RaWmen;

public enum AudioBus
{
    None = -1,
    Master,
    Music,
    Sound
}

public partial class AudioSettings : Node
{
    public override void _EnterTree()
    {
        RaWmen.Signals.VolumeChanged += VolumeChanged;
    }

    private void VolumeChanged(int audioBusIndex, double value)
    {
        AudioServer.SetBusVolumeDb(audioBusIndex, (float) value);
    }
}
