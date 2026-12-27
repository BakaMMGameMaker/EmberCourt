using Godot;
using R3;

public enum Motion { Idle, Run, Rise, Fall, Tail }

public partial class Fighter : CharacterBody2D
{
    [Export] public float Speed { get; set; } = 430;
    [Export] public float Gravity { get; set; } = 1950;
    [Export] public float JumpSpeed { get; set; } = 850;

    readonly ReactiveProperty<Motion> motion = new(Motion.Idle);
    public ReadOnlyReactiveProperty<Motion> State => motion;
    [Export] public bool IsDummy { get; set; }
    public const int MaxHp = 100;
    readonly ReactiveProperty<int> hp = new(MaxHp);
    public ReadOnlyReactiveProperty<int> Hp => hp;
    public int Facing { get; private set; } = 1;

    int jumpBuffer;
    int attackFrame;
    int refillFrames;
    readonly RectangleShape2D tail = new() { Size = new Vector2(210, 44) };

    public override void _PhysicsProcess(double delta)
    {
        if (IsDummy)
        {
            if (refillFrames > 0 && --refillFrames == 0)
                hp.Value = MaxHp;
            return;
        }

        if (attackFrame > 0)
        {
            AdvanceTail();
            return;
        }

        float axis = Input.GetAxis("left", "right");
        if (axis != 0) Facing = Mathf.Sign(axis);
        if (IsOnFloor() && Input.IsActionJustPressed("attack"))
        {
            jumpBuffer = 0;
            Velocity = Vector2.Zero;
            motion.Value = Motion.Tail;
            AdvanceTail();
            return;
        }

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

    // 60 Hz 下前 8 帧蓄力，第 9 帧只判定一次，第 28 帧收招。
    void AdvanceTail()
    {
        attackFrame++;
        if (attackFrame == 9)
        {
            Vector2 center = GlobalPosition + new Vector2(Facing * 105, -103);
            var query = new PhysicsShapeQueryParameters2D
            {
                Shape = tail,
                Transform = new Transform2D(0, center),
                CollisionMask = 2 // 木桩所在的物理层
            };
            foreach (var hit in GetWorld2D().DirectSpaceState.IntersectShape(query))
            {
                if (hit["collider"].AsGodotObject() is Fighter target)
                    target.TakeHit();
            }
        }
        if (attackFrame == 28)
        {
            attackFrame = 0;
            motion.Value = Motion.Idle;
        }
    }

    void TakeHit()
    {
        if (hp.Value == 0) return;
        hp.Value = Mathf.Max(0, hp.Value - 20);
        if (hp.Value == 0 && IsDummy) refillFrames = 90;
    }
}
