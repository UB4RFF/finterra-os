using System.Windows;
using System.Windows.Controls;
using Finterra.Desktop.Core;
using Finterra.Desktop.Models;
using Finterra.Desktop.Ui.Controls;

namespace Finterra.Desktop.Ui.Pages;

/// <summary>Карточка клиента с таблицей распределения часов сотрудников — аналог блока в ClientsPage.tsx.</summary>
public sealed class ClientCardView
{
    private readonly FirmStore _store;
    private readonly Client _client;

    private readonly Border _root;
    private TextBlock _hoursLabel = null!, _revenueLabel = null!, _costLabel = null!, _profitLabel = null!, _marginLabel = null!;
    private readonly List<(TimeAllocation Allocation, TextBlock Revenue, TextBlock Cost, TextBlock Profit)> _rows = new();

    public Border Root => _root;

    public ClientCardView(FirmStore store, Client client)
    {
        _store = store;
        _client = client;

        var header = new WrapPanel { Margin = new Thickness(0, 0, 0, 12) };

        var nameBox = Theme.TextInput(200);
        nameBox.FontWeight = FontWeight.FromOpenTypeWeight(600);
        nameBox.Text = _client.Name;
        nameBox.TextChanged += (_, _) => _store.UpdateClient(_client.Id, c => c.Name = nameBox.Text);
        header.Children.Add(nameBox);

        _hoursLabel = MetricLabel();
        _revenueLabel = MetricLabel();
        _costLabel = MetricLabel();
        _profitLabel = MetricLabel();
        _marginLabel = MetricLabel();

        header.Children.Add(LabeledMetric("Часов/мес:", _hoursLabel));
        header.Children.Add(LabeledMetric("Выручка:", _revenueLabel));
        header.Children.Add(LabeledMetric("Себестоимость:", _costLabel));
        header.Children.Add(LabeledMetric("Прибыль:", _profitLabel));
        header.Children.Add(LabeledMetric("Маржа:", _marginLabel));

        var removeBtn = Theme.DangerLink("Удалить клиента", (_, _) => _store.RemoveClient(_client.Id));
        removeBtn.Margin = new Thickness(12, 0, 0, 0);
        header.Children.Add(removeBtn);

        var body = new StackPanel();
        var table = new Grid();
        for (var i = 0; i < 6; i++) table.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        table.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

        AddHeaderRow(table);

        var allocations = _store.State.Allocations.Where(a => a.ClientId == _client.Id).ToList();
        foreach (var a in allocations)
        {
            AddAllocationRow(table, a);
        }
        body.Children.Add(table);

        var addRowBtn = Theme.SecondaryButton("+ Добавить сотрудника на клиента", (_, _) => _store.AddAllocation(_client.Id));
        addRowBtn.Margin = new Thickness(0, 10, 0, 0);
        addRowBtn.HorizontalAlignment = HorizontalAlignment.Left;
        body.Children.Add(addRowBtn);

        var outer = new StackPanel();
        outer.Children.Add(header);
        outer.Children.Add(body);

        _root = Theme.Card(outer);
        _root.Margin = new Thickness(0, 0, 0, 12);

        Recompute();
    }

    private static TextBlock MetricLabel() => new() { FontWeight = FontWeights.SemiBold, Foreground = Theme.TextStrong };

