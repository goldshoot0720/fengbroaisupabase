# 鋒兄 Supabase 統計

以 Avalonia UI 和 .NET 10 開發，沿用 [鋒兄 Appwrite 統計工具](https://github.com/goldshoot0720/fengbroaiappwrite/tree/main/apps/CodeStats) 的三平台架構。統計目標為 goldshoot0720/fengbroaisupabase 的網站及測試，與 `utils/repoStats.js` 相同。含註解，排除空白行、隱藏檔案、相依套件、靜態資源、維護腳本及超過 2 MiB 的檔案。桌面工具本身的 C# 和 XAML 不計入網站行數。

## 使用方式

- macOS 14 以上的 Apple Silicon 電腦解壓後從 Finder 開啟完整 .app。預設讀取 `~/Documents/fengbroaisupabase`，需要 Git 與已設定的 GitHub HTTPS 憑證。統計包含工作區尚未提交的網站變更，推送只會提交根目錄的 `codebase-stats.json`。若遠端超前，請先同步本機 main，再重新統計。
- Android 7 以上使用測試簽章 APK。不同建置的測試金鑰可能不同，更新時可能需要先移除舊版。
- iOS 版解壓後拖曳到 Apple Silicon Mac 上的 Xcode 模擬器。實機需要 Apple 開發者簽章及佈建描述檔。
- 手機版下載公開 main 原始碼壓縮檔。要更新快照時才需輸入限本專案且有 Contents 寫入權限的 GitHub 權杖。程式不保存權杖。若 main 在統計後已更新，請重新統計再提交。
- 點右上角重新統計。日期採台灣時間，每日第一次更新可產生新的快照。同日資料相同時不建立空提交。

## 建置與發布

在本目錄使用 .NET 10。macOS 執行 `sh Desktop/package-macos.sh`。安裝對應工作負載和 SDK 後，可執行 `dotnet publish Android -c Release` 或 `dotnet build iOS -c Release -r iossimulator-arm64`。

推送 `stats-v*` 標籤會觸發 GitHub Actions。三個平台完成建置及手機模擬器測試後自動發布獨立 Release，包含 SHA-256 校驗檔。手動從 Actions 執行 main 可只建置及測試。
