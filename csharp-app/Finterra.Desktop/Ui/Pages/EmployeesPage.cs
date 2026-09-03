using System.Windows;
using System.Windows.Controls;
using Finterra.Desktop.Core;

namespace Finterra.Desktop.Ui.Pages;

public sealed class EmployeesPage : IPage
{
    private readonly FirmStore _store;
    private readonly ContentControl _container = new();
    private List<EmployeeCardView> _cards = new();

    public EmployeesPage(FirmStore store)
    {
        _store = store;
        Rebuild();
    }

    public FrameworkElement Root => _container;

    public void RecomputeOnly()
    {
        foreach (var card in _cards) card.Recompute();
    }

    public void Rebuild()
    {
        var state = _store.State;
        _cards = new List<EmployeeCardView>();

        var root = new StackPanel();

        var header = new DockPanel { Margin = new Thickness(0, 0, 0, 12) };
        var addBtn = Theme.PrimaryButton("+ Добавить сотрудника", (_, _) => _store.AddEmployee());
        DockPanel.SetDock(addBtn, Dock.Right);
        header.Children.Add(addBtn);
        header.Children.Add(new TextBlock
        {
            Text = $"Сотрудники ({state.Employees.Count})",
            FontSize = 12,
            FontWeight = FontWeights.SemiBold,
            Foreground = Theme.TextMuted,
            VerticalAlignment = VerticalAlignment.Center,
        });
        root.Children.Add(header);

        if (state.Employees.Count == 0)
        {
            root.Children.Add(new Border
            {
                BorderBrush = Theme.TextFaint,
                BorderThickness = new Thickness(1),
                Padding = new Thickness(16),
                Child = new TextBlock
                {
                    Text = "Пока нет ни одного сотрудника. Добавьте первого, чтобы увидеть расчёт себестоимости.",
                    Foreground = Theme.TextMuted,
                    TextAlignment = TextAlignment.Center,
                    TextWrapping = TextWrapping.Wrap,
                },
            });
        }

        foreach (var e in state.Employees)
        {
            var card = new EmployeeCardView(_store, e);
            _cards.Add(card);
            root.Children.Add(card.Root);
        }

        var scroll = new ScrollViewer { Content = root, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
        _container.Content = scroll;
    }
}
