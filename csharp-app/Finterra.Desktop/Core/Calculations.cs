using Finterra.Desktop.Models;

namespace Finterra.Desktop.Core;

public sealed record EmployeeEconomics(
    string EmployeeId,
    double StandardMonthlyHours,
    double PaidAbsenceHours,
    double AvailableWorkHours,
    double PayrollCost,
    double DirectMonthlyCost,
    double AllocatedOverhead,
    /// <summary>Полная (fully-loaded) стоимость сотрудника для фирмы, руб/мес</summary>
    double FullyLoadedMonthlyCost,
    double BillableHoursAtTarget,
    /// <summary>Себестоимость часа при плановой загрузке, руб/ч</summary>
    double CostPerHourAtTarget,
    /// <summary>Теоретический минимум себестоимости часа при 100% загрузке, руб/ч</summary>
    double CostPerHourAtFullUtilization,
    /// <summary>Часов в месяц, чтобы выйти в ноль по прибыли при текущей ставке</summary>
    double BreakEvenHours,
    /// <summary>Загрузка (доля от доступного времени), чтобы выйти в ноль</summary>
    double BreakEvenUtilization,
    /// <summary>Часов в месяц, чтобы выйти на целевую рентабельность при текущей ставке</summary>
    double HoursForTargetMargin,
    /// <summary>Загрузка, чтобы выйти на целевую рентабельность</summary>
    double UtilizationForTargetMargin,
    /// <summary>Рекомендуемая ставка при плановой загрузке и целевой рентабельности, руб/ч</summary>
    double RecommendedRate,
    double RevenueAtTarget,
    double ProfitAtTarget,
    double MarginAtTarget);

public sealed record UtilizationPoint(
    double Utilization,
    double BillableHours,
    double CostPerHour,
    double Revenue,
    double Profit,
    double Margin);

public sealed record ClientEmployeeRow(
    string EmployeeId,
    double Hours,
    double Rate,
    double Revenue,
    double Cost,
    double Profit);

public sealed record ClientEconomics(
    string ClientId,
    double TotalHours,
    double Revenue,
    double Cost,
    double Profit,
    double Margin,
    IReadOnlyList<ClientEmployeeRow> ByEmployee);

public sealed record FirmEconomics(
    double TotalOverhead,
    double TotalFullyLoadedCost,
    double TotalRevenueAtTarget,
    double TotalProfitAtTarget,
    double MarginAtTarget,
    double TotalActualRevenue,
    double TotalActualCost,
    double TotalActualProfit,
    double ActualMargin,
    double AvgTargetUtilization,
    double AvgActualUtilization,
    double TotalAvailableHours,
    double TotalActualBillableHours);

public static class Calculations
{
    /// <summary>Норма рабочего времени в месяц (без вычета отпусков/больничных), ч</summary>
    public static double StandardMonthlyHours(Employee e) => e.WorkingDaysPerMonth * e.HoursPerDay;

    /// <summary>Оплачиваемое отпускное/больничное время, ч/мес</summary>
    public static double PaidAbsenceHours(Employee e) => e.VacationSickDaysPerMonth * e.HoursPerDay;

    /// <summary>Фактически доступное рабочее время (сотрудник физически на работе), ч/мес</summary>
    public static double AvailableWorkHours(Employee e) => Math.Max(0, StandardMonthlyHours(e) - PaidAbsenceHours(e));

    /// <summary>Фонд оплаты труда с начислениями (оклад + взносы + премии), руб/мес</summary>
    public static double PayrollCost(Employee e) => e.GrossSalary * (1 + e.PayrollTaxRate) + e.MonthlyBonus;

    /// <summary>Прямые затраты на сотрудника без учёта накладных расходов фирмы, руб/мес</summary>
    public static double DirectMonthlyCost(Employee e) => PayrollCost(e) + e.BenefitsMonthly;

