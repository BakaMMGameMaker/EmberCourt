# 醋意燎原 · 月下演武

02 单段尾击与血条实验。双击 Play.cmd，或用同级 Godot 4.8 .NET 导入 project.godot 后按 F5。使用 .NET 10 SDK，NuGet.Config 指向同级 Godot 自带的 SDK 包目录。首次还原 R3 需要 NuGet 缓存或网络。

A / D 或左右方向键移动，K 或空格跳跃，J 地面尾击，R 重载。

## 沿着一次跳跃读代码

1. project.godot 将 K 和空格映射到 jump，并自动加载 FrameProviderDispatcher。这里仅手动注册运行时调度器，无需额外启用编辑器插件。
2. Scripts/Fighter.cs 由 Godot 调用 _PhysicsProcess。跳跃输入保留 6 个物理帧，脚下有地面才起跳。选中 Court.tscn 的 Dragon 可以调 Speed、Gravity 和 JumpSpeed。
3. MoveAndSlide 后，用 IsOnFloor() 选择地面或空中的判断逻辑。地面看左右输入，空中看垂直速度。ReactiveProperty 只在动作值变化时通知已有订阅者。
4. Scripts/Pose.cs 在 _EnterTree 订阅角色状态，立即播放当前动作。AddTo(this) 在 TreeExited 释放订阅。Scripts/Court.cs 用 _Process 更新飘花和影子。
5. R3 核心包版本为 1.3.1。适配层来自 Cysharp/R3 的 a8d5fb3。保留了自动加载的帧调度器供以后使用，当前移动逻辑不依赖它。

## 沿着一次尾击读代码

1. 开局直接按 J。Scripts/Fighter.cs 在地面进入 Motion.Tail，锁定朝向。每次按键仅出一招，60 Hz 下共 28 帧，前 8 帧蓄力，第 9 帧向前查询 210 × 44 像素的矩形，只检测第 2 物理层的木桩。Court.tscn 的 Tail 动画时长按 8、6、6、8 帧配置。
2. TakeHit 扣除 20 HP。木桩不反击，打空血量后约 1.5 秒自动恢复。R 可立即重置。
3. Scripts/LifeBars.cs 订阅只读 Hp，首次订阅就拿到当前值。Scripts/Pose.cs 用 Skip(1) 跳过初始血量，掉血时闪白并后仰。两处订阅都随节点离树释放。

## 验证

在本目录打开 PowerShell，构建和导入后运行以下命令。Smoke.tscn 用模拟动作检查移动、起跳、落地、边界、节点复用、攻击命中与血量变化。正常输出 17 个 PASS。

~~~powershell
& ..\Godot_v4.8-stable_mono_win64\Godot_v4.8-stable_mono_win64_console.exe --headless --fixed-fps 60 res://Smoke.tscn
~~~

在 Court.tscn 中选中 Dragon → Pose，打开 SpriteFrames 预览 Idle、Run、Rise、Fall。Pose.cs 订阅角色状态并播放同名动画。art/dragon 下有六张 640 × 576 的 PNG，统一脚底基准点为 (320, 512)。Run 以每秒 12 帧循环播放 1、2、3、2。art/dragon.png 留作原始图集。尾击的四张 tail 图片为 1080 × 576，脚底基准点为 (540, 512)，额外的宽度用来放伸展的龙尾。
