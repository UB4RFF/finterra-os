import { describe, expect, it } from "vitest";
import {
  allocateOverhead,
  availableWorkHours,
  calcClientEconomics,
  calcEmployeeEconomics,
  calcFirmEconomics,
  directMonthlyCost,
  payrollCost,
  standardMonthlyHours,
  utilizationSensitivity,
} from "./calculations";
import type { Employee, FirmState } from "./types";

function makeEmployee(overrides: Partial<Employee> = {}): Employee {
  return {
    id: "e1",
    name: "Иванова Мария",
    role: "Бухгалтер",
    grossSalary: 100_000,
    payrollTaxRate: 0.302,
    monthlyBonus: 0,
    benefitsMonthly: 0,
    workingDaysPerMonth: 21,
    hoursPerDay: 8,
    vacationSickDaysPerMonth: 0,
    targetUtilization: 0.75,
    billingRate: 2000,
    targetMarginPct: 0.2,
    overheadOverride: null,
    includeInOverheadAllocation: true,
    ...overrides,
  };
}

describe("время и ФОТ", () => {
  it("считает норму часов как дни * часы в день", () => {
    const e = makeEmployee({ workingDaysPerMonth: 21, hoursPerDay: 8 });
    expect(standardMonthlyHours(e)).toBe(168);
  });

  it("вычитает отпуск/больничные из доступного времени", () => {
    const e = makeEmployee({
      workingDaysPerMonth: 21,
      hoursPerDay: 8,
      vacationSickDaysPerMonth: 3,
    });
    expect(availableWorkHours(e)).toBe(168 - 24);
  });

  it("не уходит в минус, если отпуск превышает норму", () => {
    const e = makeEmployee({
      workingDaysPerMonth: 5,
      hoursPerDay: 8,
      vacationSickDaysPerMonth: 10,
    });
    expect(availableWorkHours(e)).toBe(0);
  });

  it("payrollCost = оклад*(1+взносы) + премия", () => {
    const e = makeEmployee({
      grossSalary: 100_000,
      payrollTaxRate: 0.3,
      monthlyBonus: 10_000,
    });
    expect(payrollCost(e)).toBeCloseTo(100_000 * 1.3 + 10_000);
  });

  it("directMonthlyCost добавляет прочие расходы", () => {
    const e = makeEmployee({
      grossSalary: 100_000,
      payrollTaxRate: 0.3,
      monthlyBonus: 0,
      benefitsMonthly: 15_000,
    });
    expect(directMonthlyCost(e)).toBeCloseTo(100_000 * 1.3 + 15_000);
  });
});

describe("экономика сотрудника", () => {
  it("считает полную стоимость и себестоимость часа при плановой загрузке", () => {
    const e = makeEmployee({
      grossSalary: 100_000,
      payrollTaxRate: 0.3, // FOT = 130000
      monthlyBonus: 0,
      benefitsMonthly: 0,
      workingDaysPerMonth: 21,
      hoursPerDay: 8, // 168ч норма
      vacationSickDaysPerMonth: 0,
      targetUtilization: 0.5, // 84ч billable
      billingRate: 2000,
      targetMarginPct: 0.2,
    });
    const econ = calcEmployeeEconomics(e, 0);
    expect(econ.fullyLoadedMonthlyCost).toBeCloseTo(130_000);
    expect(econ.availableWorkHours).toBe(168);
    expect(econ.billableHoursAtTarget).toBeCloseTo(84);
    expect(econ.costPerHourAtTarget).toBeCloseTo(130_000 / 84);
  });

  it("точка безубыточности = FLMC / ставка", () => {
    const e = makeEmployee({
      grossSalary: 100_000,
      payrollTaxRate: 0.3,
      billingRate: 2500,
    });
    const econ = calcEmployeeEconomics(e, 20_000);
    const flmc = 130_000 + 20_000;
    expect(econ.fullyLoadedMonthlyCost).toBeCloseTo(flmc);
    expect(econ.breakEvenHours).toBeCloseTo(flmc / 2500);
  });

  it("часы для целевой рентабельности растут с ростом целевой маржи", () => {
    const base = makeEmployee({ billingRate: 3000, targetMarginPct: 0.1 });
    const high = makeEmployee({ billingRate: 3000, targetMarginPct: 0.4 });
    const econBase = calcEmployeeEconomics(base, 0);
    const econHigh = calcEmployeeEconomics(high, 0);
    expect(econHigh.hoursForTargetMargin).toBeGreaterThan(
      econBase.hoursForTargetMargin,
    );
  });

  it("рекомендуемая ставка обеспечивает целевую рентабельность при плановой загрузке", () => {
    const e = makeEmployee({ targetUtilization: 0.7, targetMarginPct: 0.25 });
    const econ = calcEmployeeEconomics(e, 10_000);
    const recomputedRevenue = econ.recommendedRate * econ.billableHoursAtTarget;
    const recomputedProfit = recomputedRevenue - econ.fullyLoadedMonthlyCost;
    expect(recomputedProfit / recomputedRevenue).toBeCloseTo(0.25, 5);
  });

  it("прибыль при плановой загрузке растёт при повышении ставки", () => {
    const low = makeEmployee({ billingRate: 1500 });
    const high = makeEmployee({ billingRate: 3000 });
    expect(calcEmployeeEconomics(high, 0).profitAtTarget).toBeGreaterThan(
      calcEmployeeEconomics(low, 0).profitAtTarget,
    );
  });
});

