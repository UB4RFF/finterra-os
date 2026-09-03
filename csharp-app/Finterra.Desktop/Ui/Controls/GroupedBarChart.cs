using System.Globalization;
using System.Windows;
using System.Windows.Media;

namespace Finterra.Desktop.Ui.Controls;

public sealed record BarGroup(string Label, double CostValue, double ProfitValue);

/// <summary>Вертикальные парные столбцы: серая себестоимость + прибыль (зелёная/красная), как на дашборде.</summary>
public sealed class GroupedBarChart : FrameworkElement
{
    private readonly List<BarGroup> _groups;
    private readonly Func<double, string> _formatValue;

    public GroupedBarChart(List<BarGroup> groups, Func<double, string> formatValue)
    {
        _groups = groups;
        _formatValue = formatValue;
        Height = 280;
        SnapsToDevicePixels = true;
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        var width = double.IsInfinity(availableSize.Width) ? 600 : availableSize.Width;
        return new Size(width, Height);
    }

    protected override void OnRender(DrawingContext dc)
    {
        var w = ActualWidth <= 0 ? 600 : ActualWidth;
        var h = Height;
        if (_groups.Count == 0)
        {
            return;
        }

        const double bottomAxis = 28;
        const double topPad = 12;
        const double legendH = 20;
        var plotTop = topPad + legendH;
        var plotBottom = h - bottomAxis;
        var plotHeight = plotBottom - plotTop;

        var maxAbs = Math.Max(1.0, _groups.SelectMany(g => new[] { Math.Abs(g.CostValue), Math.Abs(g.ProfitValue) }).Max());
        var minVal = Math.Min(0, _groups.Min(g => Math.Min(g.CostValue, g.ProfitValue)));
        var maxVal = Math.Max(0, _groups.Max(g => Math.Max(g.CostValue, g.ProfitValue)));
        if (maxVal - minVal < 1e-9) { maxVal = maxAbs; minVal = 0; }
        var range = maxVal - minVal;

        double YOf(double v) => plotBottom - (v - minVal) / range * plotHeight;
        var zeroY = YOf(0);

        var gridPen = new Pen(Theme.BorderColor, 1);
        for (var i = 0; i <= 4; i++)
        {
            var y = plotTop + plotHeight * i / 4.0;
            dc.DrawLine(gridPen, new Point(0, y), new Point(w, y));
        }

        // Легенда
        DrawLegendSwatch(dc, 0, 2, Theme.Neutral2, "Себестоимость");
        DrawLegendSwatch(dc, 150, 2, Theme.Good, "Прибыль");

        var groupWidth = w / _groups.Count;
        var barWidth = Math.Min(28, groupWidth / 3.2);

        for (var i = 0; i < _groups.Count; i++)
        {
            var g = _groups[i];
            var centerX = groupWidth * i + groupWidth / 2;

            DrawBar(dc, centerX - barWidth - 2, barWidth, YOf(g.CostValue), zeroY, Theme.Neutral2);
            DrawBar(dc, centerX + 2, barWidth, YOf(g.ProfitValue), zeroY, g.ProfitValue >= 0 ? Theme.Good : Theme.Bad);

            var label = Trim(g.Label, 10);
            var ft = Text(label, 10, Theme.TextMuted);
            dc.DrawText(ft, new Point(centerX - ft.Width / 2, plotBottom + 4));
        }

        dc.DrawLine(new Pen(Theme.TextFaint, 1), new Point(0, zeroY), new Point(w, zeroY));
    }

    private void DrawBar(DrawingContext dc, double x, double width, double yValue, double zeroY, Brush brush)
    {
        var top = Math.Min(yValue, zeroY);
        var bottom = Math.Max(yValue, zeroY);
        var rect = new Rect(x, top, width, Math.Max(1, bottom - top));
        dc.DrawRoundedRectangle(brush, null, rect, 2, 2);
    }

    private void DrawLegendSwatch(DrawingContext dc, double x, double y, Brush brush, string label)
    {
        dc.DrawRectangle(brush, null, new Rect(x, y + 4, 10, 10));
        var ft = Text(label, 11, Theme.TextBody);
        dc.DrawText(ft, new Point(x + 14, y));
    }

    private FormattedText Text(string s, double size, Brush brush) => new(
        s, CultureInfo.CurrentCulture, FlowDirection.LeftToRight,
        new Typeface("Segoe UI"), size, brush, VisualTreeHelper.GetDpi(this).PixelsPerDip);

    private static string Trim(string s, int max) => s.Length <= max ? s : s[..max] + "…";
}
