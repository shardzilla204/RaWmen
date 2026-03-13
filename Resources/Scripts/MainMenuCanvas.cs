using Godot;

namespace RaWmen;

public partial class MainMenuCanvas : TextureRect
{
    [Export]
    private Button _startButton;

    [Export]
    private Button _optionButton;

    [Export]
    private Button _exitButton;

    public override void _Ready()
    {
        _startButton.Pressed += StartGame;
        _optionButton.Pressed += ShowOptions;
        _exitButton.Pressed += ExitGame;
    }

    private void StartGame()
    {
        GameCanvas gameCanvas = (GameCanvas) RaWmen.PackedScenes.GetCanvas(CanvasType.Game);
        AddSibling(gameCanvas);
        QueueFree();
    }

    private void ShowOptions()
    {
        SettingsCanvas settingsCanvas = (SettingsCanvas) RaWmen.PackedScenes.GetCanvas(CanvasType.Settings);
        AddSibling(settingsCanvas);
        QueueFree();
    }

    private void ExitGame()
    {
        GetTree().Quit();
    }
}
