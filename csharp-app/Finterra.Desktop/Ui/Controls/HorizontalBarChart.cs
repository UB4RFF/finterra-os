using System.Globalization;
using System.Windows;
using System.Windows.Media;

namespace Finterra.Desktop.Ui.Controls;

public sealed record HBarItem(string Label, double Value);

/// <summary>Горизонтальные столбцы с одним значением на строку (прибыль по клиентам).</summary>
public sealed class HorizontalBarChart : FrameworkElement
{
    private readonly List<HBarItem> _items;

    public HorizontalBarChart(List<HBarItem> items)
    {
        _items = items;
        Height = Math.Max(120, items.Count * 40 + 20);
        SnapsToDevicePixels = true;
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        var width = double.IsInfinity(availableSize.Width) ? 600 : availableSize.Width;
        return new Size(width, Height);
    }

    protected override void OnRender(DrawingContext dc)
    {
        if (_items.Count == 0) return;
        var w = ActualWidth <= 0 ? 600 : ActualWidth;
        const double labelWidth = 140;
        const double rightPad = 70;
        var plotWidth = Math.Max(40, w - labelWidth - rightPad);

        var maxAbs = Math.Max(1.0, _items.Max(i => Math.Abs(i.Value)));
        var minVal = Math.Min(0, _items.Min(i => i.Value));
        var maxVal = Math.Max(0, _items.Max(i => i.Value));
        var range = Math.Max(1e-9, maxVal - minVal);

        double XOf(double v) => labelWidth + (v - minVal) / range * plotWidth;
        var zeroX = XOf(0);

        var rowH = Height / _items.Count;
        var barH = Math.Min(22, rowH * 0.6);

        for (var i = 0; i < _items.Count; i++)
        {
            var item = _items[i];
            var centerY = rowH * i + rowH / 2;

            var ft = Text(Trim(item.Label, 18), 11, Theme.TextBody);
            dc.DrawText(ft, new Point(labelWidth - ft.Width - 8, centerY - ft.Height / 2));

            var x = XOf(item.Value);
            var left = Math.Min(x, zeroX);
            var barWidth = Math.Max(1, Math.Abs(x - zeroX));
            var brush = item.Value >= 0 ? Theme.Good : Theme.Bad;
            dc.DrawRoundedRectangle(brush, null, new Rect(left, centerY - barH / 2, barWidth, barH), 2, 2);

            var valueText = Text(item.Value.ToString("N0", CultureInfo.GetCultureInfo("ru-RU")), 11, Theme.TextMuted);
            var valueX = item.Value >= 0 ? x + 6 : x - valueText.Width - 6;
            dc.DrawText(valueText, new Point(valueX, centerY - valueText.Height / 2));
        }

        dc.DrawLine(new Pen(Theme.TextFaint, 1), new Point(zeroX, 0), new Point(zeroX, Height));
    }

    private FormattedText Text(string s, double size, Brush brush) => new(
        s, CultureInfo.CurrentCulture, FlowDirection.LeftToRight,
        new Typeface("Segoe UI"), size, brush, VisualTreeHelper.GetDpi(this).PixelsPerDip);

    private static string Trim(string s, int max) => s.Length <= max ? s : s[..max] + "…";
}
