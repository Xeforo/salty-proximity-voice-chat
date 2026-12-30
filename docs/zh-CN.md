# SaltyProximityVoiceChat · 简体中文

[Languages / Языки](./README.md) · [GitHub](https://github.com/Xeforo/salty-proximity-voice-chat) · AGPL-3.0-only

## 安装

在每个玩家的计算机上安装该模组。使用 Steam 版本的《英灵神殿》并关闭跨平台游戏。没有mod的玩家可以加入，但不能使用语音聊天。

先关闭游戏。在 r2modman 中安装 BepInExPack Valheim 和模组。本地 `*-Thunderstore.zip` 通过 **Settings → Import local mod** 导入，再用 **Start modded** 启动游戏。手动安装时先安装 BepInEx，再将 `SaltyProximityVoiceChat.zip` 解压到游戏或模组配置的根目录。

升级时，先删除旧插件。保留您的配置文件： `BepInEx/config/salty.proximitychat.cfg`

**界面遵循游戏语言。麦克风默认打开。所有声音（包括背景噪音）都会自动发送至 120 米范围内的附近听众。**

## 默认按键

- **F8** — 语音设置
- **F9** — 麦克风静音
- **F10** — 将其他玩家静音
- **V** — 说话 / 切换
- **B** — 全世界喊话 · 按住喊话键，最多 10 秒。

进入世界后按 F8。在“控制 → 按键绑定”中点击当前按键，再按下新键。选择“保存并关闭”。

## 麦克风模式

- **按住说话** — 说话时按住按键。
- **切换** — 按一次可说话，再按一次可停止。
- **语音激活** — 附近有听众时，音量达到阈值即开始发送。
- **常开** — 附近有听众时，麦克风会传送所有声音。

**麦克风 → 输入 / 测试** · 使用箭头选择您的输入设备。用耳机测试麦克风并调整增益。即使静音时，测试也会使用您的麦克风，但声音仍保留在您的计算机上。

自动音量调节可增强安静的语音并限制峰值。如果背景噪音太大，请降低增益。

**F8 → 麦克风 → 麦克风降噪** · 减弱风扇声等持续的背景噪声。默认为 60%，设为 0% 可关闭降噪。

- **Thunderstore** · 5 ms · 0% → 0 ms
- **`SaltyProximityVoiceChat.zip`** · **RNNoise** ☑ 20 ms · ☐ 5 ms · 0% → 0 ms

**F8 → 特殊** · 人声分离（实验性）. 开始录制后，在安静的环境中朗读 6 秒。启用前请先测试。 **录制样本** → **测试麦克风** → **仅保留我的声音**. 声纹仅保存在本机。此功能会增加处理器负载和延迟，其他人的声音仍有可能传出。 `BepInEx/SaltyVoicePrivate/` · **删除声纹**.

- **Thunderstore** · `speaker-v1.bin` · 从 0.9.x 升级后，请重新录制样本。多人同时说话时，滤镜无法分离各自的声音。
- **`SaltyProximityVoiceChat.zip`** · `voice-v1.bin` · VoxLock + CAM++

**仅保留我的声音** → **麦克风降噪** · **验证严格度**: 60%

**F8 → 文字大小** · − / + · 90–120%

**校准阈值** · 对于语音激活，开始校准并保持安静 2.5 秒。如果需要，调整阈值和语音后的延迟。

## 语音与玩家

双方都使用 0.9.6 或更高版本时，死亡后直到复活前，你都可以与自己墓碑附近的玩家交谈。开放麦克风会保持开启。按 F9 可将麦克风静音。

双方设置与服务器限制中，以最短的语音范围为准。声音随着距离而减弱。转动摄像头来改变聆听方向。墙壁、水和房间都会影响声音。

**音频 → 测试 → 使用麦克风进行立体声测试** · 使用立体声耳机。在立体声测试期间，连续说话。方向每两秒改变一次。

**音频 / 玩家** · 可将接收音量调到最高 300%，也可以单独调节每位玩家的音量，最高 200%。如果声音中断，请尝试将缓冲区从 30 毫秒增加到 50 毫秒。

加入同一个世界，保持几米的距离，等待 Steam 连接。轮流发言。打开菜单、输入聊天内容或切换到另一个窗口会停止传输。

## 通话和隐私

**全世界喊话** · 按住喊话键可向同一世界中已连接、安装了模组的玩家发送语音，最多 10 秒。松开即停止。从开始喊话起需等 60 秒才能再次按键。

喊话会把坐标按 8 米为间距取整后发给听众，即使你在地图上隐藏了位置。普通语音数据包不含坐标。麦克风静音时也不能喊话。

语音通过 Steam 在玩家之间直接发送。本地诊断记录时间、级别和距离，无需录制音频。将您的配置保密，因为它包含 Steam 标识符。要禁用日志记录，请设置：

```ini
[Diagnostics]
Enabled = false
```

## 专用服务器（可选，实验性）

在服务器上安装 BepInEx 和同一模组包，即可设置全服规则。启动服务器一次，停止它，编辑配置文件并重新启动它。 `BepInEx/config/salty.proximitychat.cfg`

```ini
[Server]
MaxRadius = 240
AllowShout = true
```

`MaxRadius` 为普通语音设置 3–240 米的范围上限。`AllowShout = false` 会在兼容客户端上禁用发送和接收全世界喊话。

兼容的客户端应用这些规则而不更改其保存的设置。较旧的或修改过的客户端可以忽略它们。服务器规则仅通过模拟连接进行了测试。

## 配置和故障排除

编辑此文件之前退出游戏。以下值是新配置文件的默认值。 `BepInEx/config/salty.proximitychat.cfg`

```ini
[Voice]
Mode = Open
Radius = 120
FullVolumeMeters = 3
Volume = 1
Gain = 4
AutoLevel = true
ThresholdDb = -41
TailMs = 250
BufferMs = 30
Walls = true
WallStrength = 1
Reverb = true
RoomMix = 0.8
```

默认情况下，前 3 米内音量不随距离减弱。实际范围取双方玩家设置和服务器上限中的最小值。在该距离边界处，语音衰减至无声。

麦克风增益默认为 400%。自动音量调节在编码之前起作用，也适用于呼叫。仪表和校准使用自动校正前的水平。

音频缓冲区可设为 10–80 毫秒，步长为 10 毫秒。新设置适用于之后创建的语音源。普通语音源在一秒未收到数据包后移除。

石墙比木墙更能削弱声音。调低墙体衰减可以让语音更清晰。设为 0% 时不检测障碍物。实心障碍物会遮住正在说话的玩家头顶的标记。

室内和地下的反射最强。将反射设置为零不会禁用呼叫的单独回声。在水下，高频会衰减。

距离是根据你的性格来衡量的。如果立体声测试中两侧听起来相同，请检查您的系统或耳机是否启用了单声道音频。

## 本地诊断

使用相同 mod 版本的两名玩家进行测试。等待十秒钟，平静地正常说话，然后比较相同距离处打开的门和关闭的门。请注意任何中断的时间。

正常退出游戏，分别保存每台电脑的整个会话文件夹。日志保留最近五次会话。在此文件夹中查找摘要和事件文件： `BepInEx/SaltyProximityVoiceChatLogs/` → `summary.txt`, `events-*.csv`

如果该文件夹丢失，请检查以下日志是否存在加载错误。该日志可能包含个人数据。 `BepInEx/LogOutput.log`

要比较同一测试中的两个会话，请使用 Python 3.9 或更高版本在源目录中运行此命令。将最后两个参数替换为会话文件夹。

```sh
python3 analyze.py SESSION_A SESSION_B
```

数据包编号每 65536 帧重复一次。间隙可能是由过滤或距离变化引起的。 Steam 报告往返时间。测量在 Unity 混音器处结束，无法确定从麦克风到耳机的确切延迟。

## 从源代码构建

在 Linux 上，安装以下工具并使用以下命令。如果您的游戏和配置文件使用不同的路径，请设置两个环境变量。测试使用模拟数据。

.NET SDK 8 · Python 3.9+ · curl · unzip

`MANAGED` → `Valheim/valheim_Data/Managed` · `BEPINEX_CORE` → `BepInEx/core`

**Thunderstore**

```sh
./build.sh --thunderstore
dotnet run --project tests/Smoke.csproj -c Release -p:Thunderstore=true
```

**Thunderstore + `SaltyProximityVoiceChat.zip`** · + Zig 0.13.0 · tar

```sh
./build.sh
dotnet run --project tests/Smoke.csproj -c Release
```
