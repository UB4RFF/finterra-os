using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using Finterra.Desktop.Core;
using Finterra.Desktop.Models;
using Finterra.Desktop.Ui.Controls;

namespace Finterra.Desktop.Ui.Pages;

/// <summary>Одна карточка сотрудника — аналог EmployeeCard.tsx.</summary>
public sealed class EmployeeCardView
{
    private readonly FirmStore _store;
    private readonly Employee _employee;

    private readonly Border _root;
    private readonly StackPanel _computedMiddle = new();
    private readonly StackPanel _computedRight = new();
    private readonly Border _warningBanner;
    private readonly ContentControl _chartHost = new();
    private readonly Button _toggleChartBtn;
    private bool _expanded;

    private TextBlock RowStd = null!, RowAvail = null!, RowPayroll = null!, RowDirect = null!, RowOverhead = null!,
        RowFlmc = null!, RowBillable = null!,
        RowCostAtTarget = null!, RowCostFull = null!, RowBreakEven = null!, RowMarginHours = null!,
        RowRecRate = null!, RowProfit = null!, RowMargin = null!;

    public Border Root => _root;

    public EmployeeCardView(FirmStore store, Employee employee)
    {
        _store = store;
        _employee = employee;

        var headerRow = new DockPanel { Margin = new Thickness(0, 0, 0, 12) };

        var removeBtn = Theme.DangerLink("Удалить", (_, _) => _store.RemoveEmployee(_employee.Id));
        DockPanel.SetDock(removeBtn, Dock.Right);
        headerRow.Children.Add(removeBtn);

        _toggleChartBtn = Theme.SecondaryButton("График по загрузке", (_, _) => ToggleChart());
        _toggleChartBtn.Margin = new Thickness(0, 0, 8, 0);
        DockPanel.SetDock(_toggleChartBtn, Dock.Right);
        headerRow.Children.Add(_toggleChartBtn);

        var namesPanel = new WrapPanel();
        var nameBox = Theme.TextInput(180);
        nameBox.FontWeight = FontWeights.SemiBold;
        nameBox.Text = _employee.Name;
        nameBox.TextChanged += (_, _) => _store.UpdateEmployee(_employee.Id, e => e.Name = nameBox.Text);
        namesPanel.Children.Add(nameBox);

        var roleBox = Theme.TextInput(160);
        roleBox.Margin = new Thickness(8, 0, 0, 0);
        roleBox.Foreground = Theme.TextMuted;
        roleBox.Text = _employee.Role;
        roleBox.TextChanged += (_, _) => _store.UpdateEmployee(_employee.Id, e => e.Role = roleBox.Text);
        namesPanel.Children.Add(roleBox);
        headerRow.Children.Add(namesPanel);

        var body = new Grid();
        body.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        body.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        body.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

        var inputsCol = BuildInputsColumn();
        Grid.SetColumn(inputsCol, 0);
        body.Children.Add(inputsCol);

        var midBox = new Border
        {
            Background = new SolidColorBrush(Color.FromRgb(0xF8, 0xFA, 0xFC)),
            CornerRadius = new CornerRadius(8),
            Padding = new Thickness(12),
            Margin = new Thickness(8, 0, 8, 0),
            Child = _computedMiddle,
        };
        Grid.SetColumn(midBox, 1);
        body.Children.Add(midBox);

        var rightBox = new Border
        {
            Background = new SolidColorBrush(Color.FromRgb(0xF8, 0xFA, 0xFC)),
            CornerRadius = new CornerRadius(8),
            Padding = new Thickness(12),
            Child = _computedRight,
        };
        Grid.SetColumn(rightBox, 2);
        body.Children.Add(rightBox);

        BuildComputedRows();

        _warningBanner = new Border
        {
            Background = new SolidColorBrush(Color.FromRgb(0xFF, 0xFB, 0xEB)),
            BorderBrush = new SolidColorBrush(Color.FromRgb(0xFD, 0xE6, 0x8A)),
            BorderThickness = new Thickness(0, 1, 0, 0),
            Padding = new Thickness(12, 8, 12, 8),
            Margin = new Thickness(0, 12, 0, 0),
            Visibility = Visibility.Collapsed,
            Child = new TextBlock
            {
                Text = "⚠ При текущей ставке точка безубыточности превышает доступное рабочее время — сотрудник не может окупиться даже при 100% загрузке. Повысьте ставку или снизьте затраты.",
                FontSize = 11,
                Foreground = new SolidColorBrush(Color.FromRgb(0xB4, 0x53, 0x09)),
                TextWrapping = TextWrapping.Wrap,
            },
        };

        var outer = new StackPanel();
        outer.Children.Add(headerRow);
        outer.Children.Add(body);
        outer.Children.Add(_warningBanner);
        outer.Children.Add(_chartHost);

        _root = Theme.Card(outer);
        _root.Margin = new Thickness(0, 0, 0, 12);

        Recompute();
    }

