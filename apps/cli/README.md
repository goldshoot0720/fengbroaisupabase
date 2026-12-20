# 鋒兄AI Supabase CLI

[鋒兄AI Supabase 網頁版](https://fengbroaisupabase.netlify.app) 的命令列版本。沿用同一個 Supabase 專案、同樣的資料表與欄位，在終端機裡管理訂閱、食品、額度、筆記、媒體與銀行資料。

- 零相依套件，只需要 Node.js 18.17 以上（使用內建 `fetch`）
- 首頁／儀表的到期規則與網頁版相同（訂閱 3／7 天、食品 7／30 天）
- 支援 CSV / JSON 匯入匯出、`--json` 輸出、`--dry-run` 預覽、互動式選單
- 可切換多組 Supabase 來源（對應網頁版「鋒兄設定」）

## 安裝

請先安裝 [Node.js](https://nodejs.org/zh-tw/download)（18.17 以上，建議使用 LTS 版）和 npm。重新開啟終端機，選擇下列一組指令即可從 GitHub 安裝並檢查版本。驗證時不需要 Supabase 金鑰。

### Windows CMD（命令提示字元）

```cmd
npm install -g https://raw.githubusercontent.com/goldshoot0720/fengbroaisupabase/main/apps/cli/fengbro-ai-cli.tgz
fengbro3 --version
fengbro3 --help
```

### Windows PowerShell

```powershell
npm.ps1 install -g https://raw.githubusercontent.com/goldshoot0720/fengbroaisupabase/main/apps/cli/fengbro-ai-cli.tgz
fengbro3.ps1 --version
fengbro3.ps1 --help
```

若 PowerShell 提示禁止執行指令碼，請用 `Get-ExecutionPolicy -List` 查看目前的執行原則。後續範例中的 `fengbro3` 也可換成 `fengbro3.ps1`。

### macOS（zsh）

```zsh
npm install -g https://raw.githubusercontent.com/goldshoot0720/fengbroaisupabase/main/apps/cli/fengbro-ai-cli.tgz
fengbro3 --version
fengbro3 --help
```

### Linux（Bash）

```bash
npm install -g https://raw.githubusercontent.com/goldshoot0720/fengbroaisupabase/main/apps/cli/fengbro-ai-cli.tgz
fengbro3 --version
fengbro3 --help
```

### 確認安裝結果

看到版本號和指令清單就代表安裝成功。若找不到指令，請重新開啟終端機，確認下列目錄已加入 `PATH`。

| 終端機 | 查詢指令所在目錄 |
| --- | --- |
| Windows CMD | `npm prefix -g` |
| Windows PowerShell | `npm.ps1 prefix -g` |
| macOS / Linux | `echo "$(npm prefix -g)/bin"` |

### 從本機安裝包安裝

若已[下載 CLI 安裝包](https://raw.githubusercontent.com/goldshoot0720/fengbroaisupabase/main/apps/cli/fengbro-ai-cli.tgz)，請在下載目錄執行 `npm install -g ./fengbro-ai-cli.tgz`。PowerShell 請使用 `npm.ps1 install -g .\fengbro-ai-cli.tgz`。

若已下載專案原始碼，也可以在 `apps/cli` 目錄執行 `node bin/fengbro3.js --help`。

## 快速上手

讀寫資料前，請先[設定 Supabase 來源](#supabase-設定)。

```bash
fengbro3                  # 進入互動 shell（持續執行，直到輸入 exit）
fengbro3 home             # 首頁：今天最需要處理的事項（單次執行後結束）
fengbro3 dashboard        # 儀表：費用、到期提醒、各資料表筆數
fengbro3 menu             # 數字選單，像網頁側欄一樣逐層瀏覽
fengbro3 --help           # 全部指令
```

### 互動 shell

直接輸入 `fengbro3`（不帶參數）會先清空畫面，在最上方顯示「貓咪騎機車」，接著是首頁，然後停在提示字等你輸入下一個指令，不會執行完就結束。

輸入模組名稱會列出資料並停在該模組，之後用列表最左邊的 **# 序號** 操作（和 AppwriteCLIFengAI 相同）：

```
fengbro3 (supabase-mine) › sub
 #  名稱      費用            下次扣款    …
 1  Musicful  …
 2  Suno      NT$ 350 ($ 10)  2026-09-22  …
序號 查看 · a 新增 · e 序號 編輯 · d 序號 刪除 · /關鍵字 搜尋 · due · toggle 序號 · renew 序號 · l 列表 · q 返回

fengbro3 訂閱 (supabase-mine) › 2                     # 查看 #2
fengbro3 訂閱 (supabase-mine) › e 2 價格=12 note=年繳   # 編輯，顯示 舊值 → 新值
fengbro3 訂閱 (supabase-mine) › a Netflix price=390    # 新增（只打 a 會逐欄詢問）
fengbro3 訂閱 (supabase-mine) › d 2                     # 刪除（會先確認）
fengbro3 訂閱 (supabase-mine) › /net                    # 搜尋
fengbro3 訂閱 (supabase-mine) › q                       # 離開模組
fengbro3 (supabase-mine) › exit
```

- 指令前面不用再打 `fengbro3`（打了也沒關係）；在模組中也能直接輸入其他模組或 `home`、`dashboard`
- `Tab` 補全指令、模組、動作與 `--欄位`；`↑` `↓` 叫回之前的指令（跨次保留）
- `Ctrl+C` 隨時強制退出；`exit` 或 `Ctrl+D` 正常離開；`clear` 清除畫面
- 帶參數執行（例如 `fengbro3 sub due 7`）仍是單次執行，方便寫進腳本；`fengbro3 shell` 可在任何情況下強制進入 shell

## 模組

| 分類 | 模組 | 資料表 | 別名 |
| --- | --- | --- | --- |
| 日常管理 | `subscription` 訂閱 | `subscription` | `sub` `訂閱` |
| | `trial-purchase` 試用/首購 | `trialpurchase` | `trial` `試用` |
| | `reinstall` 重灌 | `reinstall` | `重灌` |
| | `udemy` 課程 | `udemy` | `課程` `course` |
| | `quota` 額度 | `quota` | `額度` |
| | `shopping` 購物清單 | `shoppinglist` | `shop` `購物` |
| | `food` 食品 | `food` | `食品` |
| | `routine` 例行 | `routine` | `例行` |
| 內容中心 | `note` 筆記 | `article` | `notes` `筆記` |
| | `document` 文件 | `commondocument` | `doc` `文件` |
| | `gallery` 圖片 | `image` | `image` `圖片` |
| | `video` 影片 | `video` | `影片` |
| | `music` 音樂 | `music` | `song` `音樂` |
| | `podcast` 播客 | `podcast` | `播客` |
| 財務與帳號 | `bank` 銀行/票證/點數 | `bank` | `銀行` |
| | `common` 常用帳號 | `commonaccount` | `account` `常用` |

## 模組動作

```bash
fengbro3 <模組> [list] [關鍵字]           # 列表（預設動作），每列有 # 序號
fengbro3 <模組> <序號>                    # 詳細資料（同 show <序號>）
fengbro3 <模組> add [名稱] [欄位=值 …]     # 新增；不帶欄位時逐欄詢問
fengbro3 <模組> edit <序號> [欄位=值 …]    # 編輯；不帶欄位時逐欄詢問，完成後顯示 舊值 → 新值
fengbro3 <模組> delete <序號> …           # 刪除（可多筆，-y 略過確認）
fengbro3 <模組> due [天數]                # 即將到期（訂閱/食品/額度/試用/購物）
fengbro3 <模組> export [檔案.csv|.json]   # 匯出；不給檔名就輸出到 stdout
fengbro3 <模組> import <檔案>             # 匯入；同名資料會更新，未變更的略過
fengbro3 <模組> fields                    # 欄位、型別與可用選項
fengbro3 <模組> url <id|名稱> [--open]    # 媒體檔案的連結（私有 bucket 會產生簽名網址）
```

- `<序號>` 是列表最左邊的 `#`（`3` 或 `#3`）；也可以用 id 前綴或名稱片段，有多筆符合時會列出候選序號。序號依模組預設排序，新增或刪除後會重新編號。
- 欄位可以寫 `price=390`、中文名稱 `價格=390`，或 `--price 390`；`--ids` 可在列表顯示 id。
- 日期欄位輸入 `none` 或 `-` 會清空。

模組專屬動作：

```bash
fengbro3 sub toggle 3                     # 切換續訂 / 停止續訂
fengbro3 sub renew 3 --months 1           # 下次扣款日往後推一個月
fengbro3 routine done 鋒兄理髮              # 記錄今天完成（最近一次 → 前一次 → 前兩次）
fengbro3 food use 3 1                     # 消耗庫存數量
```

### 常用旗標

| 旗標 | 說明 |
| --- | --- |
| `-s, --search <字>` | 搜尋（多個關鍵字需全部符合） |
| `-n, --limit <數>` | 只顯示前 N 筆 |
| `--sort <欄位> [--desc]` | 排序 |
| `--full` | 不截斷欄位內容 |
| `--json` | 輸出 JSON，方便搭配 `jq` |
| `--dry-run` | 預覽要寫入的內容，不實際寫入 |
| `--reveal` | 顯示序號、卡號等機密欄位（預設遮蔽） |
| `--all` | 詳細頁也顯示空白與進階欄位 |
| `--overdue` | `due` 包含已過期項目 |
| `--upload <檔案>` | 媒體模組新增時上傳檔案到 Storage |
| `-p, --profile <名稱>` | 本次使用指定來源 |
| `--no-color` | 停用顏色（也支援 `NO_COLOR`） |

日期欄位可輸入 `YYYY-MM-DD`、`today`／`今天`、`明天`、`昨天`、`+7`、`-3`、`+2w`、`+1m`、`+1y`；`none` 清空日期，空字串 `""` 可清空任何欄位。

## 範例

```bash
fengbro3 sub due 7
fengbro3 sub add Netflix price=390 nextdate=2026-10-15 account=me@example.com
fengbro3 sub add ChatGPT 價格=20 幣別=美元 nextdate=+1m
fengbro3 sub edit 3 nextdate=+1m note=家庭方案
fengbro3 sub delete 3 5 --dry-run
fengbro3 food add 牛奶 --amount 2 --todate +7 --shop 全聯
fengbro3 trial add Cursor --account me@example.com --trialstatus tried
fengbro3 note -s supabase -n 5
fengbro3 gallery add --upload ./cover.png --category 封面
fengbro3 music export music.csv
fengbro3 food import food.csv --dry-run
fengbro3 quota --json | jq '.[] | select(.servicetype=="ai") | .name'
```

## Supabase 設定

請將 `YOUR_PROJECT`、`YOUR_ANON_KEY` 和 `uploads` 換成自己的 Supabase 專案代號、匿名金鑰與 Storage bucket 名稱。`config add` 會儲存並啟用來源。若終端機已設定 `SUPABASE_URL` 和 `SUPABASE_ANON_KEY`，請略過第一行。CLI 不會自動讀取網頁版的 `.env` 檔。

**Windows PowerShell**

```powershell
fengbro3.ps1 config add mine --url https://YOUR_PROJECT.supabase.co --key YOUR_ANON_KEY --bucket uploads
fengbro3.ps1 config test
fengbro3.ps1 home
fengbro3.ps1 menu
```

**Windows CMD、macOS 和 Linux**

```text
fengbro3 config add mine --url https://YOUR_PROJECT.supabase.co --key YOUR_ANON_KEY --bucket uploads
fengbro3 config test
fengbro3 home
fengbro3 menu
```

切換已儲存的來源可用 `fengbro3 config use mine`。用 `fengbro3 sql food` 查看食品建表 SQL，或用 `fengbro3 sql all` 查看全部。

設定檔位於 `~/.config/fengbro-ai-cli/config.json`（macOS 和 Linux 新建時權限為 600），shell 的指令歷史存在同目錄的 `history`。也可以用環境變數覆蓋：

| 環境變數 | 說明 |
| --- | --- |
| `SUPABASE_URL` / `FENG_SUPABASE_URL` | Supabase 網址 |
| `SUPABASE_ANON_KEY` / `FENG_SUPABASE_ANON_KEY` | anon key |
| `SUPABASE_BUCKET` / `FENG_SUPABASE_BUCKET` | Storage bucket |
| `FENG_PROFILE` | 使用哪個來源 |
| `FENG_CONFIG` | 設定檔路徑 |
| `FENG_DEBUG` | 出錯時印出完整堆疊 |

## 與網頁版的差異

- 網頁版「工具」分類（比價、手機比價、鋒兄 Tube、金融、新聞、圖片語音成片、格式轉換、影片合併、YT/B 站轉檔）依賴瀏覽器與 Netlify 伺服器 API，CLI 版未包含。
- 網頁版的回收桶、推播通知、Resend 郵件設定、ZIP 媒體打包未包含；CSV / JSON 匯入匯出則可用。
- 刪除在 CLI 中是直接刪除（會先確認），沒有網頁版的回收桶可還原。

## 開發

```bash
npm test                  # node:test 單元測試
```

```
bin/fengbro3.js           進入點
src/cli.js                指令分派與說明
src/modules.js            16 個模組的欄位、列表欄與別名
src/commands/records.js   通用 CRUD、匯入匯出、到期、模組專屬動作
src/commands/overview.js  首頁與儀表
src/commands/settings.js  設定、資料表狀態、SQL、關於
src/commands/menu.js      數字選單
src/shell.js              持續執行的互動 shell（補全、歷史）
src/cat-art.js            貓咪騎機車像素圖（終端機用 ▀▄ 半格字元、256 色繪製）
src/supabase.js           PostgREST / Storage 客戶端
src/schema.js             建表 SQL（取自網頁版）
```

修改 CLI 後，在 apps/cli 重新執行 `npm pack && mv fengbro-ai-cli-1.0.0.tgz fengbro-ai-cli.tgz && npm test`，同步更新下載檔。

本版改編自 [SupabaseCLIFengAI](https://github.com/huang1988pioneer/SupabaseCLIFengAI)，授權資訊見 [LICENSE](LICENSE)。
