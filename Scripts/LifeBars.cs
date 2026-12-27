using Godot;
using R3;

public partial class LifeBars : Node2D
{
    readonly SystemFont font = new() { FontNames = ["Microsoft YaHei UI", "Microsoft YaHei"], FontWeight = 650 };
    sealed class BarState
    {
        public int Hp;
        public float Trail;
        public Tween? Drain;
    }

    readonly BarState p1 = new(), p2 = new();
    internal float P1Trail => p1.Trail;
    internal float P2Trail => p2.Trail;

    public override void _Ready()
    {
        Bind(GetNode<Fighter>("../Dragon"), p1);
        Bind(GetNode<Fighter>("../P2"), p2);
    }

    void Bind(Fighter fighter, BarState bar)
    {
        bar.Trail = bar.Hp = fighter.Hp.CurrentValue;
        fighter.Hp.Pairwise().Subscribe(pair =>
        {
            bar.Hp = pair.Current;
            bar.Drain?.Kill();
            QueueRedraw();
            if (pair.Current >= pair.Previous)
            {
                bar.Trail = pair.Current;
                bar.Drain = null;
                return;
            }

            // 连击时从残影当前位置继续，保留还没追完的部分。
            bar.Drain = CreateTween();
            bar.Drain.TweenInterval(.18);
            bar.Drain.TweenMethod(Callable.From<float>(v =>
            {
                bar.Trail = v;
                QueueRedraw();
            }), bar.Trail, (float)pair.Current, .3);
        }).AddTo(this);
    }

    public override void _Draw()
    {
        Bar(36, 1, p1.Hp, p1.Trail, new Color("77ece9"));
        Bar(1244, -1, p2.Hp, p2.Trail, new Color("ff89ae"));
        Caption(40, "P1   白龙姬");
        Caption(1120, "龙娘木桩   P2");
        Caption(417, $"{p1.Hp} / {Fighter.MaxHp}");
        Caption(786, $"{p2.Hp} / {Fighter.MaxHp}");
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
