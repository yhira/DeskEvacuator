using System.Runtime.InteropServices;
using System.Text;

namespace DeskEvacuator;

/// <summary>
/// Win32 API の P/Invoke 定義をまとめたクラス
/// </summary>
internal static class NativeApi
{
    // EnumWindows のコールバック関数の型定義
    public delegate bool EnumWindowsProc(nint hWnd, nint lParam);

    // SW_FORCEMINIMIZE: 最小化できないウィンドウも強制的に最小化する
    public const int SW_FORCEMINIMIZE = 11;

    // GW_OWNER: 所有者ウィンドウのハンドルを取得するフラグ
    public const int GW_OWNER = 4;

    // WS_EX_TOOLWINDOW: タスクバーに表示されないツールウィンドウのスタイルフラグ
    public const long WS_EX_TOOLWINDOW = 0x00000080L;

    // WS_EX_APPWINDOW: タスクバーに強制的に表示されるウィンドウのスタイルフラグ
    public const long WS_EX_APPWINDOW = 0x00040000L;

    // GWL_EXSTYLE: 拡張ウィンドウスタイルを取得するためのインデックス
    public const int GWL_EXSTYLE = -20;

    // WM_SYSCOMMAND: システムコマンドメッセージ
    public const uint WM_SYSCOMMAND = 0x0112;

    // SC_MINIMIZE: WM_SYSCOMMAND に渡す最小化コマンド
    public const nint SC_MINIMIZE = 0xF020;

    /// <summary>
    /// 全トップレベルウィンドウを列挙してコールバックを呼び出す
    /// </summary>
    [DllImport("user32.dll")]
    public static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, nint lParam);

    /// <summary>
    /// ウィンドウが可視状態かどうかを返す
    /// </summary>
    [DllImport("user32.dll")]
    public static extern bool IsWindowVisible(nint hWnd);

    /// <summary>
    /// ウィンドウが最小化されているかどうかを返す
    /// </summary>
    [DllImport("user32.dll")]
    public static extern bool IsIconic(nint hWnd);

    /// <summary>
    /// ウィンドウの関連ウィンドウ（所有者など）のハンドルを取得する
    /// </summary>
    [DllImport("user32.dll", SetLastError = true)]
    public static extern nint GetWindow(nint hWnd, uint uCmd);

    /// <summary>
    /// ウィンドウの親ウィンドウのハンドルを取得する（SetParent で設定された親）
    /// </summary>
    [DllImport("user32.dll", ExactSpelling = true)]
    public static extern nint GetAncestor(nint hWnd, uint gaFlags);

    /// <summary>
    /// ウィンドウの拡張スタイル等の属性値を取得する
    /// </summary>
    [DllImport("user32.dll", EntryPoint = "GetWindowLongPtrW", SetLastError = true)]
    public static extern long GetWindowLongPtr(nint hWnd, int nIndex);

    /// <summary>
    /// ウィンドウクラス名を取得する
    /// </summary>
    [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    public static extern int GetClassName(nint hWnd, StringBuilder lpClassName, int nMaxCount);

    /// <summary>
    /// ウィンドウの表示状態を変更する（最小化・最大化・非表示など）
    /// </summary>
    [DllImport("user32.dll")]
    public static extern bool ShowWindow(nint hWnd, int nCmdShow);

    /// <summary>
    /// ウィンドウにメッセージを非同期で送信する（キューに積む）
    /// FirefoxなどShowWindowに応答しないアプリへの最小化に使用する
    /// </summary>
    [DllImport("user32.dll")]
    public static extern bool PostMessage(nint hWnd, uint Msg, nint wParam, nint lParam);

    /// <summary>
    /// ウィンドウを作成したスレッドのIDとプロセスIDを取得する
    /// </summary>
    [DllImport("user32.dll")]
    public static extern uint GetWindowThreadProcessId(nint hWnd, out uint lpdwProcessId);
}
