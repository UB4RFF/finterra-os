using System.Globalization;
using System.Windows;
using System.Windows.Media;

namespace Finterra.Desktop.Ui.Controls;

public sealed record LineSeries(string Name, Brush Color, List<Point> Points);

/// <summary>Две линии на независимых Y-осях (себестоимость часа / прибыль) от загрузки, как в EmployeeCard.</summary>
public sealed class LineChart : FrameworkElement
{
    private readonly List<double> _xValues;
    private readonly LineSeries _left;
    private readonly LineSeries _right;

    public LineChart(List<double> xValuesPercent, LineSeries left, LineSeries right)
    {
        _xValues = xValuesPercent;
        _left = left;
        _right = right;
        Height = 240;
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
        if (_xValues.Count < 2) return;

        const double leftAxisW = 60;
        const double rightAxisW = 60;
        const double bottomAxisH = 24;
        const double topPad = 24;
        var plotLeft = leftAxisW;
        var plotRight = w - rightAxisW;
        var plotTop = topPad;
        var plotBottom = h - bottomAxisH;
        var plotW = Math.Max(10, plotRight - plotLeft);
        var plotH = Math.Max(10, plotBottom - plotTop);

        var leftMax = Math.Max(1.0, _left.Points.Max(p => p.Y));
        var leftMin = Math.Min(0, _left.Points.Min(p => p.Y));
        var rightMax = Math.Max(1.0, _right.Points.Max(p => p.Y));
        var rightMin = Math.Min(0, _right.Points.Min(p => p.Y));

        var xMin = _xValues[0];
        var xMax = _xValues[^1];

        double XOf(double x) => plotLeft + (x - xMin) / (xMax - xMin) * plotW;
        double YLeftOf(double v) => plotBottom - (v - leftMin) / (leftMax - leftMin) * plotH;
        double YRightOf(double v) => plotBottom - (v - rightMin) / (rightMax - rightMin) * plotH;

        var gridPen = new Pen(Theme.BorderColor, 1);
        for (var i = 0; i <= 4; i++)
        {
            var y = plotTop + plotH * i / 4.0;
            dc.DrawLine(gridPen, new Point(plotLeft, y), new Point(plotRight, y));
        }

        // Ноль правой оси (прибыль)
        var zeroRightY = YRightOf(0);
        dc.DrawLine(new Pen(Theme.TextFaint, 1) { DashStyle = DashStyles.Dash }, new Point(plotLeft, zeroRightY), new Point(plotRight, zeroRightY));

        DrawSeries(dc, _left.Points, XOf, YLeftOf, _left.Color);
        DrawSeries(dc, _right.Points, XOf, YRightOf, _right.Color);

        for (var i = 0; i < _xValues.Count; i += 2)
        {
            var x = XOf(_xValues[i]);
            var ft = Text($"{_xValues[i]:0}%", 10, Theme.TextMuted);
            dc.DrawText(ft, new Point(x - ft.Width / 2, plotBottom + 4));
        }

        var leftLabel = Text(_left.Name, 11, _left.Color);
        dc.DrawText(leftLabel, new Point(plotLeft, 4));
        var rightLabel = Text(_right.Name, 11, _right.Color);
        dc.DrawText(rightLabel, new Point(plotRight - rightLabel.Width, 4));
    }

    private static void DrawSeries(DrawingContext dc, List<Point> points, Func<double, double> xOf, Func<double, double> yOf, Brush color)
    {
        var geo = new StreamGeometry();
        using (var ctx = geo.Open())
        {
            var first = true;
            foreach (var p in points)
            {
                var pt = new Point(xOf(p.X), yOf(p.Y));
                if (first) { ctx.BeginFigure(pt, false, false); first = false; }
                else ctx.LineTo(pt, true, false);
            }
        }
        geo.Freeze();
        dc.DrawGeometry(null, new Pen(color, 2), geo);
    }

    private FormattedText Text(string s, double size, Brush brush) => new(
        s, CultureInfo.CurrentCulture, FlowDirection.LeftToRight,
        new Typeface("Segoe UI"), size, brush, VisualTreeHelper.GetDpi(this).PixelsPerDip);
}
