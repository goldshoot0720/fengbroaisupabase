# 鋒兄 Supabase

預設在 App 內開啟 [鋒兄首頁](https://fengbroaisupabase.netlify.app/?page=home)，使用網站完整介面及其操作權限，包含寫入操作。網頁模式需要網路，儲存空間與外部瀏覽器分開。App 圖示取自 public/pwa-512x512.png。

## 唯讀模式

點底部「唯讀模式」可開啟原生瀏覽器。從 Supabase 專案的 Data API 讀取資料。連線方式與網站一致，輸入專案 HTTPS 網址和 publishable 或 anon 公開金鑰。支援標準的 *.supabase.co 網址。金鑰只留在本次連線記憶體，未內建任何專案金鑰。請勿使用 service_role 或 secret 密鑰。

初次連線可選擇訂閱、食品、筆記、例行事項、購物清單、試用與首購、額度、重灌軟體、Udemy、銀行、常用帳號、文件、圖片、音樂、影片、播客或金融指標。透過上方選單切換，依名稱或標題搜尋，點選資料看明細。每頁最多 40 筆。媒體顯示中繼資料，常用帳號只顯示名稱。App 不修改資料庫。實際可見的資料由資料表權限與 RLS 政策決定。若專案需要個人登入，目前無法以該身分讀取。

## 平台

- macOS 14 以上 Apple Silicon 電腦解壓後開啟完整的「鋒兄 Supabase.app」。套件為自包含版本，採本機簽章，未經 Apple 公證。
- Android 7 以上使用測試簽章 APK。不同建置使用的測試金鑰可能不同，更新時可能需要先移除舊版。
- iOS 版解壓後拖曳到 Apple Silicon Mac 上的 Xcode 模擬器。實機需要 Apple 開發者簽章及佈建描述檔。

## 建置與發布

在本目錄執行 `dotnet run --project Tests` 測試唯讀請求與模擬回應。macOS 執行 `sh Desktop/package-macos.sh`。安裝對應工作負載和 SDK 後，可執行 `dotnet publish Android -c Release` 或 `dotnet build iOS -c Release -r iossimulator-arm64`。

Android 版單獨引用 SkiaSharp 3.119.4，讓受控組件與 Android 原生函式庫使用相同版本。發布前請用 Android SDK Build Tools 的 `zipalign` 檢查 APK，並逐一驗證 arm64-v8a、x86_64 原生函式庫的 ELF 載入區段。兩項檢查都通過後，仍需在採用 16 KB 分頁的裝置上確認啟動與畫面。

```sh
apk=Android/bin/Release/net10.0-android/publish/com.fengbro.supabasereader-Signed.apk
python3 Tests/check-apk-alignment.py "$apk"
"$ANDROID_HOME/build-tools/36.0.0/zipalign" -c -P 16 4 "$apk"
```

推送 `reader-v*` 標籤觸發 GitHub Actions。三個平台建置及手機模擬器啟動檢查完成後自動發布 GitHub Release，包含 SHA-256 校驗檔。手動從 Actions 執行 main 可只建置及測試。
