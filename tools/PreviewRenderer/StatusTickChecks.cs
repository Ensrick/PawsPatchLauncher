using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using PawsPatchLauncher;

namespace PreviewRenderer;

// The one-second status tick must leave controls alone when nothing changed: a new brush
// object makes WPF redraw, and that redraw stalled DWM for the whole desktop on a 4K + 1440p PC.
internal static class StatusTickChecks
{
    internal static void Run(string language)
    {
        if (!ActivityStore.IsSmokeTest) throw new InvalidOperationException("Disposable profile required");
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var w = new MainWindow(); // Deliberately never Show: the tick runs without a native window.
        void Set(string name, object? value) => typeof(MainWindow).GetField(name, flags)!.SetValue(w, value);
        void Call(string name, params object?[] args) => typeof(MainWindow).GetMethod(name, flags)!.Invoke(w, args);
        object?[] Values()
        {
            var version = (TextBlock)w.FindName("InstalledGameText");
            var status = (TextBlock)w.FindName("ReadyStatusText");
            var badge = (Border)w.FindName("ReadyStatusBadge");
            return [version.Foreground, status.Foreground, badge.Background, badge.BorderBrush, ((ContentControl)w.FindName("LaunchButton")).Content];
        }
        var count = 0;
        void Check(bool ok, string why) { count++; if (!ok) throw new InvalidOperationException("Status tick: " + why); }
        try
        {
            ((PawsPatchLauncher.Localization)typeof(MainWindow).GetField("_text", flags)!.GetValue(w)!).SetLanguage(language);
            foreach (var (name, state, mismatch) in new[]
            {
                ("supported", GameCompatibilityState.Supported, false), ("file changes only", GameCompatibilityState.Unsupported, false),
                ("runtime mismatch", GameCompatibilityState.Supported, true), ("unreadable game", GameCompatibilityState.Unavailable, false)
            })
            {
                Set("_compatibilityState", state);
                Set("_installedRuntimeMismatch", mismatch);
                foreach (var running in new[] { false, true })
                {
                    Call("ApplyGameLaunchState", running); // The first tick may change what is shown.
                    var before = Values();
                    Call("ApplyGameLaunchState", running);
                    var after = Values();
                    for (var i = 0; i < before.Length; i++)
                        Check(ReferenceEquals(before[i], after[i]), $"{name}, running {running}: value {i} was replaced");
                }
            }
        }
        finally { w.Close(); }
        Console.WriteLine($"Status tick checks: {count} passed ({language})");
    }
}
