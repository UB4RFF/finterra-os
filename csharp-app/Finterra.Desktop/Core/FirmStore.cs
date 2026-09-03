using System.Text.Json;
using System.Text.Json.Serialization;
using Finterra.Desktop.Models;

namespace Finterra.Desktop.Core;

/// <summary>
/// Держит текущее состояние фирмы, применяет мутации и персистит их на диск
/// (замена localStorage из веб-версии). Различает два вида изменений:
/// StructureChanged — добавили/удалили строку, нужно перестроить список контролов;
/// ValuesChanged — поменяли значение поля, достаточно пересчитать и обновить текст.
/// </summary>
public sealed class FirmStore
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() },
    };

    private static string StateFilePath =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Finterra", "state.json");

    public FirmState State { get; private set; }

    public event Action? StructureChanged;
    public event Action? ValuesChanged;

    public FirmStore()
    {
        State = Load() ?? DemoData.BuildDemoState();
    }

    private static FirmState? Load()
    {
        try
        {
            var path = StateFilePath;
            if (!File.Exists(path)) return null;
            var json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<FirmState>(json, JsonOptions);
        }
        catch
        {
            return null;
        }
    }

    private void Save()
    {
        try
        {
            var path = StateFilePath;
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            var json = JsonSerializer.Serialize(State, JsonOptions);
            File.WriteAllText(path, json);
        }
        catch
        {
            // Файл недоступен (нет прав/диск полон) — работаем дальше без персистентности.
        }
    }

    private void RaiseStructureChanged()
    {
        Save();
        StructureChanged?.Invoke();
        ValuesChanged?.Invoke();
    }

    private void RaiseValuesChanged()
    {
        Save();
        ValuesChanged?.Invoke();
    }

    public void UpdateSettings(Action<FirmSettings> patch)
    {
        patch(State.Settings);
        RaiseValuesChanged();
    }

    public void SetAllocationMethod(OverheadAllocationMethod method)
    {
        State.Settings.AllocationMethod = method;
        RaiseValuesChanged();
    }

    public void AddOverheadItem()
    {
        State.Settings.OverheadItems.Add(new OverheadItem { Name = "Новая статья", MonthlyAmount = 0 });
        RaiseStructureChanged();
    }

    public void UpdateOverheadItem(string id, Action<OverheadItem> patch)
    {
        var item = State.Settings.OverheadItems.FirstOrDefault(i => i.Id == id);
        if (item is null) return;
        patch(item);
        RaiseValuesChanged();
    }

    public void RemoveOverheadItem(string id)
    {
        State.Settings.OverheadItems.RemoveAll(i => i.Id == id);
        RaiseStructureChanged();
    }

    public void AddEmployee()
    {
        State.Employees.Add(DemoData.NewEmployee());
        RaiseStructureChanged();
    }

    public void UpdateEmployee(string id, Action<Employee> patch)
    {
        var e = State.Employees.FirstOrDefault(e => e.Id == id);
        if (e is null) return;
        patch(e);
        RaiseValuesChanged();
    }

    public void RemoveEmployee(string id)
    {
        State.Employees.RemoveAll(e => e.Id == id);
        State.Allocations.RemoveAll(a => a.EmployeeId == id);
        RaiseStructureChanged();
    }

    public void AddClient()
    {
        State.Clients.Add(new Client { Name = "Новый клиент" });
        RaiseStructureChanged();
    }

    public void UpdateClient(string id, Action<Client> patch)
    {
        var c = State.Clients.FirstOrDefault(c => c.Id == id);
        if (c is null) return;
        patch(c);
        RaiseValuesChanged();
    }

    public void RemoveClient(string id)
    {
        State.Clients.RemoveAll(c => c.Id == id);
        State.Allocations.RemoveAll(a => a.ClientId == id);
        RaiseStructureChanged();
    }

    public void AddAllocation(string clientId)
    {
        State.Allocations.Add(new TimeAllocation
        {
            ClientId = clientId,
            EmployeeId = State.Employees.FirstOrDefault()?.Id ?? "",
            HoursPerMonth = 5,
            RateOverride = null,
        });
        RaiseStructureChanged();
    }

    public void UpdateAllocation(string id, Action<TimeAllocation> patch)
    {
        var a = State.Allocations.FirstOrDefault(a => a.Id == id);
        if (a is null) return;
        patch(a);
        RaiseValuesChanged();
    }

    public void RemoveAllocation(string id)
    {
        State.Allocations.RemoveAll(a => a.Id == id);
        RaiseStructureChanged();
    }

    public void ResetToDemo()
    {
        State = DemoData.BuildDemoState();
        RaiseStructureChanged();
    }
}
