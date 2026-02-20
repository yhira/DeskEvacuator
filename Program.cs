using System.Text;
using DeskEvacuator;

// 退避処理を実行して即終了する
WindowEvacuator.Run();

/// <summary>
/// 全ウィンドウを強制最小化する処理クラス
/// </summary>
internal static class WindowEvacuator
{
    // 除外するウィンドウクラス名の一覧（デスクトップ・タスクバー等のシステムウィンドウ）
    private static readonly HashSet<string> ExcludedClassNames = new(StringComparer.OrdinalIgnoreCase)
    {
        "Shell_TrayWnd",              // タスクバー
        "Progman",                    // デスクトップ
        "WorkerW",                    // デスクトップの壁紙レイヤー
        "Button",                     // スタートボタン等
        "Windows.UI.Core.CoreWindow", // UWP コアウィンドウ全般（タッチキーボード等）
    };

    // GA_ROOTOWNER: ウィンドウのルート所有者（最上位の所有者）を取得するフラグ
    private const uint GA_ROOTOWNER = 3;

    /// <summary>
    /// 全ウィンドウ退避処理のエントリポイント
    /// 複数パスで取りこぼしを防ぐ
    /// </summary>
    public static void Run()
    {
        // --- パス1: SW_FORCEMINIMIZE で退避 ---
        NativeApi.EnumWindows(OnEnumWindow, nint.Zero);

        // パス間に少し待機してウィンドウの状態が安定するのを待つ
        // Firefox 等の非同期処理完了を待つための短い遅延
        System.Threading.Thread.Sleep(80);

        // --- パス2: PostMessage(WM_SYSCOMMAND, SC_MINIMIZE) で退避 ---
        // SW_FORCEMINIMIZE に応答しなかったウィンドウ（Firefox 等）を対象にする
        NativeApi.EnumWindows(OnEnumWindowPost, nint.Zero);
    }

    /// <summary>
    /// パス1のコールバック：SW_FORCEMINIMIZEで強制最小化する
    /// </summary>
    private static bool OnEnumWindow(nint hWnd, nint lParam)
    {
        if (!ShouldMinimize(hWnd))
            return true;

        // SW_FORCEMINIMIZE で強制最小化する
        NativeApi.ShowWindow(hWnd, NativeApi.SW_FORCEMINIMIZE);
        return true;
    }

    /// <summary>
    /// パス2のコールバック：WM_SYSCOMMAND+SC_MINIMIZE で最小化する
    /// Firefox など ShowWindow に応答しないアプリへの対応
    /// </summary>
    private static bool OnEnumWindowPost(nint hWnd, nint lParam)
    {
        // 既に最小化できていればスキップ
        if (NativeApi.IsIconic(hWnd))
            return true;

        if (!ShouldMinimize(hWnd))
            return true;

        // WM_SYSCOMMAND + SC_MINIMIZE をウィンドウのメッセージキューに投入する
        // PostMessage は非同期送信なので、タイトルバーの「最小化ボタン押下」と同等の動作をする
        NativeApi.PostMessage(hWnd, NativeApi.WM_SYSCOMMAND, NativeApi.SC_MINIMIZE, 0);
        return true;
    }

    /// <summary>
    /// ウィンドウを退避対象とすべきか判定する共通ロジック
    /// </summary>
    private static bool ShouldMinimize(nint hWnd)
    {
        // 不可視ウィンドウはスキップ
        if (!NativeApi.IsWindowVisible(hWnd))
            return false;

        // 既に最小化済みのウィンドウはスキップ
        if (NativeApi.IsIconic(hWnd))
            return false;

        // クラス名を取得して除外対象か判定する
        var className = GetClassName(hWnd);
        if (ExcludedClassNames.Contains(className))
            return false;

        // 拡張ウィンドウスタイルを取得する
        long exStyle = NativeApi.GetWindowLongPtr(hWnd, NativeApi.GWL_EXSTYLE);
        bool hasAppWindow = (exStyle & NativeApi.WS_EX_APPWINDOW) != 0;
        bool hasToolWindow = (exStyle & NativeApi.WS_EX_TOOLWINDOW) != 0;

        // WS_EX_APPWINDOW フラグあり = タスクバーに強制表示されているウィンドウ（常に対象）
        if (hasAppWindow)
            return true;

        // WS_EX_TOOLWINDOW あり かつ WS_EX_APPWINDOW なし
        // = タスクバーにもAlt+Tabにも表示されないトレイ専用ウィンドウ → 除外
        // （例：常駐型アプリの非表示メインウィンドウ、音量アイコン等のシステムトレイアプリ）
        if (hasToolWindow)
            return false;

        // ルート所有者を取得してトップレベルウィンドウかを判定する
        // GetAncestor(GA_ROOTOWNER) は SetParent で埋め込まれた子ウィンドウも検出できる
        nint rootOwner = NativeApi.GetAncestor(hWnd, GA_ROOTOWNER);

        // 自分自身がルート所有者（＝誰にも所有されていない）なら退避対象
        // Firefox の MozillaWindowClass はこの条件に当てはまる
        return rootOwner == hWnd;
    }

    /// <summary>
    /// ウィンドウハンドルからクラス名を文字列として取得するヘルパー
    /// </summary>
    private static string GetClassName(nint hWnd)
    {
        // クラス名の最大文字数（Windowsの仕様上256文字で十分）
        var sb = new StringBuilder(256);
        NativeApi.GetClassName(hWnd, sb, sb.Capacity);
        return sb.ToString();
    }
}