    /// <summary>Распределение накладных расходов фирмы между сотрудниками</summary>
    public static Dictionary<string, double> AllocateOverhead(FirmState state)
    {
        var employees = state.Employees;
        var settings = state.Settings;
        var totalOverhead = settings.OverheadItems.Sum(i => i.MonthlyAmount);

        var result = new Dictionary<string, double>();
        foreach (var e in employees) result[e.Id] = 0;

        var pool = employees.Where(e => e.IncludeInOverheadAllocation && e.OverheadOverride is null).ToList();
        var overridden = employees.Where(e => e.OverheadOverride is not null).ToList();

        foreach (var e in overridden) result[e.Id] = e.OverheadOverride ?? 0;

        var overriddenTotal = overridden.Sum(e => e.OverheadOverride ?? 0);
        var remainingOverhead = Math.Max(0, totalOverhead - overriddenTotal);

        if (pool.Count == 0) return result;

        var weight = WeightFn(settings.AllocationMethod);
        var totalWeight = pool.Sum(weight);

        foreach (var e in pool)
        {
            var share = totalWeight > 0 ? weight(e) / totalWeight : 1.0 / pool.Count;
            result[e.Id] = remainingOverhead * share;
        }

        return result;
    }

    private static Func<Employee, double> WeightFn(OverheadAllocationMethod method) => method switch
    {
        OverheadAllocationMethod.ByPayroll => DirectMonthlyCost,
        OverheadAllocationMethod.ByHours => AvailableWorkHours,
        _ => _ => 1,
    };

    public static EmployeeEconomics CalcEmployeeEconomics(Employee e, double allocatedOverhead)
    {
        var stdHours = StandardMonthlyHours(e);
        var absence = PaidAbsenceHours(e);
        var available = AvailableWorkHours(e);
        var direct = DirectMonthlyCost(e);
        var flmc = direct + allocatedOverhead;

        var billableAtTarget = available * Clamp01(e.TargetUtilization);
        var costPerHourAtTarget = SafeDiv(flmc, billableAtTarget);
        var costPerHourAtFullUtilization = SafeDiv(flmc, available);

        var breakEvenHours = SafeDiv(flmc, e.BillingRate);
        var breakEvenUtilization = SafeDiv(breakEvenHours, available);

        var marginDenominator = 1 - Clamp01(e.TargetMarginPct);
        var hoursForTargetMargin = marginDenominator > 0
            ? SafeDiv(flmc, e.BillingRate * marginDenominator)
            : double.PositiveInfinity;
        var utilizationForTargetMargin = SafeDiv(hoursForTargetMargin, available);

        var recommendedRate = marginDenominator > 0 && billableAtTarget > 0
            ? flmc / (billableAtTarget * marginDenominator)
            : 0;

        var revenueAtTarget = e.BillingRate * billableAtTarget;
        var profitAtTarget = revenueAtTarget - flmc;
        var marginAtTarget = SafeDiv(profitAtTarget, revenueAtTarget);

        return new EmployeeEconomics(
            e.Id,
            stdHours,
            absence,
            available,
            PayrollCost(e),
            direct,
            allocatedOverhead,
            flmc,
            billableAtTarget,
            costPerHourAtTarget,
            costPerHourAtFullUtilization,
            breakEvenHours,
            breakEvenUtilization,
            hoursForTargetMargin,
            utilizationForTargetMargin,
            recommendedRate,
            revenueAtTarget,
            profitAtTarget,
            marginAtTarget);
    }

    /// <summary>Кривая чувствительности: себестоимость часа / прибыль / маржа в зависимости от загрузки</summary>
    public static List<UtilizationPoint> UtilizationSensitivity(Employee e, double allocatedOverhead, double step = 0.05)
    {
        var available = AvailableWorkHours(e);
        var flmc = DirectMonthlyCost(e) + allocatedOverhead;
        var points = new List<UtilizationPoint>();

        for (var u = step; u <= 1 + 1e-9; u += step)
        {
            var utilization = Math.Min(1, Math.Round(u, 4));
            var billableHours = available * utilization;
            var costPerHour = SafeDiv(flmc, billableHours);
            var revenue = e.BillingRate * billableHours;
            var profit = revenue - flmc;
            var margin = SafeDiv(profit, revenue);
            points.Add(new UtilizationPoint(utilization, billableHours, costPerHour, revenue, profit, margin));
        }
        return points;
    }

