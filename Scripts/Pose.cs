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
        fighter.Hp.Skip(1).Subscribe(ReactToHit).AddTo(this);
    }

    void ReactToHit(int hp)
    {
        if (hp == Fighter.MaxHp)
        {
            SelfModulate = Colors.White;
            return;
        }
        SelfModulate = new Color(2, 1.6f, 1.3f);
        var recoil = CreateTween().SetParallel();
        recoil.TweenProperty(this, "self_modulate", new Color(1, 1, 1, hp == 0 ? .35f : 1f), .18);
        Rotation = FlipH ? .16f : -.16f;
        recoil.TweenProperty(this, "rotation", 0f, .25).SetTrans(Tween.TransitionType.Back).SetEase(Tween.EaseType.Out);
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
        if (!fighter.IsDummy) FlipH = fighter.Facing < 0;

        if (fighter.State.CurrentValue == Motion.Idle)
        {
            idleTime += (float)delta;
            Position = Vector2.Up * (1 - Mathf.Cos(idleTime * 3.3f));
        }
    }
}
