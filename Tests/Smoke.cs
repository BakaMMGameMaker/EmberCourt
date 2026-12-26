using Godot;
using System;
using R3;

public partial class Smoke : Node
{
    Fighter player = null!;
    int frame, changes;
    Vector2 stopped;
    Pose pose = null!;
    bool fell;
    public override void _Ready()
    {
        player = GetNode<Fighter>("Court/Dragon");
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
            switch (++frame)
            {
                case 5:
                    Check(player.IsOnFloor(), "initial floor");
                    Input.ActionPress("right");
                    break;
                case 15:
                    Check(player.Position.X > 700 && player.State.CurrentValue == Motion.Run, "right");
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
                    GetTree().Quit();
                    break;
            }
        }
        catch (Exception e) { GD.PushError(e.Message); GetTree().Quit(1); SetPhysicsProcess(false); }
    }
}


