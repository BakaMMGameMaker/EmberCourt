using Godot;
using R3;

public partial class LifeBars : Node2D
{
    readonly SystemFont font = new() { FontNames = ["Microsoft YaHei UI", "Microsoft YaHei"], FontWeight = 650 };
    int p1, p2;
    float trail = Fighter.MaxHp;
    Tween? drain;

    public override void _Ready()
    {
        GetNode<Fighter>("../Dragon").Hp.Subscribe(value =>
        {
            p1 = value;
            QueueRedraw();
        }).AddTo(this);

        GetNode<Fighter>("../Dummy").Hp.Subscribe(value =>
        {
            p2 = value;
            QueueRedraw();
            drain?.Kill();
            if (value == Fighter.MaxHp)
            {
                trail = value;
                return;
            }
            // 红色残影稍晚追上真实血量。
            drain = CreateTween();
            drain.TweenInterval(.18);
            drain.TweenMethod(Callable.From<float>(v => { trail = v; QueueRedraw(); }), trail, (float)value, .3);
        }).AddTo(this);
    }

    public override void _Draw()
    {
        Bar(36, 1, p1, p1, new Color("77ece9"));
        Bar(1244, -1, p2, trail, new Color("ff89ae"));
        Caption(40, "P1   白龙姬");
        Caption(1120, "龙娘木桩   P2");
        Caption(417, $"{p1} / {Fighter.MaxHp}");
        Caption(786, $"{p2} / {Fighter.MaxHp}");
    }

    void Caption(int x, string text)
    {
        Vector2 pos = new(x, 43);
        DrawStringOutline(font, pos, text, HorizontalAlignment.Left, -1, 20, 6, new Color("1c1030"));
        DrawString(font, pos, text, HorizontalAlignment.Left, -1, 20, Colors.White);
    }

    void Bar(int x, int direction, int value, float previous, Color tint)
    {
        DrawSetTransform(new Vector2(x,55), 0, new Vector2(direction,1));
        DrawColoredPolygon([new(-6,-4),new(484,-4),new(462,24),new(-6,24)], new Color("ffdda5"));
        DrawColoredPolygon([new(-4,-2),new(480,-2),new(461,22),new(-4,22)], new Color("221734"));
        DrawRect(new Rect2(0,2,previous * 460f / Fighter.MaxHp,16),new Color("cf4059"));
        DrawRect(new Rect2(0,2,value * 460f / Fighter.MaxHp,16),tint);
        DrawRect(new Rect2(0,2,value * 460f / Fighter.MaxHp,4),new Color(1,1,1,.48f));
        for (int i=1;i<5;i++)
            DrawRect(new Rect2(i*92,2,2,16), new Color("29153588"));
        DrawSetTransform(Vector2.Zero);
    }
}