    private FrameworkElement BuildInputsColumn()
    {
        var grid = new UniformGrid { Columns = 2, Margin = new Thickness(0, 0, 8, 0) };

        grid.Children.Add(NumberField.Create("Оклад, руб/мес", _employee.GrossSalary, v => _store.UpdateEmployee(_employee.Id, e => e.GrossSalary = v)));
        grid.Children.Add(NumberField.Create("Взносы (СВ)", _employee.PayrollTaxRate, v => _store.UpdateEmployee(_employee.Id, e => e.PayrollTaxRate = v), asPercent: true));
        grid.Children.Add(NumberField.Create("Премии, руб/мес", _employee.MonthlyBonus, v => _store.UpdateEmployee(_employee.Id, e => e.MonthlyBonus = v)));
        grid.Children.Add(NumberField.Create("Прочие расходы, руб/мес", _employee.BenefitsMonthly, v => _store.UpdateEmployee(_employee.Id, e => e.BenefitsMonthly = v), hint: "ДМС, обучение, техника, связь"));
        grid.Children.Add(NumberField.Create("Рабочих дней/мес", _employee.WorkingDaysPerMonth, v => _store.UpdateEmployee(_employee.Id, e => e.WorkingDaysPerMonth = v)));
        grid.Children.Add(NumberField.Create("Часов/день", _employee.HoursPerDay, v => _store.UpdateEmployee(_employee.Id, e => e.HoursPerDay = v)));
        grid.Children.Add(NumberField.Create("Отпуск+больн., дней/мес", _employee.VacationSickDaysPerMonth, v => _store.UpdateEmployee(_employee.Id, e => e.VacationSickDaysPerMonth = v)));
        grid.Children.Add(NumberField.Create("Плановая загрузка", _employee.TargetUtilization, v => _store.UpdateEmployee(_employee.Id, e => e.TargetUtilization = v), asPercent: true));
        grid.Children.Add(NumberField.Create("Ставка клиенту, руб/ч", _employee.BillingRate, v => _store.UpdateEmployee(_employee.Id, e => e.BillingRate = v)));
        grid.Children.Add(NumberField.Create("Целевая рентабельность", _employee.TargetMarginPct, v => _store.UpdateEmployee(_employee.Id, e => e.TargetMarginPct = v), asPercent: true));

        return grid;
    }

    private void BuildComputedRows()
    {
        RowStd = AddRow(_computedMiddle, "Норма часов");
        RowAvail = AddRow(_computedMiddle, "Доступно часов");
        RowPayroll = AddRow(_computedMiddle, "ФОТ с начислениями");
        RowDirect = AddRow(_computedMiddle, "Прямые затраты");
        RowOverhead = AddRow(_computedMiddle, "Накладные (доля)");
        RowFlmc = AddRow(_computedMiddle, "Полная стоимость (FLMC)", strong: true);
        RowBillable = AddRow(_computedMiddle, "Billable часов при плане");

        RowCostAtTarget = AddRow(_computedRight, "Себестоимость часа (план)", strong: true);
        RowCostFull = AddRow(_computedRight, "Мин. себестоимость (100% загрузка)");
        RowBreakEven = AddRow(_computedRight, "Безубыточность");
        RowMarginHours = AddRow(_computedRight, "Часы на целевую маржу");
        RowRecRate = AddRow(_computedRight, "Рекомендуемая ставка");
        RowProfit = AddRow(_computedRight, "Прибыль при плане", strong: true);
        RowMargin = AddRow(_computedRight, "Рентабельность при плане");
    }

