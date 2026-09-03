using Finterra.Desktop.Models;

namespace Finterra.Desktop.Core;

public static class DemoData
{
    public static FirmState BuildDemoState()
    {
        var eGlavbuh = Guid.NewGuid().ToString();
        var eBuhgalter = Guid.NewGuid().ToString();
        var eMladshiy = Guid.NewGuid().ToString();
        var eNalog = Guid.NewGuid().ToString();

        var cRomashka = Guid.NewGuid().ToString();
        var cVektor = Guid.NewGuid().ToString();
        var cAlfaStroy = Guid.NewGuid().ToString();
        var cSmirnov = Guid.NewGuid().ToString();

        return new FirmState
        {
            Settings = new FirmSettings
            {
                Name = "ООО «ФинЭксперт»",
                AllocationMethod = OverheadAllocationMethod.ByPayroll,
                OverheadItems = new List<OverheadItem>
                {
                    new() { Name = "Аренда офиса", MonthlyAmount = 80_000 },
                    new() { Name = "ПО и лицензии (1С, СБИС, ЭДО)", MonthlyAmount = 25_000 },
                    new() { Name = "Связь и интернет", MonthlyAmount = 8_000 },
                    new() { Name = "Банковское обслуживание", MonthlyAmount = 5_000 },
                    new() { Name = "Маркетинг и реклама", MonthlyAmount = 20_000 },
                    new() { Name = "Администрирование (руководитель, HR)", MonthlyAmount = 60_000 },
                    new() { Name = "Канцелярия и прочее", MonthlyAmount = 7_000 },
                },
            },
            Employees = new List<Employee>
            {
                new()
                {
                    Id = eGlavbuh,
                    Name = "Иванова Мария",
                    Role = "Главный бухгалтер",
                    GrossSalary = 120_000,
                    PayrollTaxRate = 0.302,
                    MonthlyBonus = 10_000,
                    BenefitsMonthly = 8_000,
                    WorkingDaysPerMonth = 21,
                    HoursPerDay = 8,
                    VacationSickDaysPerMonth = 2.5,
                    TargetUtilization = 0.65,
                    BillingRate = 2_500,
                    TargetMarginPct = 0.25,
                    OverheadOverride = null,
                    IncludeInOverheadAllocation = true,
                },
                new()
                {
                    Id = eBuhgalter,
                    Name = "Петров Сергей",
                    Role = "Бухгалтер",
                    GrossSalary = 80_000,
                    PayrollTaxRate = 0.302,
                    MonthlyBonus = 5_000,
                    BenefitsMonthly = 5_000,
                    WorkingDaysPerMonth = 21,
                    HoursPerDay = 8,
                    VacationSickDaysPerMonth = 2.5,
                    TargetUtilization = 0.75,
                    BillingRate = 1_800,
                    TargetMarginPct = 0.2,
                    OverheadOverride = null,
                    IncludeInOverheadAllocation = true,
                },
                new()
                {
                    Id = eMladshiy,
                    Name = "Сидорова Анна",
                    Role = "Младший бухгалтер",
                    GrossSalary = 60_000,
                    PayrollTaxRate = 0.302,
                    MonthlyBonus = 0,
                    BenefitsMonthly = 4_000,
                    WorkingDaysPerMonth = 21,
                    HoursPerDay = 8,
                    VacationSickDaysPerMonth = 2.5,
                    TargetUtilization = 0.8,
                    BillingRate = 1_200,
                    TargetMarginPct = 0.15,
                    OverheadOverride = null,
                    IncludeInOverheadAllocation = true,
                },
                new()
                {
                    Id = eNalog,
                    Name = "Козлов Дмитрий",
                    Role = "Налоговый консультант",
                    GrossSalary = 150_000,
                    PayrollTaxRate = 0.302,
                    MonthlyBonus = 15_000,
                    BenefitsMonthly = 10_000,
                    WorkingDaysPerMonth = 21,
                    HoursPerDay = 8,
                    VacationSickDaysPerMonth = 2.5,
                    TargetUtilization = 0.6,
                    BillingRate = 3_500,
                    TargetMarginPct = 0.3,
                    OverheadOverride = null,
                    IncludeInOverheadAllocation = true,
                },
            },
            Clients = new List<Client>
            {
                new() { Id = cRomashka, Name = "ООО «Ромашка»" },
                new() { Id = cVektor, Name = "ООО «Вектор»" },
                new() { Id = cAlfaStroy, Name = "ООО «Альфа-Строй»" },
                new() { Id = cSmirnov, Name = "ИП Смирнов А.В." },
            },
            Allocations = new List<TimeAllocation>
            {
                new() { ClientId = cRomashka, EmployeeId = eBuhgalter, HoursPerMonth = 30, RateOverride = null },
                new() { ClientId = cRomashka, EmployeeId = eGlavbuh, HoursPerMonth = 5, RateOverride = null },
                new() { ClientId = cVektor, EmployeeId = eMladshiy, HoursPerMonth = 25, RateOverride = null },
                new() { ClientId = cVektor, EmployeeId = eBuhgalter, HoursPerMonth = 10, RateOverride = null },
                new() { ClientId = cAlfaStroy, EmployeeId = eGlavbuh, HoursPerMonth = 20, RateOverride = null },
                new() { ClientId = cAlfaStroy, EmployeeId = eNalog, HoursPerMonth = 15, RateOverride = null },
                new() { ClientId = cSmirnov, EmployeeId = eMladshiy, HoursPerMonth = 12, RateOverride = null },
                new() { ClientId = cSmirnov, EmployeeId = eNalog, HoursPerMonth = 6, RateOverride = null },
            },
        };
    }

    public static Employee NewEmployee() => new()
    {
        Name = "Новый сотрудник",
        Role = "Бухгалтер",
        GrossSalary = 80_000,
        PayrollTaxRate = 0.302,
        MonthlyBonus = 0,
        BenefitsMonthly = 3_000,
        WorkingDaysPerMonth = 21,
        HoursPerDay = 8,
        VacationSickDaysPerMonth = 2.5,
        TargetUtilization = 0.75,
        BillingRate = 1_500,
        TargetMarginPct = 0.2,
        OverheadOverride = null,
        IncludeInOverheadAllocation = true,
    };
}
