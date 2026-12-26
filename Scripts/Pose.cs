using Godot;
using R3;

public partial class Pose : AnimatedSprite2D
{
    Fighter fighter = null!;
    float idleTime;

    public override void _EnterTree()
    {
        fighter = GetParent<Fighter>();
        fighter.State.Subscribe(PlayMotion).AddTo(this);
    }

    void PlayMotion(Motion motion)
    {
        // 动画名和枚举同名。帧顺序和速度都在编辑器的 SpriteFrames 里。
        Play(motion.ToString());
        idleTime = 0;
        Position = Vector2.Zero;
    }

    public override void _Process(double delta)
    {
        // 停下后保留最后的朝向。
        if (fighter.Velocity.X != 0)
            FlipH = fighter.Velocity.X < 0;

        if (fighter.State.CurrentValue == Motion.Idle)
        {
            idleTime += (float)delta;
            Position = Vector2.Up * (1 - Mathf.Cos(idleTime * 3.3f));
        }
    }
}
