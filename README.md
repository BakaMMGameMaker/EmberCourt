# 醋意燎原 · 月下演武

03 甩尾接后旋高踢与受击动画。双击 Play.cmd，或用同级 Godot 4.8 .NET 导入 project.godot 后按 F5。使用 .NET 10 SDK，NuGet.Config 指向同级 Godot 自带的 SDK 包目录。首次还原 R3 需要 NuGet 缓存或网络。

A / D 或左右方向键移动，K 或空格跳跃，J 地面甩尾，甩尾期间再按一次 J 接后旋高踢，R 重载。

## 验证

在本目录打开 PowerShell，构建和导入后运行以下命令。Smoke.tscn 用模拟动作检查移动、起跳、落地、边界、节点复用、攻击命中与血量变化。正常输出 31 个 PASS。

~~~powershell
& ..\Godot_v4.8-stable_mono_win64\Godot_v4.8-stable_mono_win64_console.exe --headless --fixed-fps 60 res://Smoke.tscn
~~~

在 Court.tscn 中选中 Dragon → Pose，打开 SpriteFrames 预览 Idle、Run、Rise、Fall。Pose.cs 订阅角色状态并播放同名动画。art/dragon 下的基础动作有六张 640 × 576 的 PNG，统一脚底基准点为 (320, 512)。Run 以每秒 12 帧循环播放 1、2、3、2。art/dragon.png 留作原始图集。尾击的四张 tail 图片为 1080 × 576，脚底基准点为 (540, 512)，额外的宽度用来放伸展的龙尾。
