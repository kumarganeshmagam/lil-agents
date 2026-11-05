using System.Runtime.InteropServices;
using System.Windows;

namespace LilAgents.Windows;

public enum TaskbarEdge { Bottom, Top, Left, Right }

public record TaskbarInfo(
    Rect Rect,
    TaskbarEdge Edge,
    bool AutoHide,
    Screen Screen
);

public record Screen(Rect Bounds, Rect WorkArea);

public static class TaskbarHelper
{
    private const uint ABM_GETTASKBARPOS = 0x00000005;
    private const uint ABM_GETSTATE = 0x00000004;
    private const uint ABS_AUTOHIDE = 0x00000001;

    [StructLayout(LayoutKind.Sequential)]
    private struct APPBARDATA
    {
        public uint cbSize;
        public IntPtr hWnd;
        public uint uCallbackMessage;
        public uint uEdge;
        public RECT rc;
        public int lParam;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct RECT
    {
        public int left, top, right, bottom;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct MONITORINFO
    {
        public uint cbSize;
        public RECT rcMonitor;
        public RECT rcWork;
        public uint dwFlags;
    }

    [DllImport("shell32.dll")]
    private static extern uint SHAppBarMessage(uint dwMessage, ref APPBARDATA pData);

    [DllImport("user32.dll")]
    private static extern IntPtr MonitorFromWindow(IntPtr hwnd, uint dwFlags);

    [DllImport("user32.dll")]
    private static extern bool GetMonitorInfo(IntPtr hMonitor, ref MONITORINFO lpmi);

    [DllImport("user32.dll")]
    private static extern bool EnumDisplayMonitors(IntPtr hdc, IntPtr lprcClip,
        MonitorEnumProc lpfnEnum, IntPtr dwData);

    private delegate bool MonitorEnumProc(IntPtr hMonitor, IntPtr hdcMonitor,
        ref RECT lprcMonitor, IntPtr dwData);

    private const uint MONITOR_DEFAULTTOPRIMARY = 0x00000001;

    public static TaskbarInfo GetTaskbarInfo()
    {
        var abd = new APPBARDATA { cbSize = (uint)Marshal.SizeOf<APPBARDATA>() };
        SHAppBarMessage(ABM_GETTASKBARPOS, ref abd);

        var stateAbd = new APPBARDATA { cbSize = (uint)Marshal.SizeOf<APPBARDATA>() };
        var state = SHAppBarMessage(ABM_GETSTATE, ref stateAbd);
        var autoHide = (state & ABS_AUTOHIDE) != 0;

        var edge = abd.uEdge switch
        {
            0 => TaskbarEdge.Left,
            1 => TaskbarEdge.Top,
            2 => TaskbarEdge.Right,
            _ => TaskbarEdge.Bottom
        };

        var rect = RectFromRECT(abd.rc);
        var screen = GetPrimaryScreen();

        return new TaskbarInfo(rect, edge, autoHide, screen);
    }

    public static List<Screen> GetAllScreens()
    {
        var screens = new List<Screen>();
        MonitorEnumProc callback = MonitorCallback;
        EnumDisplayMonitors(IntPtr.Zero, IntPtr.Zero, callback, IntPtr.Zero);
        return screens.Count > 0 ? screens : [GetPrimaryScreen()];

        bool MonitorCallback(IntPtr hMonitor, IntPtr hdcMonitor, ref RECT lprcMonitor, IntPtr dwData)
        {
            var info = new MONITORINFO { cbSize = (uint)Marshal.SizeOf<MONITORINFO>() };
            if (GetMonitorInfo(hMonitor, ref info))
                screens.Add(new Screen(RectFromRECT(info.rcMonitor), RectFromRECT(info.rcWork)));
            return true;
        }
    }

    private static Screen GetPrimaryScreen()
    {
        // Fallback: use SystemParameters
        return new Screen(
            new Rect(0, 0, SystemParameters.PrimaryScreenWidth, SystemParameters.PrimaryScreenHeight),
            new Rect(0, 0, SystemParameters.WorkArea.Width, SystemParameters.WorkArea.Height));
    }

    private static Rect RectFromRECT(RECT r) =>
        new(r.left, r.top, r.right - r.left, r.bottom - r.top);

    /// <summary>
    /// Returns the Y coordinate (in WPF device-independent pixels) where characters should stand.
    /// Characters sit just above the taskbar.
    /// </summary>
    public static double GetCharacterBaseY(TaskbarInfo taskbar, double characterHeight)
    {
        return taskbar.Edge switch
        {
            TaskbarEdge.Bottom => taskbar.Rect.Top - characterHeight * 0.85,
            TaskbarEdge.Top    => taskbar.Rect.Bottom + characterHeight * 0.15,
            _                  => taskbar.Rect.Top - characterHeight * 0.85
        };
    }

    /// <summary>Walk range: the horizontal span (x, width) characters walk within.</summary>
    public static (double X, double Width) GetWalkArea(TaskbarInfo taskbar)
    {
        if (taskbar.Edge == TaskbarEdge.Bottom || taskbar.Edge == TaskbarEdge.Top)
            return (taskbar.Rect.X, taskbar.Rect.Width);

        // Left/right taskbar — walk across the full screen width
        var screen = GetPrimaryScreen();
        return (screen.WorkArea.X, screen.WorkArea.Width);
    }
}
