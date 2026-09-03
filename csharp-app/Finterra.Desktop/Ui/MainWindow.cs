using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Finterra.Desktop.Core;
using Finterra.Desktop.Ui.Pages;

namespace Finterra.Desktop.Ui;

public sealed class MainWindow : Window
{
    private readonly FirmStore _store = new();
    private readonly List<IPage> _pages = new();
    private TextBlock _firmNameLabel = null!;

    public MainWindow()
    {
        Title = "Экономика бухгалтерской фирмы — Finterra";
        Width = 1180;
        Height = 800;
        MinWidth = 860;
        MinHeight = 560;
        Background = Theme.PageBg;
        FontFamily = new FontFamily("Segoe UI");

        var outer = new DockPanel();

        outer.Children.Add(BuildHeader());

        var dashboard = new DashboardPage(_store);
        var employees = new EmployeesPage(_store);
        var clients = new ClientsPage(_store);
        var overhead = new OverheadPage(_store);
        _pages.AddRange(new IPage[] { dashboard, employees, clients, overhead });

        var tabs = new TabControl
        {
            Margin = new Thickness(16),
            Background = Brushes.Transparent,
            BorderThickness = new Thickness(0),
        };
        tabs.Items.Add(new TabItem { Header = "Обзор", Content = dashboard.Root });
        tabs.Items.Add(new TabItem { Header = "Сотрудники", Content = employees.Root });
        tabs.Items.Add(new TabItem { Header = "Клиенты", Content = clients.Root });
        tabs.Items.Add(new TabItem { Header = "Накладные расходы", Content = overhead.Root });

        outer.Children.Add(tabs);
        Content = outer;

        _store.StructureChanged += () =>
        {
            foreach (var page in _pages) page.Rebuild();
            _firmNameLabel.Text = _store.State.Settings.Name;
        };
        _store.ValuesChanged += () =>
        {
            foreach (var page in _pages) page.RecomputeOnly();
            _firmNameLabel.Text = _store.State.Settings.Name;
        };
    }

    private UIElement BuildHeader()
    {
        var header = new Border
        {
            Background = Brushes.White,
            BorderBrush = Theme.BorderColor,
            BorderThickness = new Thickness(0, 0, 0, 1),
            Padding = new Thickness(20, 14, 20, 14),
        };
        DockPanel.SetDock(header, Dock.Top);

        var row = new DockPanel();

        var titleStack = new StackPanel();
        titleStack.Children.Add(new TextBlock
        {
            Text = "Экономика бухгалтерской фирмы",
            FontSize = 16,
            FontWeight = FontWeights.SemiBold,
            Foreground = Theme.TextStrong,
        });
        _firmNameLabel = new TextBlock
        {
            Text = _store.State.Settings.Name,
            FontSize = 12,
            Foreground = Theme.TextMuted,
            Margin = new Thickness(0, 2, 0, 0),
        };
        titleStack.Children.Add(_firmNameLabel);

        var resetBtn = Theme.SecondaryButton("Сбросить к демо-данным", (_, _) =>
        {
            var result = MessageBox.Show(
                "Сбросить все данные к демо-примеру? Текущие изменения будут потеряны.",
                "Подтверждение",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);
            if (result == MessageBoxResult.Yes) _store.ResetToDemo();
        });
        resetBtn.HorizontalAlignment = HorizontalAlignment.Right;
        resetBtn.VerticalAlignment = VerticalAlignment.Center;
        DockPanel.SetDock(resetBtn, Dock.Right);
        // Пристыкованные к краю элементы DockPanel должны добавляться раньше "заполняющего" —
        // иначе он окажется последним и растянется на всё пространство, игнорируя Dock.
        row.Children.Add(resetBtn);
        row.Children.Add(titleStack);

        header.Child = row;
        return header;
    }
}
