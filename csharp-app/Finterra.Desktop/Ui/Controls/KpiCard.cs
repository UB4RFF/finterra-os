using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Finterra.Desktop.Ui.Controls;

public enum KpiTone { Neutral, Good, Bad, Warn }

public static class KpiCard
{
    public static Border Create(string label, string value, string? sub = null, KpiTone tone = KpiTone.Neutral)
    {
        var brush = tone switch
        {
            KpiTone.Good => Theme.Good,
            KpiTone.Bad => Theme.Bad,
            KpiTone.Warn => Theme.Warn,
            _ => Theme.TextStrong,
        };

        var stack = new StackPanel();
        stack.Children.Add(new TextBlock
        {
            Text = label,
            FontSize = 11,
            FontWeight = FontWeights.Medium,
            Foreground = Theme.TextMuted,
            TextWrapping = TextWrapping.Wrap,
        });
        stack.Children.Add(new TextBlock
        {
            Text = value,
            FontSize = 22,
            FontWeight = FontWeights.SemiBold,
            Foreground = brush,
            Margin = new Thickness(0, 4, 0, 0),
        });
        if (!string.IsNullOrEmpty(sub))
        {
            stack.Children.Add(new TextBlock
            {
                Text = sub,
                FontSize = 11,
                Foreground = Theme.TextMuted,
                Margin = new Thickness(0, 4, 0, 0),
                TextWrapping = TextWrapping.Wrap,
            });
        }

        return Theme.Card(stack);
    }
}