    private static UIElement LabeledMetric(string label, TextBlock valueBlock)
    {
        var panel = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(16, 0, 0, 0) };
        panel.Children.Add(new TextBlock { Text = label, Foreground = Theme.TextMuted, Margin = new Thickness(0, 0, 4, 0), VerticalAlignment = VerticalAlignment.Center });
        valueBlock.VerticalAlignment = VerticalAlignment.Center;
        panel.Children.Add(valueBlock);
        return panel;
    }

    private static void AddHeaderRow(Grid grid)
    {
        var r = grid.RowDefinitions.Count;
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        string[] labels = { "Сотрудник", "Часов/мес", "Ставка, руб/ч", "Выручка", "Себестоимость", "Прибыль", "" };
        for (var c = 0; c < labels.Length; c++)
        {
            var tb = new TextBlock { Text = labels[c], FontSize = 11, FontWeight = FontWeights.SemiBold, Foreground = Theme.TextMuted, Margin = new Thickness(0, 0, 10, 6) };
            Grid.SetRow(tb, r);
            Grid.SetColumn(tb, c);
            grid.Children.Add(tb);
        }
    }

    private void AddAllocationRow(Grid grid, TimeAllocation a)
    {
        var r = grid.RowDefinitions.Count;
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

        var employees = _store.State.Employees;
        var combo = Theme.Dropdown();
        combo.ItemsSource = employees.Select(e => e.Name).ToList();
        combo.SelectedIndex = employees.FindIndex(e => e.Id == a.EmployeeId);
        combo.SelectionChanged += (_, _) =>
        {
            if (combo.SelectedIndex < 0) return;
            _store.UpdateAllocation(a.Id, al => al.EmployeeId = employees[combo.SelectedIndex].Id);
        };
        PlaceCell(grid, r, 0, combo);

        var hoursBox = Theme.TextInput(80);
        hoursBox.Text = a.HoursPerMonth.ToString("0.##");
        hoursBox.TextChanged += (_, _) => _store.UpdateAllocation(a.Id, al => al.HoursPerMonth = NumberField.ParseInvariant(hoursBox.Text));
        PlaceCell(grid, r, 1, hoursBox);

        var rateBox = Theme.TextInput(90);
        rateBox.Text = a.RateOverride?.ToString("0.##") ?? "";
        rateBox.TextChanged += (_, _) =>
        {
            var raw = rateBox.Text.Trim();
            _store.UpdateAllocation(a.Id, al => al.RateOverride = raw.Length == 0 ? null : NumberField.ParseInvariant(raw));
        };
        PlaceCell(grid, r, 2, rateBox);

        var revenueLabel = new TextBlock { Foreground = Theme.TextStrong, VerticalAlignment = VerticalAlignment.Center };
        PlaceCell(grid, r, 3, revenueLabel);

        var costLabel = new TextBlock { Foreground = Theme.TextMuted, VerticalAlignment = VerticalAlignment.Center };
        PlaceCell(grid, r, 4, costLabel);

        var profitLabel = new TextBlock { VerticalAlignment = VerticalAlignment.Center };
        PlaceCell(grid, r, 5, profitLabel);

        var removeBtn = Theme.DangerLink("удалить", (_, _) => _store.RemoveAllocation(a.Id));
        PlaceCell(grid, r, 6, removeBtn);

        _rows.Add((a, revenueLabel, costLabel, profitLabel));
    }

    private static void PlaceCell(Grid grid, int row, int col, UIElement el)
    {
        if (el is FrameworkElement fe) fe.Margin = new Thickness(0, 3, 10, 3);
        Grid.SetRow(el, row);
        Grid.SetColumn(el, col);
        grid.Children.Add(el);
    }

    public void Recompute()
    {
        var bundle = EconomicsBundle.Build(_store.State);
        bundle.ClientEconomics.TryGetValue(_client.Id, out var econ);

        _hoursLabel.Text = $"{econ?.TotalHours ?? 0:0.0}";
        _revenueLabel.Text = Format.Money(econ?.Revenue ?? 0);
        _costLabel.Text = Format.Money(econ?.Cost ?? 0);
        var profit = econ?.Profit ?? 0;
        _profitLabel.Text = Format.Money(profit);
        _profitLabel.Foreground = profit >= 0 ? Theme.Good : Theme.Bad;
        _marginLabel.Text = Format.Percent(econ?.Margin ?? 0, 1);

        foreach (var (allocation, revenueLabel, costLabel, profitLabel) in _rows)
        {
            var emp = _store.State.Employees.FirstOrDefault(e => e.Id == allocation.EmployeeId);
            var costPerHour = bundle.EmployeeEconomics.TryGetValue(allocation.EmployeeId, out var e2) ? e2.CostPerHourAtTarget : 0;
            var rate = allocation.RateOverride ?? emp?.BillingRate ?? 0;
            var revenue = rate * allocation.HoursPerMonth;
            var cost = costPerHour * allocation.HoursPerMonth;
            revenueLabel.Text = Format.Money(revenue);
            costLabel.Text = Format.Money(cost);
            var rowProfit = revenue - cost;
            profitLabel.Text = Format.Money(rowProfit);
            profitLabel.Foreground = rowProfit >= 0 ? Theme.Good : Theme.Bad;
        }
    }
}
