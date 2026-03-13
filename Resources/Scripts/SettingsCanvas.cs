using Godot;

namespace RaWmen;

public partial class SettingsCanvas : TextureRect
{
    [Export]
    private CustomButton _exitButton;

    public override void _Ready()
    {
        _exitButton.Pressed += Exit;
    }

    private void Exit()
    {
        MainMenuCanvas mainMenuCanvas = (MainMenuCanvas) RaWmen.PackedScenes.GetCanvas(CanvasType.MainMenu);
        AddSibling(mainMenuCanvas);
        QueueFree();
    }
}
