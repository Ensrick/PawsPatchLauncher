using System.Windows.Media;

namespace PawsPatchLauncher;

// For code on the one-second status tick. WPF redraws a control whenever it gets a new brush
// object, even in the same color, and that redraw once a second can stall DWM for the whole desktop.
internal static class StableBrushes
{
    private static readonly Dictionary<string, SolidColorBrush> Brushes = new(StringComparer.OrdinalIgnoreCase);

    internal static SolidColorBrush Of(string color)
    {
        if (Brushes.TryGetValue(color, out var brush)) return brush;
        brush = new SolidColorBrush((Color)ColorConverter.ConvertFromString(color));
        brush.Freeze();
        return Brushes[color] = brush;
    }
}
