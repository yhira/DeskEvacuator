# DeskEvacuator

**強制デスクトップ退避ツール** — Windows の全ウィンドウを強制最小化する軽量ツール

[![.NET](https://img.shields.io/badge/.NET-8.0-512BD4)](https://dotnet.microsoft.com/)
[![Platform](https://img.shields.io/badge/Platform-Windows-0078D4)](https://www.microsoft.com/windows)
[![License](https://img.shields.io/badge/License-MIT-green)](LICENSE)

---

## 概要

`Win+M` では退避できない音声ミキサー（sndvol.exe）やポップアップウィンドウも含め、
タスクバーに表示されているすべてのウィンドウを画面から強制退避します。

| 方法              | 問題点                      |
| ----------------- | --------------------------- |
| Win+M             | 音声ミキサー等が残る        |
| Win+D             | トグルのため復帰してしまう  |
| ToggleDesktop     | Explorer依存・復帰可能      |
| **DeskEvacuator** | ✅ すべて強制退避・復帰なし |

---

## 特徴

- 🚀 **起動即終了** — 常駐なし・GUIなし・コンソールウィンドウなし
- 💪 **2段階退避** — `SW_FORCEMINIMIZE` → `WM_SYSCOMMAND/SC_MINIMIZE` で Firefox 等も確実に退避
- 🎯 **タスクトレイ専用アプリは除外** — タスクバーに表示されないウィンドウ（`WS_EX_TOOLWINDOW`）には触れない
- 🔒 **管理者権限不要** — 通常ユーザー権限で動作
- 💡 **軽量** — EXEサイズ約50KB・外部DLL依存なし

---

## 動作環境

- Windows 10 / 11
- [.NET 8 ランタイム](https://dotnet.microsoft.com/download/dotnet/8.0)

---

## インストール・使い方

1. [Releases](../../releases) から `DeskEvacuator.exe` をダウンロード
2. タスクバーへピン留め
3. クリックするだけで全ウィンドウを退避

### 復帰方法

本ツールによる復帰機能は提供しません。

- **Win + Shift + M** — 全ウィンドウを復元
- タスクバーから個別に選択して復元

---

## ビルド方法

```bash
git clone https://github.com/yourname/DeskEvacuator.git
cd DeskEvacuator
dotnet build -c Release
```

出力先: `bin\Release\net8.0-windows\DeskEvacuator.exe`

---

## 動作仕様

### 退避処理フロー（2パス）

```
パス1: EnumWindows → ShowWindow(SW_FORCEMINIMIZE)
       ↓ 80ms 待機
パス2: EnumWindows → PostMessage(WM_SYSCOMMAND, SC_MINIMIZE)
       ※ パス1で応答しなかったウィンドウ（Firefox等）を補足する
```

### ウィンドウ選定ロジック

| 条件                             | 動作                                         |
| -------------------------------- | -------------------------------------------- |
| 不可視 / 最小化済み              | スキップ                                     |
| 除外クラス名に一致               | スキップ                                     |
| `WS_EX_APPWINDOW` あり           | **退避対象**（タスクバー強制表示ウィンドウ） |
| `WS_EX_TOOLWINDOW` あり          | **除外**（タスクトレイ専用・Alt+Tab非表示）  |
| 上記以外でルート所有者が自分自身 | **退避対象**（通常アプリウィンドウ）         |

### 除外クラス名

| クラス名                     | 説明               |
| ---------------------------- | ------------------ |
| `Shell_TrayWnd`              | タスクバー         |
| `Progman`                    | デスクトップ       |
| `WorkerW`                    | 壁紙レイヤー       |
| `Button`                     | スタートボタン等   |
| `Windows.UI.Core.CoreWindow` | UWP コアウィンドウ |

### 使用 Win32 API

| API                | 用途                           |
| ------------------ | ------------------------------ |
| `EnumWindows`      | 全トップレベルウィンドウ列挙   |
| `IsWindowVisible`  | 可視状態確認                   |
| `IsIconic`         | 最小化済み確認                 |
| `GetWindowLongPtr` | 拡張スタイル取得               |
| `GetClassName`     | クラス名取得                   |
| `GetAncestor`      | ルート所有者取得               |
| `ShowWindow`       | SW_FORCEMINIMIZE 実行          |
| `PostMessage`      | WM_SYSCOMMAND/SC_MINIMIZE 送信 |

---

## ライセンス

MIT License — 詳細は [LICENSE](LICENSE) を参照してください。
