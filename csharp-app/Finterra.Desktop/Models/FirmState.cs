// Все денежные суммы — в рублях, если не указано иное.
// Все доли (rate, utilization, margin) — числа от 0 до 1 (0.3 = 30%).
namespace Finterra.Desktop.Models;

public enum OverheadAllocationMethod
{
    Equal,
    ByPayroll,
    ByHours,
}

public sealed class OverheadItem
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = "";
    public double MonthlyAmount { get; set; }
}

public sealed class FirmSettings
{
    public string Name { get; set; } = "";
    public List<OverheadItem> OverheadItems { get; set; } = new();
    public OverheadAllocationMethod AllocationMethod { get; set; } = OverheadAllocationMethod.Equal;
}

public sealed class Employee
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = "";
    public string Role { get; set; } = "";

    /// <summary>Оклад по договору, руб/мес, до начисления страховых взносов и до вычета НДФЛ</summary>
    public double GrossSalary { get; set; }

    /// <summary>Страховые взносы работодателя, доля от оклада+премии (РФ по умолчанию ~0.302)</summary>
    public double PayrollTaxRate { get; set; }

    /// <summary>Средние премии/бонусы, руб/мес</summary>
    public double MonthlyBonus { get; set; }

    /// <summary>ДМС, обучение, техника/амортизация, связь, ПО — прочие расходы на сотрудника, руб/мес</summary>
    public double BenefitsMonthly { get; set; }

    /// <summary>Рабочих дней в месяце (норма)</summary>
    public double WorkingDaysPerMonth { get; set; }

    /// <summary>Часов в рабочем дне</summary>
    public double HoursPerDay { get; set; }

    /// <summary>Отпуск + больничные, в среднем дней в месяц</summary>
    public double VacationSickDaysPerMonth { get; set; }

    /// <summary>Плановая загрузка на клиентские (billable) задачи, доля от доступного рабочего времени</summary>
    public double TargetUtilization { get; set; }

    /// <summary>Ставка выставления клиенту, руб/час</summary>
    public double BillingRate { get; set; }

    /// <summary>Целевая рентабельность (маржа к выручке), доля</summary>
    public double TargetMarginPct { get; set; }

    /// <summary>Ручное переопределение доли накладных расходов, руб/мес (если не задано — считается автоматически)</summary>
    public double? OverheadOverride { get; set; }

    /// <summary>Учитывать ли сотрудника при распределении накладных расходов фирмы</summary>
    public bool IncludeInOverheadAllocation { get; set; } = true;
}

public sealed class Client
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = "";
}

public sealed class TimeAllocation
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string ClientId { get; set; } = "";
    public string EmployeeId { get; set; } = "";

    /// <summary>Часов в месяц, которые сотрудник тратит на клиента</summary>
    public double HoursPerMonth { get; set; }

    /// <summary>Переопределение ставки для этого клиента, руб/час (если не задано — берётся ставка сотрудника)</summary>
    public double? RateOverride { get; set; }
}

public sealed class FirmState
{
    public FirmSettings Settings { get; set; } = new();
    public List<Employee> Employees { get; set; } = new();
    public List<Client> Clients { get; set; } = new();
    public List<TimeAllocation> Allocations { get; set; } = new();
}
