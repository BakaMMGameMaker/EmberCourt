using Godot;
using R3;

public partial class Court : Node2D
{
    Fighter hero = null!;
    Node2D hud = null!, shadow = null!;
    readonly SystemFont font = new() { FontNames = ["Microsoft YaHei UI","Microsoft YaHei","Noto Sans CJK SC"], FontWeight = 600 };
    readonly SystemFont title = new() { FontNames = ["KaiTi","STKaiti","Microsoft YaHei"], FontWeight = 700 };
    static readonly Color Gold = new("ffe1aa");
    [Export] public bool IsTraining { get; set; }
    float time;

    public override void _Ready()
    {
        hero = GetNode<Fighter>("Dragon");
        hud = GetNode<Node2D>("Hud");
        shadow = GetNode<Node2D>("Shadow");
        hud.Draw += Paint;
        WatchHealth(hero);
        WatchHealth(GetNode<Fighter>("P2"));
        DrawShadow(shadow);
        DrawShadow(GetNode<Node2D>("P2Shadow"));
    }

    void WatchHealth(Fighter fighter)
    {
        fighter.Hp.Where(hp => IsTraining && hp == 0)
            .DelayFrame(90, GodotFrameProvider.PhysicsProcess)
            .Subscribe(_ =>
            {
                if (IsTraining && fighter.Hp.CurrentValue == 0) fighter.Refill();
            }).AddTo(this);
    }

    static void DrawShadow(Node2D shadow)
    {
        shadow.Draw += () => {
            shadow.DrawSetTransform(Vector2.Zero,0,new Vector2(1,.16f));
            for (int i=1; i<=10; i++)
                shadow.DrawCircle(Vector2.Zero, 25+i*5, new Color(.07f,.02f,.2f,.095f),true,-1,true);
        };
    }

    public override void _Process(double delta)
    {
        time += (float)delta;
        shadow.Position = shadow.Position with { X = hero.Position.X };
        shadow.Scale = Vector2.One * Mathf.Clamp(1-(626-hero.Position.Y)/360, .45f,1);
        hud.QueueRedraw();
    }

    public override void _UnhandledKeyInput(InputEvent e)
    {
        if (e is not InputEventKey { Pressed:true, Echo:false } key) return;
        if (key.Keycode == Key.R) GetTree().ReloadCurrentScene();
    }

    void Write(string s, float x, float y, int size, Color color, bool heading=false)
    {
        Font f = heading ? title : font;
        Vector2 p = new(x,y);
        hud.DrawStringOutline(f,p,s,HorizontalAlignment.Left,-1,size,5,new Color("211536bb"));
        hud.DrawString(f,p,s,HorizontalAlignment.Left,-1,size,color);
    }

    void Paint()
    {
        // 飘花只依赖渲染时间，和人物的碰撞、跳跃完全独立。
        for (int i=0; i<32; i++)
        {
            float t = time + i*37;
            Vector2 p = new((t*34+60*Mathf.Sin(t)+120)%1320-20, t*(24+i%5*5)%750-15);
            hud.DrawSetTransform(p,t*1.8f,new Vector2(1,.45f+.23f*Mathf.Sin(t*3)));
            hud.DrawCircle(Vector2.Zero,3+i%4,new Color(1,.67f,.84f,.7f),true,-1,true);
        }
        hud.DrawSetTransform(Vector2.Zero);
        Write("醋意燎原",568,55,36,Gold,true);
        Write("月下演武",604,84,17,Colors.White);
        Write("A   D    移动      /      J × 2    甩尾接高踢      /      K   或   空格    跳跃      /      R    重置",307,692,18,Gold);
    }
}
