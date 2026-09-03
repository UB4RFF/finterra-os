using System.Windows;
using System.Windows.Controls;
using Finterra.Desktop.Core;
using Finterra.Desktop.Models;
using Finterra.Desktop.Ui.Controls;

namespace Finterra.Desktop.Ui.Pages;

public sealed class OverheadPage : IPage
{
    private readonly FirmStore _store;
    private readonly ContentControl _container = new();

    private TextBlock? _totalLabel;
    private readonly Dictionary<string, TextBlock> _allocatedLabels = new();

    private static readonly (OverheadAllocationMethod Method, string Label)[] MethodOptions =
    {
        (OverheadAllocationMethod.Equal, "Поровну между сотрудниками"),
        (OverheadAllocationMethod.ByPayroll, "Пропорционально прямым затратам (ФОТ + доп.расходы)"),
        (OverheadAllocationMethod.ByHours, "Пропорционально доступным рабочим часам"),
    };

    public OverheadPage(FirmStore store)
    {
        _store = store;
        Rebuild();
    }

    public FrameworkElement Root => _container;

    public void RecomputeOnly()
    {
        var bundle = EconomicsBundle.Build(_store.State);
        if (_totalLabel is not null)
            _totalLabel.Text = $"Итого: {Format.Money(bundle.Firm.TotalOverhead)} / мес";

        foreach (var (employeeId, label) in _allocatedLabels)
        {
            bundle.OverheadByEmployee.TryGetValue(employeeId, out var amount);
            label.Text = Format.Money(amount);
        }
    }

