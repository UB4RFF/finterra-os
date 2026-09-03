using System.Globalization;
using System.Windows;
using System.Windows.Controls;

namespace Finterra.Desktop.Ui.Controls;

/// <summary>Аналог NumberField.tsx: подписанное числовое поле, опционально хранящее долю как проценты.</summary>
public static class NumberField
{
    public static double ParseInvariant(string raw)
    {
        raw = raw.Trim().Replace(',', '.');
        if (raw.Length == 0) return 0;
        return double.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out var v) && double.IsFinite(v)
            ? v
            : 0;
    }

    public static FrameworkElement Create(
        string label,
        double value,
        Action<double> onChange,
        bool asPercent = false,
        string? suffix = null,
        string? hint = null)
    {
        var panel = new StackPanel { Margin = new Thickness(0, 0, 0, 4) };

        panel.Children.Add(new TextBlock
        {
            Text = label,
            FontSize = 12,
            Foreground = Theme.TextMuted,
            Margin = new Thickness(0, 0, 0, 3),
        });

        var row = new DockPanel();

        var displayValue = asPercent ? Math.Round(value * 100, 4) : value;
        var box = Theme.TextInput();
        box.Text = FormatForEdit(displayValue);

        var suffixText = asPercent ? "%" : suffix;
        if (!string.IsNullOrEmpty(suffixText))
        {
            var suffixBlock = new TextBlock
            {
                Text = suffixText,
                FontSize = 11,
                Foreground = Theme.TextMuted,
                Margin = new Thickness(6, 0, 0, 0),
                VerticalAlignment = VerticalAlignment.Center,
            };
            DockPanel.SetDock(suffixBlock, Dock.Right);
            row.Children.Add(suffixBlock);
        }

        box.TextChanged += (_, _) =>
        {
            var raw = ParseInvariant(box.Text);
            var next = asPercent ? raw / 100.0 : raw;
            onChange(next);
        };

        row.Children.Add(box);
        panel.Children.Add(row);

        if (!string.IsNullOrEmpty(hint))
        {
            panel.Children.Add(new TextBlock
            {
                Text = hint,
                FontSize = 10,
                Foreground = Theme.TextFaint,
                Margin = new Thickness(0, 2, 0, 0),
                TextWrapping = TextWrapping.Wrap,
            });
        }

        return panel;
    }

    private static string FormatForEdit(double value)
    {
        if (!double.IsFinite(value)) return "0";
        return value.ToString("0.####", CultureInfo.InvariantCulture);
    }
}
