using Finterra.Desktop.Models;

namespace Finterra.Desktop.Core;

public sealed class EconomicsBundle
{
    public required IReadOnlyDictionary<string, double> OverheadByEmployee { get; init; }
    public required IReadOnlyDictionary<string, EmployeeEconomics> EmployeeEconomics { get; init; }
    public required IReadOnlyDictionary<string, ClientEconomics> ClientEconomics { get; init; }
    public required FirmEconomics Firm { get; init; }

    public static EconomicsBundle Build(FirmState state)
    {
        var overheadByEmployee = Calculations.AllocateOverhead(state);

        var employeeEconomics = new Dictionary<string, EmployeeEconomics>();
        foreach (var e in state.Employees)
        {
            overheadByEmployee.TryGetValue(e.Id, out var overhead);
            employeeEconomics[e.Id] = Calculations.CalcEmployeeEconomics(e, overhead);
        }

        var clientEconomics = new Dictionary<string, ClientEconomics>();
        foreach (var c in state.Clients)
        {
            clientEconomics[c.Id] = Calculations.CalcClientEconomics(c.Id, state.Allocations, state.Employees, employeeEconomics);
        }

        var firm = Calculations.CalcFirmEconomics(state, employeeEconomics);

        return new EconomicsBundle
        {
            OverheadByEmployee = overheadByEmployee,
            EmployeeEconomics = employeeEconomics,
            ClientEconomics = clientEconomics,
            Firm = firm,
        };
    }
}
