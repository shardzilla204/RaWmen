using Godot;

namespace RaWmen;

public partial class DialogueChoice : HBoxContainer
{
    [Signal]
    public delegate void ConfirmedEventHandler();

    [Signal]
    public delegate void SelectedEventHandler(int choiceIndex);

    [Export]
    private TextureRect _arrowTexture;

    [Export]
    private NinePatchRect _texture;

    [Export]
    private Label _choiceLabel;

    [Export]
    public bool IsSelected = false;

    public DialogueChoiceData Data;

    public int ChoiceIndex = 0;

    public override void _Ready()
    {
        MouseEntered += OnMouseEntered;

        SetSelection(IsSelected);
        TweenArrowPosition();
    }

    public override void _Input(InputEvent @event)
    {
        if (!IsSelected || @event is not InputEventMouseButton mouseButton) return;
        if (!mouseButton.IsPressed() || mouseButton.ButtonIndex != MouseButton.Left) return;

        EmitSignal(SignalName.Confirmed);
    }

    private void OnMouseEntered()
    {
        SetSelection(true);
        EmitSignal(SignalName.Selected, ChoiceIndex);
    }

    public void SetData(DialogueChoiceData dialogueChoiceData, int choiceIndex)
    {
        Data = dialogueChoiceData;
        _choiceLabel.Text = $"{Data.Text}";

        ChoiceIndex = choiceIndex;
    }

    public void SetSelection(bool isSelected)
    {
        IsSelected = isSelected;
        _arrowTexture.Visible = IsSelected;

        Color originalModulate = _texture.SelfModulate;
        float alpha = isSelected ? 0.5f : 0.25f;
        originalModulate.A = alpha;
        _texture.SelfModulate = originalModulate;
    }

    private void TweenArrowPosition()
    {
        float duration = 1f;
        Vector2 offset = new Vector2(3, 0);

        Tween tween = CreateTween().SetLoops().SetTrans(Tween.TransitionType.Quad);
        tween.TweenProperty(_arrowTexture, "position", offset, duration);
        tween.Chain().TweenProperty(_arrowTexture, "position", -offset, duration);
    }
}