    private static TextBlock AddRow(StackPanel parent, string label, bool strong = false)
    {
        var row = new DockPanel { Margin = new Thickness(0, 0, 0, 6) };
        var labelBlock = new TextBlock { Text = label, FontSize = 12, Foreground = Theme.TextMuted };
        row.Children.Add(labelBlock);
        var valueBlock = new TextBlock
        {
            FontSize = 12,
            FontWeight = strong ? FontWeights.SemiBold : FontWeights.Normal,
            Foreground = Theme.TextStrong,
            HorizontalAlignment = HorizontalAlignment.Right,
            TextAlignment = TextAlignment.Right,
        };
        DockPanel.SetDock(valueBlock, Dock.Right);
        row.Children.Add(valueBlock);
        parent.Children.Add(row);
        return valueBlock;
    }

    private void ToggleChart()
    {
        _expanded = !_expanded;
        _toggleChartBtn.Content = _expanded ? "Скрыть график" : "График по загрузке";
        RebuildChart();
    }

    private void RebuildChart()
    {
        if (!_expanded)
        {
            _chartHost.Content = null;
            return;
        }

        var bundle = EconomicsBundle.Build(_store.State);
        bundle.OverheadByEmployee.TryGetValue(_employee.Id, out var overhead);
        var points = Calculations.UtilizationSensitivity(_employee, overhead, 0.05);

        var xValues = points.Select(p => p.Utilization * 100).ToList();
        var costSeries = new LineSeries("Себестоимость часа", new SolidColorBrush(Color.FromRgb(0x63, 0x66, 0xF1)),
            points.Select((p, i) => new Point(xValues[i], p.CostPerHour)).ToList());
        var profitSeries = new LineSeries("Прибыль", Theme.Good,
            points.Select((p, i) => new Point(xValues[i], p.Profit)).ToList());

        var panel = new StackPanel { Margin = new Thickness(0, 12, 0, 0) };
        panel.Children.Add(new Border { BorderBrush = Theme.BorderColor, BorderThickness = new Thickness(0, 1, 0, 0), Margin = new Thickness(0, 0, 0, 12) });
        panel.Children.Add(new LineChart(xValues, costSeries, profitSeries));
        _chartHost.Content = panel;
    }

    public void Recompute()
    {
        var bundle = EconomicsBundle.Build(_store.State);
        bundle.EmployeeEconomics.TryGetValue(_employee.Id, out var econ);
        if (econ is null) return;

        RowStd.Text = $"{econ.StandardMonthlyHours:0} ч";
        RowAvail.Text = $"{econ.AvailableWorkHours:0} ч";
        RowPayroll.Text = Format.Money(econ.PayrollCost);
        RowDirect.Text = Format.Money(econ.DirectMonthlyCost);
        RowOverhead.Text = Format.Money(econ.AllocatedOverhead);
        RowFlmc.Text = Format.Money(econ.FullyLoadedMonthlyCost);
        RowBillable.Text = $"{econ.BillableHoursAtTarget:0.0} ч";

        RowCostAtTarget.Text = Format.MoneyPerHour(econ.CostPerHourAtTarget);
        RowCostFull.Text = Format.MoneyPerHour(econ.CostPerHourAtFullUtilization);

        var overBreakEven = econ.BreakEvenUtilization > 1;
        RowBreakEven.Text = $"{econ.BreakEvenHours:0.0} ч ({Format.Percent(econ.BreakEvenUtilization, 1)})";
        RowBreakEven.Foreground = overBreakEven ? Theme.Bad : Theme.TextStrong;

        RowMarginHours.Text = $"{econ.HoursForTargetMargin:0.0} ч ({Format.Percent(econ.UtilizationForTargetMargin, 1)})";
        RowRecRate.Text = Format.MoneyPerHour(econ.RecommendedRate);

        RowProfit.Text = Format.Money(econ.ProfitAtTarget);
        RowProfit.Foreground = econ.ProfitAtTarget < 0 ? Theme.Bad : Theme.TextStrong;

        var belowTargetMargin = econ.MarginAtTarget < _employee.TargetMarginPct - 1e-6;
        RowMargin.Text = Format.Percent(econ.MarginAtTarget, 1);
        RowMargin.Foreground = belowTargetMargin ? Theme.Bad : Theme.TextStrong;

        _warningBanner.Visibility = overBreakEven ? Visibility.Visible : Visibility.Collapsed;

        if (_expanded) RebuildChart();
    }
}
