using Godot;
using System;
using R3;

public partial class Smoke : Node
{
    Fighter player = null!;
    Fighter p2 = null!;
    int frame, changes, hpChanges;
    LifeBars bars = null!;
    Pose p2Pose = null!;
    Vector2 stopped;
    Pose pose = null!;
    bool fell;
    public override void _Ready()
    {
        player = GetNode<Fighter>("Court/Dragon");
        p2 = GetNode<Fighter>("Court/P2");
        bars = GetNode<LifeBars>("Court/LifeBars");
        p2Pose = p2.GetNode<Pose>("Pose");
        p2.Hp.Skip(1).Subscribe(_ => hpChanges++).AddTo(this);
        pose = player.GetNode<Pose>("Pose");
        player.State.Skip(1).Subscribe(_ => changes++).AddTo(this);
        ProcessPhysicsPriority = 10;
    }

    static void Check(bool ok, string what)
    {
        if (!ok) throw new Exception(what);
        GD.Print("PASS ", what);
    }

    public override void _PhysicsProcess(double delta)
    {
        try
        {
            if (player.IsInsideTree() && pose.Animation.ToString() != player.State.CurrentValue.ToString())
                throw new Exception("Animation out of sync");
            if (player.State.CurrentValue == Motion.Fall) fell = true;
            if (frame > 5 && (p2.Position.X != 745 || p2.Facing != -1 || !p2Pose.FlipH ||
                p2.State.CurrentValue is not (Motion.Idle or Motion.Hurt) || p2Pose.Rotation != 0 || p2Pose.SelfModulate != Colors.White))
                throw new Exception("P2 moved, turned or used input");
            switch (++frame)
            {
                case 5:
                    Check(player.IsOnFloor(), "initial floor");
                    Input.ActionPress("right");
                    break;
                case 15:
                    Check(player.Position.X > 600 && player.State.CurrentValue == Motion.Run, "right");
                    Check(changes == 1, "running emits only once");
                    Input.ActionRelease("right");
                    Input.ActionPress("jump");
                    break;
                case 17:
                    Input.ActionRelease("jump");
                    Check(player.State.CurrentValue == Motion.Rise,"rise");
                    break;
                case 29: Input.ActionPress("jump"); break;
                case 31: Input.ActionRelease("jump"); break;
                case 43:
                    Check(player.Velocity.Y > 0 && player.Position.Y < 470,"no double jump");
                    break;
                case 75:
                    Check(fell && player.IsOnFloor() && player.State.CurrentValue == Motion.Idle, "land");
                    Input.ActionPress("left");
                    break;
                case 165:
                    Check(player.Position.X == 148, "left boundary");
                    Input.ActionRelease("left");
                    stopped = player.Position;
                    Input.ActionPress("right");
                    player.GetParent().RemoveChild(player);
                    break;
                case 171:
                    Check(stopped == player.Position, "no movement outside tree");
                    GetNode("Court").AddChild(player);
                    break;
                case 176:
                    Input.ActionRelease("right");
                    Check(Mathf.IsEqualApprox(player.Position.X, stopped.X + 5 * player.Speed * (float)delta), "five physics steps after reentry");
                    Check(pose.SpriteFrames.GetFrameCount("Run") == 4 && fell, "motion animations synchronized");
                    Input.ActionPress("attack");
                    break;
                case 210:
                    Check(p2.Hp.CurrentValue == 100, "out of range misses");
                    Input.ActionRelease("attack");
                    player.Position = new Vector2(535, 626);
                    break;
                case 215:
                    Input.ActionPress("attack");
                    break;
                case 223:
                    Check(p2.Hp.CurrentValue == 100 && pose.Animation == "Tail", "eight startup frames");
                    break;
                case 224:
                    Check(p2.Hp.CurrentValue == 80 && hpChanges == 1, "single hit on frame nine");
                    break;
                case 230:
                    Check(bars.P2Trail == 100 && player.Hp.CurrentValue == 100, "delayed trail and no self-hit");
                    break;
                case 270:
                    Check(bars.P2Trail == 80, "trail caught up");
                    Check(p2.Hp.CurrentValue == 80 && player.State.CurrentValue == Motion.Idle, "held attack does not repeat");
                    Input.ActionRelease("attack");
                    Input.ActionPress("left");
                    break;
                case 272:
                    Input.ActionRelease("left");
                    Input.ActionPress("attack");
                    break;
                case 301:
                    Check(p2.Hp.CurrentValue == 80, "facing away misses");
                    Input.ActionRelease("attack");
                    player.Position = new Vector2(930, 626);
                    break;
                case 305: case 335: case 365: case 395:
                    Input.ActionPress("attack");
                    break;
                case 307: case 337: case 367: case 397:
                    Input.ActionRelease("attack");
                    break;
                case 410:
                    for (int i = 0; i < 5; i++) player.TakeHit();
                    Check(player.Hp.CurrentValue == 0 && bars.P1Trail == 100, "P1 damage trail");
                    Check(p2.Hp.CurrentValue == 0 && hpChanges == 5, "left attacks and zero HP");
                    break;
                case 499:
                    Check(player.Hp.CurrentValue == 0 && bars.P1Trail == 0, "P1 waits for refill");
                    break;
                case 500:
                    Check(bars.P1Trail == 100 && bars.P2Trail == 100, "refill snaps both trails");
                    Check(p2.Hp.CurrentValue == 100 && hpChanges == 6 && player.Hp.CurrentValue == 100, "p2 refill");
                    GetNode<Court>("Court").IsTraining = false;
                    for (int i = 0; i < 5; i++) p2.TakeHit();
                    break;
                case 600:
                    Check(p2.Hp.CurrentValue == 0, "no refill outside training");
                    p2.Refill();
                    player.Position = new Vector2(535, 626);
                    Input.ActionPress("right");
                    break;
                case 601:
                    Input.ActionRelease("right");
                    player.Position = new Vector2(535, 626);
                    Input.ActionPress("attack");
                    break;
                case 604: Input.ActionRelease("attack"); break;
                case 607: Input.ActionPress("attack"); break;
                case 610:
                    Check(p2.Hp.CurrentValue == 80 && p2Pose.Animation == "Hurt", "tail starts hurt");
                    break;
                case 619:
                    Check(pose.Animation == "Kick" && Mathf.IsEqualApprox(player.Position.X, 575), "front foot pivot");
                    break;
                case 624:
                    Check(p2.Hp.CurrentValue == 80, "kick startup");
                    break;
                case 625:
                    Check(p2.Hp.CurrentValue == 50 && p2Pose.Animation == "Hurt" && p2Pose.Frame == 0, "kick restarts hurt");
                    break;
                case 650:
                    Check(p2.Hp.CurrentValue == 50 && p2Pose.Animation == "Idle" && pose.Animation == "Idle", "combo ends and hurt recovers");
                    Input.ActionRelease("attack");
                    player.Position = new Vector2(955, 626);
                    Input.ActionPress("left");
                    break;
                case 651:
                    Input.ActionRelease("left");
                    player.Position = new Vector2(955, 626);
                    Input.ActionPress("attack");
                    break;
                case 654: Input.ActionRelease("attack"); break;
                case 663: Input.ActionPress("attack"); break;
                case 675:
                    Check(p2.Hp.CurrentValue == 0 && player.Position.X == 915, "mirrored combo");
                    Input.ActionRelease("attack");
                    break;
                case 700:
                    Input.ActionPress("attack");
                    break;
                case 703: Input.ActionRelease("attack"); break;
                case 705: Input.ActionPress("attack"); break;
                case 707:
                    player.TakeHit();
                    Input.ActionRelease("attack");
                    Check(pose.Animation == "Hurt", "P1 hurt interrupts tail");
                    break;
                case 728:
                    Check(pose.Animation == "Idle" && player.Position.X == 915, "hurt clears buffered kick");
                    GetTree().Quit();
                    break;
            }
        }
        catch (Exception e) { GD.PushError(e.Message); GetTree().Quit(1); SetPhysicsProcess(false); }
    }
}
