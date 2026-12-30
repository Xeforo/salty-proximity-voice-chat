# SaltyProximityVoiceChat · 繁體中文

[Languages / Языки](./README.md) · [GitHub](https://github.com/Xeforo/salty-proximity-voice-chat) · AGPL-3.0-only

## 安裝

在每個玩家的電腦上安裝該模組。使用 Steam 版本的《英靈神殿》並關閉跨平台遊戲。沒有mod的玩家可以加入，但不能使用語音聊天。

請先關閉遊戲。在 r2modman 安裝 BepInExPack Valheim 和模組。本機的 `*-Thunderstore.zip` 請透過 **Settings → Import local mod** 匯入，再按 **Start modded** 啟動遊戲。手動安裝時先安裝 BepInEx，再將 `SaltyProximityVoiceChat.zip` 解壓縮到遊戲或模組設定檔的根目錄。

升級時，先刪除舊插件。保留您的設定檔： `BepInEx/config/salty.proximitychat.cfg`

**介面遵循遊戲語言。麥克風預設開啟。所有聲音（包括背景噪音）都會自動發送至 120 公尺範圍內的附近聽眾。**

## 預設按鍵

- **F8** — 語音設定
- **F9** — 麥克風靜音
- **F10** — 將其他玩家靜音
- **V** — 說話／切換
- **B** — 全世界喊話 · 按住喊話鍵，最多 10 秒。

進入世界後按 F8。在「控制 → 按鍵設定」中點擊目前按鍵，再按下新鍵。選擇「儲存並關閉」。

## 麥克風模式

- **按住說話** — 說話時按住按鍵。
- **切換** — 按一次可說話，再按一次可停止。
- **語音啟用** — 附近有聽眾時，音量達到閾值即開始傳送。
- **常開** — 附近有聽眾時，麥克風會傳送所有聲音。

**麥克風 → 輸入 / 測試** · 使用箭頭選擇您的輸入裝置。用耳機測試麥克風並調整增益。即使靜音時，測試也會使用您的麥克風，但聲音仍保留在您的電腦上。

自動音量調整可增強安靜的語音並限制尖峰。如果背景噪音太大，請降低增益。

**F8 → 麥克風 → 麥克風降噪** · 減弱風扇聲等持續的背景噪音。預設為 60%，設為 0% 即可關閉降噪。

- **Thunderstore** · 5 ms · 0% → 0 ms
- **`SaltyProximityVoiceChat.zip`** · **RNNoise** ☑ 20 ms · ☐ 5 ms · 0% → 0 ms

**F8 → 特殊** · 人聲分離（實驗性）. 開始錄音後，在安靜的環境中朗讀 6 秒。啟用前請先測試。 **錄製樣本** → **測試麥克風** → **只保留我的聲音**. 聲紋只儲存在本機。此功能會增加處理器負載和延遲，其他人的聲音仍有可能傳出。 `BepInEx/SaltyVoicePrivate/` · **刪除聲紋**.

- **Thunderstore** · `speaker-v1.bin` · 從 0.9.x 升級後，請重新錄製樣本。多人同時說話時，濾波器無法分離各自的聲音。
- **`SaltyProximityVoiceChat.zip`** · `voice-v1.bin` · VoxLock + CAM++

**只保留我的聲音** → **麥克風降噪** · **驗證嚴格度**: 60%

**F8 → 文字大小** · − / + · 90–120%

**校準閾值** · 對於語音激活，開始校準並保持安靜 2.5 秒。如果需要，調整閾值和語音後的延遲。

## 語音與玩家

雙方都使用 0.9.6 或更新版本時，死亡後直到重生前，你都可以與自己墓碑附近的玩家交談。開放式麥克風會保持開啟。按 F9 可將麥克風靜音。

雙方設定與伺服器限制中，以最短的語音範圍為準。聲音隨著距離而減弱。轉動攝影機改變聆聽方向。牆壁、水和房間都會影響聲音。

**音訊 → 測試 → 使用麥克風進行立體聲測試** · 使用立體聲耳機。在立體聲測試期間，連續說話。方向每兩秒改變一次。

**音訊 / 玩家** · 可將接收音量調到最高 300%，也可以個別調整每位玩家的音量，最高 200%。如果聲音中斷，請嘗試將緩衝區從 30 毫秒增加到 50 毫秒。

加入同一個世界，保持幾公尺的距離，等待 Steam 連線。輪流發言。開啟選單、輸入聊天內容或切換到另一個視窗會停止傳輸。

## 喊話和隱私

**全世界喊話** · 按住喊話鍵即可向同一世界中已連線且安裝模組的玩家傳送語音，最長 10 秒。放開即停止。從開始喊話起需等 60 秒才能再次按鍵。

喊話時會將座標以 8 公尺為間距取整後傳給聽眾，即使你在地圖上隱藏了位置。一般語音封包不含座標。麥克風靜音時也無法喊話。

語音透過 Steam 在玩家之間直接發送。本地診斷記錄時間、等級和距離，無需錄製音訊。將您的配置保密，因為它包含 Steam 標識符。若要停用診斷記錄，請設定：

```ini
[Diagnostics]
Enabled = false
```

## 專用伺服器（可選，實驗性）

在伺服器上安裝 BepInEx 和相同的模組套件，即可設定全伺服器規則。啟動伺服器一次，停止它，編輯設定檔並重新啟動它。 `BepInEx/config/salty.proximitychat.cfg`

```ini
[Server]
MaxRadius = 240
AllowShout = true
```

`MaxRadius` 為一般語音設定 3–240 公尺的範圍上限。`AllowShout = false` 會在相容的用戶端停用全世界喊話的傳送和接收。

相容的用戶端會套用規則，保留原本儲存的設定。舊版或修改過的用戶端可能不遵守。伺服器規則目前只用模擬連線測試過。

## 設定與疑難排解

編輯此檔案之前退出遊戲。以下值是新設定檔的預設值。 `BepInEx/config/salty.proximitychat.cfg`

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

預設情況下，前 3 公尺內音量不隨距離降低。實際範圍取雙方玩家設定與伺服器上限的最小值。到達該距離時，語音會淡出至無聲。

麥克風增益預設為 400%。自動音量調整在編碼之前起作用，也適用於喊話。儀表和校準使用自動校正前的水平。

音訊緩衝區可設為 10–80 毫秒，間隔為 10 毫秒。新設定適用於之後建立的語音來源。一般語音來源若一秒未收到封包，就會移除。

石牆比木牆更能削弱聲音。降低牆體衰減可讓語音更清楚。設為 0% 時不偵測障礙物。實心障礙物會遮住正在說話的玩家頭上的標記。

室內和地下的反射最強。將反射設為零不會停用呼叫的單獨迴聲。在水下，高頻會衰減。

距離是根據你的個性來衡量的。如果立體聲測試中兩側聽起來相同，請檢查您的系統或耳機是否啟用了單聲道音訊。

## 本地診斷

使用相同 mod 版本的兩位玩家進行測試。等待十秒鐘，平靜地正常說話，然後比較相同距離處打開的門和關閉的門。請注意任何中斷的時間。

正常退出遊戲並保存每台電腦上的整個會話資料夾。保留最後五個會話。在此資料夾中尋找摘要和事件檔案： `BepInEx/SaltyProximityVoiceChatLogs/` → `summary.txt`, `events-*.csv`

如果該資料夾遺失，請檢查以下日誌是否有載入錯誤。該日誌可能包含個人資料。 `BepInEx/LogOutput.log`

若要比較同一測試中的兩個會話，請使用 Python 3.9 或更高版本在來源目錄中執行此命令。將最後兩個參數替換為會話資料夾。

```sh
python3 analyze.py SESSION_A SESSION_B
```

資料包編號每 65536 幀重複一次。間隙可能是由過濾或距離變化引起的。 Steam 回報往返時間。測量在 Unity 混音器處結束，無法確定從麥克風到耳機的確切延遲。

## 從原始碼建置

在 Linux 上，安裝以下工具並使用以下命令。如果您的遊戲和設定檔使用不同的路徑，請設定兩個環境變數。測試使用模擬數據。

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