    public void Rebuild()
    {
        _allocatedLabels.Clear();
        var state = _store.State;
        var bundle = EconomicsBundle.Build(state);

        var root = new StackPanel();

        // Настройки фирмы
        var settingsPanel = new WrapPanel { Margin = new Thickness(0, 0, 0, 0) };

        var nameField = new StackPanel { Margin = new Thickness(0, 0, 24, 0), Width = 260 };
        nameField.Children.Add(new TextBlock { Text = "Название фирмы", FontSize = 12, Foreground = Theme.TextMuted, Margin = new Thickness(0, 0, 0, 3) });
        var nameBox = Theme.TextInput();
        nameBox.Text = state.Settings.Name;
        nameBox.TextChanged += (_, _) => _store.UpdateSettings(s => s.Name = nameBox.Text);
        nameField.Children.Add(nameBox);
        settingsPanel.Children.Add(nameField);

        var methodField = new StackPanel { Width = 340 };
        methodField.Children.Add(new TextBlock { Text = "Метод распределения накладных расходов", FontSize = 12, Foreground = Theme.TextMuted, Margin = new Thickness(0, 0, 0, 3) });
        var methodBox = Theme.Dropdown();
        methodBox.ItemsSource = MethodOptions.Select(o => o.Label).ToList();
        methodBox.SelectedIndex = Array.FindIndex(MethodOptions, o => o.Method == state.Settings.AllocationMethod);
        methodBox.SelectionChanged += (_, _) =>
        {
            if (methodBox.SelectedIndex < 0) return;
            _store.SetAllocationMethod(MethodOptions[methodBox.SelectedIndex].Method);
        };
        methodField.Children.Add(methodBox);
        settingsPanel.Children.Add(methodField);

        root.Children.Add(WithMargin(Theme.Card(settingsPanel), 0, 0, 0, 16));

        // Статьи накладных расходов
        var itemsPanel = new StackPanel();
        var itemsHeader = new DockPanel { Margin = new Thickness(0, 0, 0, 10) };
        var addItemBtn = Theme.PrimaryButton("+ Добавить статью", (_, _) => _store.AddOverheadItem());
        DockPanel.SetDock(addItemBtn, Dock.Right);
        itemsHeader.Children.Add(addItemBtn);
        itemsHeader.Children.Add(new TextBlock { Text = "Статьи накладных расходов фирмы, руб/мес", FontSize = 13, FontWeight = FontWeights.SemiBold, Foreground = Theme.TextBody, VerticalAlignment = VerticalAlignment.Center });
        itemsPanel.Children.Add(itemsHeader);

        foreach (var item in state.Settings.OverheadItems)
        {
            var row = new DockPanel { Margin = new Thickness(0, 0, 0, 6) };

            var removeBtn = Theme.DangerLink("Удалить", (_, _) => _store.RemoveOverheadItem(item.Id));
            DockPanel.SetDock(removeBtn, Dock.Right);
            row.Children.Add(removeBtn);

            var amountBox = Theme.TextInput(120);
            amountBox.Text = item.MonthlyAmount.ToString("0.##");
            amountBox.Margin = new Thickness(8, 0, 8, 0);
            amountBox.TextChanged += (_, _) =>
            {
                var v = NumberField.ParseInvariant(amountBox.Text);
                _store.UpdateOverheadItem(item.Id, i => i.MonthlyAmount = v);
            };
            DockPanel.SetDock(amountBox, Dock.Right);
            row.Children.Add(amountBox);

            var nameBox2 = Theme.TextInput();
            nameBox2.Text = item.Name;
            nameBox2.TextChanged += (_, _) => _store.UpdateOverheadItem(item.Id, i => i.Name = nameBox2.Text);
            row.Children.Add(nameBox2);

            itemsPanel.Children.Add(row);
        }

        _totalLabel = new TextBlock
        {
            Text = $"Итого: {Format.Money(bundle.Firm.TotalOverhead)} / мес",
            FontWeight = FontWeights.SemiBold,
            FontSize = 13,
            Foreground = Theme.TextBody,
            HorizontalAlignment = HorizontalAlignment.Right,
            Margin = new Thickness(0, 8, 0, 0),
        };
        itemsPanel.Children.Add(_totalLabel);

        root.Children.Add(WithMargin(Theme.Card(itemsPanel), 0, 0, 0, 16));

        // Таблица распределения
        var allocPanel = new StackPanel();
        allocPanel.Children.Add(Theme.CardTitle("Распределение накладных расходов между сотрудниками"));

        var table = new Grid();
        table.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(2, GridUnitType.Star) });
        table.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.4, GridUnitType.Star) });
        table.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.2, GridUnitType.Star) });
        table.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.4, GridUnitType.Star) });

        AddHeaderRow(table, "Сотрудник", "Учитывать", "Доля накладных", "Ручное значение (override)");

        foreach (var e in state.Employees)
        {
            var r = table.RowDefinitions.Count;
            table.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            AddCell(table, r, 0, new TextBlock { Text = e.Name, VerticalAlignment = VerticalAlignment.Center, FontWeight = FontWeights.Medium, Foreground = Theme.TextStrong, Margin = new Thickness(0, 6, 0, 6) });

            var chk = Theme.CheckboxInput();
            chk.IsChecked = e.IncludeInOverheadAllocation;
            chk.Checked += (_, _) => _store.UpdateEmployee(e.Id, emp => emp.IncludeInOverheadAllocation = true);
            chk.Unchecked += (_, _) => _store.UpdateEmployee(e.Id, emp => emp.IncludeInOverheadAllocation = false);
            AddCell(table, r, 1, chk);

            bundle.OverheadByEmployee.TryGetValue(e.Id, out var allocated);
            var allocLabel = new TextBlock { Text = Format.Money(allocated), VerticalAlignment = VerticalAlignment.Center, Foreground = Theme.TextBody };
            _allocatedLabels[e.Id] = allocLabel;
            AddCell(table, r, 2, allocLabel);

            var overrideBox = Theme.TextInput(110);
            overrideBox.Text = e.OverheadOverride?.ToString("0.##") ?? "";
            var overrideBoxPlaceholderColor = Theme.TextFaint;
            SetPlaceholder(overrideBox, "авто", overrideBoxPlaceholderColor);
            overrideBox.TextChanged += (_, _) =>
            {
                var raw = overrideBox.Text.Trim();
                _store.UpdateEmployee(e.Id, emp => emp.OverheadOverride = raw.Length == 0 ? null : NumberField.ParseInvariant(raw));
            };
            AddCell(table, r, 3, overrideBox);
        }

        allocPanel.Children.Add(table);
        allocPanel.Children.Add(new TextBlock
        {
            Text = "Доля накладных = 100% накладных расходов минус ручные override, распределённые между остальными сотрудниками согласно выбранному методу.",
            FontSize = 11,
            Foreground = Theme.TextFaint,
            TextWrapping = TextWrapping.Wrap,
            Margin = new Thickness(0, 10, 0, 0),
        });

        root.Children.Add(Theme.Card(allocPanel));

        var scroll = new ScrollViewer { Content = root, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
        _container.Content = scroll;
    }

    private static void SetPlaceholder(TextBox box, string placeholder, System.Windows.Media.Brush color)
    {
        // Простая имитация placeholder: если пусто — показываем серый текст, но реального watermark без Adorner нет.
        // Оставляем как ToolTip, чтобы не усложнять — не критично для функциональности.
        box.ToolTip = placeholder;
    }

    private static void AddHeaderRow(Grid grid, params string[] labels)
    {
        var r = grid.RowDefinitions.Count;
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        for (var c = 0; c < labels.Length; c++)
        {
            var tb = new TextBlock
            {
                Text = labels[c],
                FontSize = 11,
                FontWeight = FontWeights.SemiBold,
                Foreground = Theme.TextMuted,
                Margin = new Thickness(0, 0, 8, 6),
            };
            Grid.SetRow(tb, r);
            Grid.SetColumn(tb, c);
            grid.Children.Add(tb);
        }

        var sep = new Border { BorderBrush = Theme.BorderColor, BorderThickness = new Thickness(0, 0, 0, 1), Height = 1, Margin = new Thickness(0, 0, 0, 4) };
        Grid.SetRow(sep, r);
        Grid.SetColumnSpan(sep, labels.Length);
        grid.Children.Add(sep);
    }

    private static void AddCell(Grid grid, int row, int col, UIElement el)
    {
        if (el is FrameworkElement fe) fe.Margin = new Thickness(0, 4, 8, 4);
        Grid.SetRow(el, row);
        Grid.SetColumn(el, col);
        grid.Children.Add(el);
    }

    private static Border WithMargin(Border border, double l, double t, double r, double b)
    {
        border.Margin = new Thickness(l, t, r, b);
        return border;
    }
}