describe("чувствительность к загрузке", () => {
  it("себестоимость часа падает при росте загрузки", () => {
    const e = makeEmployee();
    const points = utilizationSensitivity(e, 10_000, 0.25);
    for (let i = 1; i < points.length; i++) {
      expect(points[i].costPerHour).toBeLessThanOrEqual(points[i - 1].costPerHour + 1e-9);
    }
  });

  it("последняя точка соответствует 100% загрузке", () => {
    const e = makeEmployee();
    const points = utilizationSensitivity(e, 0, 0.25);
    expect(points[points.length - 1].utilization).toBe(1);
  });
});

describe("распределение накладных расходов", () => {
  function makeState(): FirmState {
    return {
      settings: {
        name: "Тест",
        overheadItems: [
          { id: "o1", name: "Аренда", monthlyAmount: 60_000 },
          { id: "o2", name: "ПО", monthlyAmount: 30_000 },
        ],
        allocationMethod: "equal",
      },
      employees: [
        makeEmployee({ id: "e1", grossSalary: 100_000 }),
        makeEmployee({ id: "e2", grossSalary: 200_000 }),
      ],
      clients: [],
      allocations: [],
    };
  }

  it("равномерное распределение делит поровну", () => {
    const state = makeState();
    const alloc = allocateOverhead(state);
    expect(alloc.e1).toBeCloseTo(45_000);
    expect(alloc.e2).toBeCloseTo(45_000);
  });

  it("распределение по ФОТ пропорционально прямым затратам", () => {
    const state = makeState();
    state.settings.allocationMethod = "byPayroll";
    const alloc = allocateOverhead(state);
    // e2 имеет вдвое больший оклад -> вдвое больше прямых затрат -> вдвое больше overhead
    expect(alloc.e2 / alloc.e1).toBeCloseTo(2, 1);
    expect(alloc.e1 + alloc.e2).toBeCloseTo(90_000);
  });

  it("ручной override исключается из общего пула, но учитывается в сумме", () => {
    const state = makeState();
    state.employees[0].overheadOverride = 50_000;
    const alloc = allocateOverhead(state);
    expect(alloc.e1).toBe(50_000);
    expect(alloc.e2).toBeCloseTo(40_000); // 90000 - 50000 остаток на одного
  });

  it("сотрудник, исключённый из распределения, не получает долю", () => {
    const state = makeState();
    state.employees[0].includeInOverheadAllocation = false;
    const alloc = allocateOverhead(state);
    expect(alloc.e1).toBe(0);
    expect(alloc.e2).toBeCloseTo(90_000);
  });
});

describe("экономика клиента и фирмы", () => {
  it("считает выручку/себестоимость/прибыль по клиенту через нескольких сотрудников", () => {
    const e1 = makeEmployee({ id: "e1", billingRate: 2000, targetUtilization: 0.75 });
    const e2 = makeEmployee({ id: "e2", billingRate: 3000, targetUtilization: 0.75 });
    const econByEmployee = {
      e1: calcEmployeeEconomics(e1, 0),
      e2: calcEmployeeEconomics(e2, 0),
    };
    const allocations = [
      { id: "a1", clientId: "c1", employeeId: "e1", hoursPerMonth: 10, rateOverride: null },
      { id: "a2", clientId: "c1", employeeId: "e2", hoursPerMonth: 5, rateOverride: null },
    ];
    const client = calcClientEconomics("c1", allocations, [e1, e2], econByEmployee);
    expect(client.totalHours).toBe(15);
    expect(client.revenue).toBeCloseTo(10 * 2000 + 5 * 3000);
    expect(client.cost).toBeCloseTo(
      10 * econByEmployee.e1.costPerHourAtTarget +
        5 * econByEmployee.e2.costPerHourAtTarget,
    );
    expect(client.profit).toBeCloseTo(client.revenue - client.cost);
  });

  it("итоги фирмы агрегируют сотрудников и фактические часы клиентов", () => {
    const employees = [
      makeEmployee({ id: "e1", billingRate: 2000 }),
      makeEmployee({ id: "e2", billingRate: 2500 }),
    ];
    const state: FirmState = {
      settings: {
        name: "Тест",
        overheadItems: [{ id: "o1", name: "Аренда", monthlyAmount: 20_000 }],
        allocationMethod: "equal",
      },
      employees,
      clients: [{ id: "c1", name: "ООО Ромашка" }],
      allocations: [
        { id: "a1", clientId: "c1", employeeId: "e1", hoursPerMonth: 40, rateOverride: null },
      ],
    };
    const overhead = allocateOverhead(state);
    const econByEmployee = Object.fromEntries(
      employees.map((e) => [e.id, calcEmployeeEconomics(e, overhead[e.id])]),
    );
    const firm = calcFirmEconomics(state, econByEmployee);
    expect(firm.totalOverhead).toBe(20_000);
    expect(firm.totalActualRevenue).toBeCloseTo(40 * 2000);
    expect(firm.totalActualBillableHours).toBe(40);
    expect(firm.totalFullyLoadedCost).toBeCloseTo(
      econByEmployee.e1.fullyLoadedMonthlyCost + econByEmployee.e2.fullyLoadedMonthlyCost,
    );
  });
});
