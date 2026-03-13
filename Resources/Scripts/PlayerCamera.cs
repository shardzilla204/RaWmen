using Godot;

namespace RaWmen;

public partial class PlayerCamera : Camera3D
{
    [Export]
    private float _mouseSensitivity = 0.5f;

    [Export]
    private float _tiltLowerLimit = Mathf.DegToRad(-75);

    [Export]
    private float _tiltUpperLimit = Mathf.DegToRad(75);

    [ExportGroup("Wobble")]
    [Export(PropertyHint.Range, "0.2,1,0.1")]
    private float _wobbleOffset = 0.5f;

    [Export(PropertyHint.Range, "0.05,0.2,0.05")]
    private float _wobbleSpeed = 0.15f;

    [ExportGroup("Zoom")]
    [Export(PropertyHint.Range, "80,90,5")]
    private float _defaultFov = 90f;

    [Export(PropertyHint.Range, "55,75,5")]
    private float _zoomFov = 75f;

    [Export(PropertyHint.Range, "0.2,1,0.1")]
    private float _zoomSpeed = 0.5f;

    private Player _player;

    private float _rotationInput = 0f;
    private float _tiltInput = 0f;
    private Vector3 _mouseRotation = Vector3.Zero;

    private bool _isWobbling = false;

    public override void _Ready()
    {
        _player = GetParent<Player>();
        Fov = _defaultFov;

        Input.MouseMode = Input.MouseModeEnum.Captured;
    }

    public override void _PhysicsProcess(double delta)
    {
        if (DialogueManager.IsActive) return;
        
        UpdateCamera((float) delta);
    }

    public override void _Input(InputEvent @event)
    {
        if (@event is not InputEventMouseMotion mouseMotion) return;

        _rotationInput = -mouseMotion.Relative.X * _mouseSensitivity;
        _tiltInput = -mouseMotion.Relative.Y * _mouseSensitivity;
    }

    private void UpdateCamera(float delta)
    {
        _mouseRotation.X += _tiltInput * delta;
        _mouseRotation.X = Mathf.Clamp(_mouseRotation.X, _tiltLowerLimit, _tiltUpperLimit);
        _mouseRotation.Y += _rotationInput * delta;

        Vector3 cameraRotation = new Vector3(_mouseRotation.X, 0, 0);
        Basis = Basis.FromEuler(cameraRotation);
        Rotation = new Vector3(Rotation.X, Rotation.Y, 0);

        Vector3 playerRotation = new Vector3(0, _mouseRotation.Y, 0);
        _player.Basis = Basis.FromEuler(playerRotation);

        _rotationInput = 0;
        _tiltInput = 0;
    }

    public void Wobble()
    {
        if (_isWobbling) return;

        _isWobbling = true;

        Vector3 position = Position;
        Vector3 targetPosition = new Vector3(position.X, position.Y + _wobbleOffset, position.Z);
        Tween tween = CreateTween().SetTrans(Tween.TransitionType.Quad);
        tween.TweenProperty(this, "position", targetPosition, _wobbleSpeed);
        tween.Chain().TweenProperty(this, "position", position, _wobbleSpeed);
        tween.Finished += () => _isWobbling = false;
    }

    public void Zoom(bool isZoomingIn)
    {
        float targetFov = isZoomingIn ? _zoomFov : _defaultFov;
        Tween tween = CreateTween().SetTrans(Tween.TransitionType.Quad);
        tween.TweenProperty(this, "fov", targetFov, _zoomSpeed);
    }
}
