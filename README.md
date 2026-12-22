# YTDLPGUI

## 演示圖片
![cover](https://github.com/user-attachments/assets/6b738399-02a4-488e-a480-507ad2cae513)

## 主程式
* [YTDLPGUI.exe](https://github.com/sabpprook/YTDLPGUI/releases/latest/download/YTDLPGUI.exe)
* [YTDLPGUI.exe.sha256](https://github.com/sabpprook/YTDLPGUI/releases/latest/download/YTDLPGUI.exe.sha256)
* 需先安裝 [.NET 10 桌面執行階段](https://dotnet.microsoft.com/download/dotnet/10.0) (.NET Desktop Runtime 10.0)
* 首次啟動自動下載 yt-dlp、FFmpeg、Deno

## 影片下載

* Default
  * 最佳影片 + 最佳音訊，MP4 封裝

* Custom
  * 自訂最大解析度 (480P ~ 2160P)
  * Video 編碼 (AVC / VP9 / AV1)
  * Audio 編碼 (mp4a / opus)
  * MKV 格式封裝

## 音訊下載
_此分頁僅會下載純音訊檔案_

* 輸出格式

  * BEST<br>
  單純分離音訊

  * M4A / OPUS<br>
  優先挑選原生音軌；無原生音軌時才轉檔

  * MP3<br>
  有損格式；位元率參照轉檔音質

  * FLAC

* 轉檔音質

* 按章節分割音軌

* 響度正規化<br>
  平衡各曲音量 (-14 LUFS)，需重新編碼

## 進階設定

* 使用 cookies.txt<br>
  需為 Netscape 格式，建議以瀏覽器插件 (如 [Get cookies.txt LOCALLY](https://chromewebstore.google.com/detail/get-cookiestxt-locally/cclelndahbckbenkjhflpdbgdldlbecc)) 匯出

* Premium / Music 高音質<br>
  搭配 cookies.txt，取得 Premium 高位元率音訊

* 下載速率限制 / 併發分片數

* 輸出檔名模版<br>

  * 一般下載：`影片標題.mp4`
  * 頻道＋日期：`[2026-12-22] 影片標題 [頻道名稱].mp4`
  * 播放清單：`清單名稱/01 - 影片標題.mp4`
  * 音樂專輯：`演出者/專輯名稱/01 - 歌名.m4a`
  * 音樂單曲：`演出者 - 歌名.mp3`

* 播放清單<br>
  預設不啟用，可指定選取範圍 (如 `1:5`，`1:2,4:6,9`)

* 從頭下載直播<br>
  僅支援 YouTube，暫存分片於 `.ytdlp_temp`，完成後自動清理

* 字幕<br>
  下載 / 內嵌字幕，格式與語言可獨立設定

* 縮圖與中繼資料<br>
  內嵌中繼資料、縮圖封面、章節資訊，或另存縮圖檔案

* 自訂參數<br>
  手動加入 `yt-dlp.gui.conf` 的其他參數行會被保留

## 更新
* 啟動比對 Release 的 SHA-256，有新版本時顯示綠色圓點閃爍
* 更新視窗可選擇更新主程式與核心執行檔

## 第三方元件授權
本專案未內建下列執行檔，僅於首次啟動時自各來源下載

* [yt-dlp](https://github.com/yt-dlp/yt-dlp) [The Unlicense](https://github.com/yt-dlp/yt-dlp/blob/master/LICENSE)<br>
  獨立執行檔因內含 PyInstaller 與相依元件，適用 GPLv3+ 等第三方授權

* [FFmpeg / FFprobe](https://ffmpeg.org/) [LGPL v2.1+ / GPL v2+](https://www.ffmpeg.org/legal.html)<br>
  本程式下載之 [sabpprook/FFmpeg-Builds](https://github.com/sabpprook/FFmpeg-Builds) 為 `nonfree` 建置，僅限個人使用

* [Deno](https://github.com/denoland/deno) [MIT License](https://github.com/denoland/deno/blob/main/LICENSE.md)
