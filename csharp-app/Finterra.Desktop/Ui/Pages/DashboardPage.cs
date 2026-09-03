using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using Finterra.Desktop.Core;
using Finterra.Desktop.Models;
using Finterra.Desktop.Ui.Controls;

namespace Finterra.Desktop.Ui.Pages;

public sealed class DashboardPage : IPage
{
    private readonly FirmStore _store;
    private readonly ContentControl _container = new();

    public DashboardPage(FirmStore store)
    {
        _store = store;
        Rebuild();
    }

    public FrameworkElement Root => _container;

    public void RecomputeOnly() => Rebuild();

    public void Rebuild()
    {
        var state = _store.State;
        var bundle = EconomicsBundle.Build(state);
        var firm = bundle.Firm;

        var root = new StackPanel { Margin = new Thickness(0, 0, 0, 24) };

        root.Children.Add(Theme.SectionTitle("Факт (по загруженным клиентам и часам)"));
        var factGrid = new UniformGrid { Columns = 3, Margin = new Thickness(0, 0, 0, 20) };
        AddCell(factGrid, KpiCard.Create("Выручка", Format.Money(firm.TotalActualRevenue)));
        AddCell(factGrid, KpiCard.Create("Полная себестоимость команды", Format.Money(firm.TotalActualCost), "ФОТ + взносы + доп.расходы + накладные"));
        AddCell(factGrid, KpiCard.Create("Прибыль", Format.Money(firm.TotalActualProfit), tone: firm.TotalActualProfit >= 0 ? KpiTone.Good : KpiTone.Bad));
        AddCell(factGrid, KpiCard.Create("Рентабельность", Format.Percent(firm.ActualMargin, 1), tone: firm.ActualMargin >= 0.2 ? KpiTone.Good : firm.ActualMargin >= 0 ? KpiTone.Warn : KpiTone.Bad));
        AddCell(factGrid, KpiCard.Create("Фактическая загрузка", Format.Percent(firm.AvgActualUtilization, 1), $"{firm.TotalActualBillableHours:0} ч из {firm.TotalAvailableHours:0} доступных"));
        AddCell(factGrid, KpiCard.Create("Накладные расходы фирмы", Format.Money(firm.TotalOverhead)));
        root.Children.Add(factGrid);

        root.Children.Add(Theme.SectionTitle("План (при целевой загрузке по каждому сотруднику)"));
        var planGrid = new UniformGrid { Columns = 4, Margin = new Thickness(0, 0, 0, 20) };
        AddCell(planGrid, KpiCard.Create("Плановая выручка", Format.Money(firm.TotalRevenueAtTarget)));
        AddCell(planGrid, KpiCard.Create("Плановая прибыль", Format.Money(firm.TotalProfitAtTarget)));
        AddCell(planGrid, KpiCard.Create("Плановая рентабельность", Format.Percent(firm.MarginAtTarget, 1)));
        AddCell(planGrid, KpiCard.Create("Средняя целевая загрузка", Format.Percent(firm.AvgTargetUtilization, 1)));
        root.Children.Add(planGrid);

        var groups = state.Employees.Select(e =>
        {
            bundle.EmployeeEconomics.TryGetValue(e.Id, out var econ);
            return new BarGroup(e.Name.Split(' ')[0], Math.Round(econ?.FullyLoadedMonthlyCost ?? 0), Math.Round(econ?.ProfitAtTarget ?? 0));
        }).ToList();
        var chartCard = new StackPanel();
        chartCard.Children.Add(Theme.CardTitle("Прибыль и себестоимость по сотрудникам (при плановой загрузке)"));
        chartCard.Children.Add(new GroupedBarChart(groups, Format.Money));
        var chartCardBorder = Theme.Card(chartCard);
        chartCardBorder.Margin = new Thickness(0, 0, 0, 16);
        root.Children.Add(chartCardBorder);

        var clientItems = state.Clients.Select(c =>
        {
            bundle.ClientEconomics.TryGetValue(c.Id, out var econ);
            return new HBarItem(c.Name, Math.Round(econ?.Profit ?? 0));
        }).ToList();
        var clientChartCard = new StackPanel();
        clientChartCard.Children.Add(Theme.CardTitle("Прибыль по клиентам (факт)"));
        clientChartCard.Children.Add(new HorizontalBarChart(clientItems));
        var clientChartBorder = Theme.Card(clientChartCard);
        clientChartBorder.Margin = new Thickness(0, 0, 0, 16);
        root.Children.Add(clientChartBorder);

        var tableCard = new StackPanel();
        tableCard.Children.Add(Theme.CardTitle("Минимальная выработка по сотрудникам"));
        var table = BuildBreakEvenTable(state.Employees, bundle);
        tableCard.Children.Add(table);
        root.Children.Add(Theme.Card(tableCard));

        var scroll = new ScrollViewer { Content = root, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
        _container.Content = scroll;
    }

    private static void AddCell(UniformGrid grid, UIElement el)
    {
        var wrapper = new Border { Margin = new Thickness(4), Child = el };
        grid.Children.Add(wrapper);
    }

    private static DataGrid BuildBreakEvenTable(List<Employee> employees, EconomicsBundle bundle)
    {
        var grid = new DataGrid
        {
            AutoGenerateColumns = false,
            IsReadOnly = true,
            CanUserAddRows = false,
            CanUserResizeRows = false,
            HeadersVisibility = DataGridHeadersVisibility.Column,
            GridLinesVisibility = DataGridGridLinesVisibility.Horizontal,
            HorizontalGridLinesBrush = Theme.BorderColor,
            RowBackground = System.Windows.Media.Brushes.White,
            BorderThickness = new Thickness(0),
            FontSize = 12,
        };

        grid.Columns.Add(new DataGridTextColumn { Header = "Сотрудник", Binding = new System.Windows.Data.Binding("Name"), Width = 180 });
        grid.Columns.Add(new DataGridTextColumn { Header = "Роль", Binding = new System.Windows.Data.Binding("Role"), Width = 150 });
        grid.Columns.Add(new DataGridTextColumn { Header = "Себестоимость часа", Binding = new System.Windows.Data.Binding("CostPerHour"), Width = 140 });
        grid.Columns.Add(new DataGridTextColumn { Header = "Безубыточность, ч/мес", Binding = new System.Windows.Data.Binding("BreakEvenHours"), Width = 160 });
        grid.Columns.Add(new DataGridTextColumn { Header = "Безубыточность, загрузка", Binding = new System.Windows.Data.Binding("BreakEvenUtil"), Width = 170 });
        grid.Columns.Add(new DataGridTextColumn { Header = "Часы на целевую маржу", Binding = new System.Windows.Data.Binding("MarginHours"), Width = 160 });
        grid.Columns.Add(new DataGridTextColumn { Header = "Рекоменд. ставка", Binding = new System.Windows.Data.Binding("RecommendedRate"), Width = 140 });

        var rows = employees.Select(e =>
        {
            bundle.EmployeeEconomics.TryGetValue(e.Id, out var econ);
            var overBudget = (econ?.BreakEvenUtilization ?? 0) > 1;
            return new
            {
                e.Name,
                e.Role,
                CostPerHour = Format.MoneyPerHour(econ?.CostPerHourAtTarget ?? 0),
                BreakEvenHours = $"{econ?.BreakEvenHours ?? 0:0.0} ч",
                BreakEvenUtil = Format.Percent(econ?.BreakEvenUtilization ?? 0, 1) + (overBudget ? " ⚠" : ""),
                MarginHours = $"{econ?.HoursForTargetMargin ?? 0:0.0} ч",
                RecommendedRate = Format.MoneyPerHour(econ?.RecommendedRate ?? 0),
            };
        }).ToList();

        grid.ItemsSource = rows;
        return grid;
    }
}
