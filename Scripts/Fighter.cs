using Godot;
using R3;

public enum Motion { Idle, Run, Rise, Fall, Tail, Kick, Hurt }

public partial class Fighter : CharacterBody2D
{
    [Export] public float Speed { get; set; } = 430;
    [Export] public float Gravity { get; set; } = 1950;
    [Export] public float JumpSpeed { get; set; } = 850;

    readonly ReactiveProperty<Motion> motion = new(Motion.Idle);
    public ReadOnlyReactiveProperty<Motion> State => motion;
    [Export] public bool InputEnabled { get; set; } = true;
    [Export] public bool StartFacingLeft { get; set; }
    public const int MaxHp = 100;
    readonly ReactiveProperty<int> hp = new(MaxHp);
    public ReadOnlyReactiveProperty<int> Hp => hp;
    public int Facing { get; private set; } = 1;

    int jumpBuffer;
    int attackFrame;
    int hurtFrames;
    bool kickQueued;
    readonly RectangleShape2D kick = new() { Size = new Vector2(150, 48) };
    readonly RectangleShape2D tail = new() { Size = new Vector2(210, 44) };

    public override void _Ready() => Facing = StartFacingLeft ? -1 : 1;

    public override void _PhysicsProcess(double delta)
    {
        if (hurtFrames > 0)
        {
            Velocity = new Vector2(0, Velocity.Y + Gravity * (float)delta);
            MoveAndSlide();
            if (--hurtFrames == 0)
                motion.Value = IsOnFloor() ? Motion.Idle : Velocity.Y < 0 ? Motion.Rise : Motion.Fall;
            return;
        }

        if (attackFrame > 0)
        {
            AdvanceAttack();
            return;
        }

        float axis = InputEnabled ? Input.GetAxis("left", "right") : 0;
        if (axis != 0) Facing = Mathf.Sign(axis);
        if (InputEnabled && IsOnFloor() && Input.IsActionJustPressed("attack"))
        {
            jumpBuffer = 0;
            Velocity = Vector2.Zero;
            motion.Value = Motion.Tail;
            AdvanceAttack();
            return;
        }

        if (InputEnabled && Input.IsActionJustPressed("jump")) jumpBuffer = 6;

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

    void AdvanceAttack()
    {
        attackFrame++;
        if (motion.Value == Motion.Tail)
        {
            if (attackFrame > 1 && InputEnabled && Input.IsActionJustPressed("attack"))
                kickQueued = true;
            if (attackFrame == 9) Strike(tail, 103, 20);

            // 甩尾第三张图的前脚在原点前约 40 像素，换支点时不能穿过对手。
            if (kickQueued && attackFrame >= 18)
            {
                kickQueued = false;
                float pivot = Mathf.Clamp(Position.X + Facing * 40, 148, 1132);
                MoveAndCollide(new Vector2(pivot - Position.X, 0));
                motion.Value = Motion.Kick;
                attackFrame = 1;
                return;
            }
            if (attackFrame < 28) return;
        }
        else
        {
            if (attackFrame == 7) Strike(kick, 137, 30);
            if (attackFrame < 24) return;
        }
        attackFrame = 0;
        motion.Value = Motion.Idle;
    }

    void Strike(RectangleShape2D shape, float height, int damage)
    {
        Vector2 center = GlobalPosition + new Vector2(Facing * shape.Size.X / 2, -height);
        var query = new PhysicsShapeQueryParameters2D
        {
            Shape = shape,
            Transform = new Transform2D(0, center),
            CollisionMask = 2,
            Exclude = [GetRid()]
        };
        foreach (var hit in GetWorld2D().DirectSpaceState.IntersectShape(query))
            if (hit["collider"].AsGodotObject() is Fighter target)
                target.TakeHit(damage);
    }

    internal void TakeHit(int damage = 20)
    {
        if (hp.Value == 0 || damage <= 0) return;
        hp.Value = Mathf.Max(0, hp.Value - damage);
        attackFrame = jumpBuffer = 0;
        kickQueued = false;
        hurtFrames = 16;
        if (motion.Value == Motion.Hurt) motion.ForceNotify();
        else motion.Value = Motion.Hurt;
    }

    internal void Refill() => hp.Value = MaxHp;
}
