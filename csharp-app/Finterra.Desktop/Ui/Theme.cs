using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace Finterra.Desktop.Ui;

/// <summary>Общая палитра и фабрики контролов — приблизительный аналог Tailwind-классов оригинала.</summary>
public static class Theme
{
    public static readonly Brush PageBg = Brush(0xF1, 0xF5, 0xF9);
    public static readonly Brush CardBg = Brushes.White;
    public static readonly Brush BorderColor = Brush(0xE2, 0xE8, 0xF0);
    public static readonly Brush TextStrong = Brush(0x0F, 0x17, 0x2A);
    public static readonly Brush TextBody = Brush(0x33, 0x41, 0x55);
    public static readonly Brush TextMuted = Brush(0x64, 0x74, 0x8B);
    public static readonly Brush TextFaint = Brush(0x94, 0xA3, 0xB8);

    public static readonly Brush Accent = Brush(0x4F, 0x46, 0xE5);
    public static readonly Brush AccentHover = Brush(0x63, 0x66, 0xF1);
    public static readonly Brush Good = Brush(0x05, 0x96, 0x69);
    public static readonly Brush Bad = Brush(0xE1, 0x1D, 0x48);
    public static readonly Brush Warn = Brush(0xD9, 0x77, 0x06);
    public static readonly Brush Neutral2 = Brush(0x94, 0xA3, 0xB8);

    private static SolidColorBrush Brush(byte r, byte g, byte b)
    {
        var brush = new SolidColorBrush(Color.FromRgb(r, g, b));
        brush.Freeze();
        return brush;
    }

    public static Border Card(UIElement content, Thickness? padding = null)
    {
        return new Border
        {
            Background = CardBg,
            BorderBrush = BorderColor,
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(10),
            Padding = padding ?? new Thickness(16),
            Child = content,
            Effect = null,
        };
    }

    public static TextBlock SectionTitle(string text) => new()
    {
        Text = text,
        FontSize = 12,
        FontWeight = FontWeights.SemiBold,
        Foreground = TextMuted,
        Margin = new Thickness(0, 0, 0, 8),
    };

    public static TextBlock CardTitle(string text) => new()
    {
        Text = text,
        FontSize = 13,
        FontWeight = FontWeights.SemiBold,
        Foreground = TextBody,
        Margin = new Thickness(0, 0, 0, 8),
    };

    public static Button PrimaryButton(string text, RoutedEventHandler onClick)
    {
        var btn = new Button
        {
            Content = text,
            Padding = new Thickness(12, 6, 12, 6),
            Background = Accent,
            Foreground = Brushes.White,
            BorderThickness = new Thickness(0),
            FontSize = 13,
            FontWeight = FontWeights.Medium,
            Cursor = Cursors.Hand,
        };
        StyleRoundedButton(btn);
        btn.Click += onClick;
        return btn;
    }

    public static Button SecondaryButton(string text, RoutedEventHandler onClick)
    {
        var btn = new Button
        {
            Content = text,
            Padding = new Thickness(12, 6, 12, 6),
            Background = Brushes.White,
            Foreground = TextBody,
            BorderBrush = Theme.BorderColor,
            BorderThickness = new Thickness(1),
            FontSize = 13,
            Cursor = Cursors.Hand,
        };
        StyleRoundedButton(btn);
        btn.Click += onClick;
        return btn;
    }

    public static Button DangerLink(string text, RoutedEventHandler onClick)
    {
        var btn = new Button
        {
            Content = text,
            Padding = new Thickness(8, 4, 8, 4),
            Background = Brushes.Transparent,
            Foreground = Bad,
            BorderThickness = new Thickness(0),
            FontSize = 12,
            Cursor = Cursors.Hand,
        };
        StyleRoundedButton(btn);
        btn.Click += onClick;
        return btn;
    }

    private static void StyleRoundedButton(Button btn)
    {
        var template = new ControlTemplate(typeof(Button));
        var borderFactory = new FrameworkElementFactory(typeof(Border));
        borderFactory.SetValue(Border.BackgroundProperty, new System.Windows.Data.Binding("Background") { RelativeSource = System.Windows.Data.RelativeSource.TemplatedParent });
        borderFactory.SetValue(Border.BorderBrushProperty, new System.Windows.Data.Binding("BorderBrush") { RelativeSource = System.Windows.Data.RelativeSource.TemplatedParent });
        borderFactory.SetValue(Border.BorderThicknessProperty, new System.Windows.Data.Binding("BorderThickness") { RelativeSource = System.Windows.Data.RelativeSource.TemplatedParent });
        borderFactory.SetValue(Border.CornerRadiusProperty, new CornerRadius(6));
        borderFactory.SetValue(Border.PaddingProperty, new System.Windows.Data.Binding("Padding") { RelativeSource = System.Windows.Data.RelativeSource.TemplatedParent });
        var contentFactory = new FrameworkElementFactory(typeof(ContentPresenter));
        contentFactory.SetValue(ContentPresenter.HorizontalAlignmentProperty, HorizontalAlignment.Center);
        contentFactory.SetValue(ContentPresenter.VerticalAlignmentProperty, VerticalAlignment.Center);
        borderFactory.AppendChild(contentFactory);
        template.VisualTree = borderFactory;
        btn.Template = template;
    }

    public static TextBox TextInput(double minWidth = 100)
    {
        return new TextBox
        {
            MinWidth = minWidth,
            Padding = new Thickness(6, 5, 6, 5),
            BorderBrush = BorderColor,
            BorderThickness = new Thickness(1),
            Background = Brushes.White,
            Foreground = TextStrong,
            FontSize = 13,
            VerticalContentAlignment = VerticalAlignment.Center,
        };
    }

    public static CheckBox CheckboxInput()
    {
        return new CheckBox
        {
            VerticalAlignment = VerticalAlignment.Center,
            HorizontalAlignment = HorizontalAlignment.Center,
        };
    }

    public static ComboBox Dropdown()
    {
        return new ComboBox
        {
            Padding = new Thickness(6, 5, 6, 5),
            FontSize = 13,
            MinWidth = 140,
        };
    }
}
