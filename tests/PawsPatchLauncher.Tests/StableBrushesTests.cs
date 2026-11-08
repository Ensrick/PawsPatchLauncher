using System.Windows.Media;
using PawsPatchLauncher;

internal static class StableBrushesTests
{
    internal static int Run()
    {
        var n = 0;
        void Check(bool value) { if (!value) throw new Exception("Stable brush test failed: " + n); n++; }
        var brush = StableBrushes.Of("#FF9D9D");
        Check(ReferenceEquals(brush, StableBrushes.Of("#FF9D9D")));
        Check(ReferenceEquals(brush, StableBrushes.Of("#ff9d9d")));
        Check(!ReferenceEquals(brush, StableBrushes.Of("#A9B7CB")));
        Check(brush.IsFrozen);
        Check(brush.Color == (Color)ColorConverter.ConvertFromString("#FF9D9D"));
        return n;
    }
}
