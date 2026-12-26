using Godot;
using R3;

public enum Motion { Idle, Run, Rise, Fall }

public partial class Fighter : CharacterBody2D
{
    [Export] public float Speed { get; set; } = 430;
    [Export] public float Gravity { get; set; } = 1950;
    [Export] public float JumpSpeed { get; set; } = 850;

    readonly ReactiveProperty<Motion> motion = new(Motion.Idle);
    public ReadOnlyReactiveProperty<Motion> State => motion;
    int jumpBuffer;

    public override void _PhysicsProcess(double delta)
    {
        float axis = Input.GetAxis("left", "right");

        if (Input.IsActionJustPressed("jump")) jumpBuffer = 6;

        float y = Velocity.Y + Gravity * (float)delta;
        if (IsOnFloor() && jumpBuffer > 0)
        {
            y = -JumpSpeed;
            jumpBuffer = 0;
        }
        if (jumpBuffer > 0) jumpBuffer--;
        Velocity = new Vector2(axis * Speed, y);
        MoveAndSlide();
        Position = Position with { X = Mathf.Clamp(Position.X, 148, 1132) };

        if (IsOnFloor())
            motion.Value = axis == 0 ? Motion.Idle : Motion.Run;
        else
            motion.Value = Velocity.Y < 0 ? Motion.Rise : Motion.Fall;
    }
}

