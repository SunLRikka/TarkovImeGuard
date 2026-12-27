using System;
using System.Diagnostics;
using System.Runtime.InteropServices;

using System.IO;
using System.Reflection;
using System.Threading;

[assembly: AssemblyTitle("TarkovImeGuard")]
[assembly: AssemblyVersion("1.0.0.0")]
[assembly: AssemblyCopyright("Copyright (c) 2026 SunLRikka")]

public static class TarkovImeGuard {
  [StructLayout(LayoutKind.Sequential)]
  struct CursorInfo { public int size, flags; public IntPtr cursor; public int x, y; }
  [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
  [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr hwnd, out uint pid);
  [DllImport("user32.dll")] static extern bool GetCursorInfo(ref CursorInfo info);
  [DllImport("user32.dll")] static extern IntPtr GetKeyboardLayout(uint thread);
  [DllImport("imm32.dll")] static extern IntPtr ImmGetDefaultIMEWnd(IntPtr hwnd);
  [DllImport("user32.dll", CharSet=CharSet.Unicode)] static extern IntPtr SendMessageTimeout(
      IntPtr hwnd, uint message, IntPtr wParam, IntPtr lParam, uint flags, uint ms, out UIntPtr result);
  const uint WM_IME_CONTROL = 0x0283, SMTO_ABORTIFHUNG = 2;
  const int IMC_GETOPENSTATUS = 5, IMC_SETOPENSTATUS = 6;

  // The low ten bits identify the primary language across Chinese keyboard layouts.
  static bool Eligible(string name, int flags, long layout) {
    return flags == 0 && (layout & 0x3ff) == 4 &&
      String.Equals(name, "EscapeFromTarkov", StringComparison.OrdinalIgnoreCase);
  }
  static bool Target(IntPtr hwnd, uint pid, uint thread) {
    uint owner;
    var info = new CursorInfo { size = Marshal.SizeOf(typeof(CursorInfo)) };
    if (GetForegroundWindow() != hwnd || GetWindowThreadProcessId(hwnd, out owner) != thread ||
        owner != pid || !GetCursorInfo(ref info) || info.flags != 0) return false;
    var layout = GetKeyboardLayout(thread).ToInt64();
    if ((layout & 0x3ff) != 4) return false;
    using (var game = Process.GetProcessById((int)pid)) {
      return Eligible(game.ProcessName, info.flags, layout);
    }
  }
  // A window can change focus while the IME answers the status request. Check again before writing.
  static void Check() {
    var hwnd = GetForegroundWindow();
    if (hwnd == IntPtr.Zero) return;
    uint pid;
    var thread = GetWindowThreadProcessId(hwnd, out pid);
    if (thread == 0 || !Target(hwnd, pid, thread)) return;
    var ime = ImmGetDefaultIMEWnd(hwnd);
    uint imeOwner;
    if (ime == IntPtr.Zero || GetWindowThreadProcessId(ime, out imeOwner) == 0 || imeOwner != pid) return;
    UIntPtr open;
    if (SendMessageTimeout(ime, WM_IME_CONTROL, (IntPtr)IMC_GETOPENSTATUS,
        IntPtr.Zero, SMTO_ABORTIFHUNG, 60, out open) == IntPtr.Zero || open == UIntPtr.Zero) return;
    if (ImmGetDefaultIMEWnd(hwnd) != ime || !Target(hwnd, pid, thread)) return;
    SendMessageTimeout(ime, WM_IME_CONTROL, (IntPtr)IMC_SETOPENSTATUS, IntPtr.Zero, SMTO_ABORTIFHUNG, 60, out open);
  }
  static void Tick() {
    // A process can disappear between the window lookup and the foreground check.
    try { Check(); }
    catch (ArgumentException) {}
    catch (InvalidOperationException) {}
    catch (System.ComponentModel.Win32Exception) {}
  }

  static int Main(string[] args) {
    if (args.Length == 1 && args[0] == "--self-test") {
      var game = "EscapeFromTarkov";
      bool ok = Eligible(game, 0, 0x0804) && Eligible(game, 0, 0x0404)
        && !Eligible("Other", 0, 0x0804) && !Eligible(game, 1, 0x0804)
        && !Eligible(game, 2, 0x0804) && !Eligible(game, 0, 0x0409)
        && !Eligible(game, 0, 0);
      Console.WriteLine(ok ? "PASS" : "FAIL");
      return ok ? 0 : 1;
    }
    if (args.Length == 1 && args[0] == "--license") {
      Console.OutputEncoding = new System.Text.UTF8Encoding(false);
      using (var reader = new StreamReader(Assembly.GetExecutingAssembly().GetManifestResourceStream("LICENSE"))) {
        Console.Write(reader.ReadToEnd());
      }
      return 0;
    }
    if (args.Length == 1 && args[0] == "--stdio") {
      Console.WriteLine("ready");
      while (Console.ReadLine() == "check") {
        Tick();
        Console.WriteLine("ready");
      }
      return 0;
    }
    if (args.Length != 0) {
      Console.WriteLine("Usage: TarkovImeGuard.exe [--self-test | --license | --stdio]");
      return 2;
    }
    Console.WriteLine("TarkovImeGuard 1.0.0 - Press Ctrl+C or close this window to stop.");
    while (true) {
      Tick();
      Thread.Sleep(350);
    }
  }
}