    public static ClientEconomics CalcClientEconomics(
        string clientId,
        IReadOnlyList<TimeAllocation> allocations,
        IReadOnlyList<Employee> employees,
        IReadOnlyDictionary<string, EmployeeEconomics> employeeEconomics)
    {
        var rows = allocations.Where(a => a.ClientId == clientId).ToList();
        var byEmployee = rows.Select(a =>
        {
            var emp = employees.FirstOrDefault(e => e.Id == a.EmployeeId);
            var rate = a.RateOverride ?? emp?.BillingRate ?? 0;
            var costPerHour = employeeEconomics.TryGetValue(a.EmployeeId, out var econ) ? econ.CostPerHourAtTarget : 0;
            var revenue = rate * a.HoursPerMonth;
            var cost = costPerHour * a.HoursPerMonth;
            return new ClientEmployeeRow(a.EmployeeId, a.HoursPerMonth, rate, revenue, cost, revenue - cost);
        }).ToList();

        var totalHours = byEmployee.Sum(r => r.Hours);
        var revenueTotal = byEmployee.Sum(r => r.Revenue);
        var costTotal = byEmployee.Sum(r => r.Cost);
        var profit = revenueTotal - costTotal;

        return new ClientEconomics(clientId, totalHours, revenueTotal, costTotal, profit, SafeDiv(profit, revenueTotal), byEmployee);
    }

    public static FirmEconomics CalcFirmEconomics(FirmState state, IReadOnlyDictionary<string, EmployeeEconomics> employeeEconomics)
    {
        var employees = state.Employees;
        var settings = state.Settings;
        var allocations = state.Allocations;
        var totalOverhead = settings.OverheadItems.Sum(i => i.MonthlyAmount);

        double totalFullyLoadedCost = 0;
        double totalRevenueAtTarget = 0;
        double totalAvailableHours = 0;
        double totalTargetBillableHours = 0;

        foreach (var e in employees)
        {
            if (!employeeEconomics.TryGetValue(e.Id, out var econ)) continue;
            totalFullyLoadedCost += econ.FullyLoadedMonthlyCost;
            totalRevenueAtTarget += econ.RevenueAtTarget;
            totalAvailableHours += econ.AvailableWorkHours;
            totalTargetBillableHours += econ.BillableHoursAtTarget;
        }

        double totalActualRevenue = 0;
        double totalActualBillableHours = 0;
        foreach (var a in allocations)
        {
            var emp = employees.FirstOrDefault(e => e.Id == a.EmployeeId);
            var rate = a.RateOverride ?? emp?.BillingRate ?? 0;
            totalActualRevenue += rate * a.HoursPerMonth;
            totalActualBillableHours += a.HoursPerMonth;
        }

        var totalActualCost = totalFullyLoadedCost;
        var totalActualProfit = totalActualRevenue - totalActualCost;

        return new FirmEconomics(
            totalOverhead,
            totalFullyLoadedCost,
            totalRevenueAtTarget,
            totalRevenueAtTarget - totalFullyLoadedCost,
            SafeDiv(totalRevenueAtTarget - totalFullyLoadedCost, totalRevenueAtTarget),
            totalActualRevenue,
            totalActualCost,
            totalActualProfit,
            SafeDiv(totalActualProfit, totalActualRevenue),
            SafeDiv(totalTargetBillableHours, totalAvailableHours),
            SafeDiv(totalActualBillableHours, totalAvailableHours),
            totalAvailableHours,
            totalActualBillableHours);
    }

    public static double SafeDiv(double a, double b)
    {
        if (!double.IsFinite(a) || !double.IsFinite(b) || b == 0) return 0;
        return a / b;
    }

    public static double Clamp01(double x) => Math.Min(1, Math.Max(0, x));
}
