using Godot;

public partial class CustomButton : Button
{
    private float _lowlightValue = 0.25f;
    private Color _originalModulate;

    public override void _Ready()
    {
        MouseEntered += () => SetLowlight(true);
        MouseExited += () => SetLowlight(false);

        _originalModulate = Modulate;
    }

    private void SetLowlight(bool isHovering)
    {
        Color white = Colors.White;
        Modulate = isHovering ? _originalModulate.Darkened(_lowlightValue) : white;
    }
}
