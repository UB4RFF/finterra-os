import type {
  Employee,
  FirmState,
  OverheadAllocationMethod,
  TimeAllocation,
} from "./types";

/** Норма рабочего времени в месяц (без вычета отпусков/больничных), ч */
export function standardMonthlyHours(e: Employee): number {
  return e.workingDaysPerMonth * e.hoursPerDay;
}

/** Оплачиваемое отпускное/больничное время, ч/мес */
export function paidAbsenceHours(e: Employee): number {
  return e.vacationSickDaysPerMonth * e.hoursPerDay;
}

/** Фактически доступное рабочее время (сотрудник физически на работе), ч/мес */
export function availableWorkHours(e: Employee): number {
  return Math.max(0, standardMonthlyHours(e) - paidAbsenceHours(e));
}

/** Фонд оплаты труда с начислениями (оклад + взносы + премии), руб/мес */
export function payrollCost(e: Employee): number {
  return e.grossSalary * (1 + e.payrollTaxRate) + e.monthlyBonus;
}

/** Прямые затраты на сотрудника без учёта накладных расходов фирмы, руб/мес */
export function directMonthlyCost(e: Employee): number {
  return payrollCost(e) + e.benefitsMonthly;
}

/** Распределение накладных расходов фирмы между сотрудниками */
export function allocateOverhead(state: FirmState): Record<string, number> {
  const { employees, settings } = state;
  const totalOverhead = settings.overheadItems.reduce(
    (sum, item) => sum + item.monthlyAmount,
    0,
  );

  const result: Record<string, number> = {};
  for (const e of employees) result[e.id] = 0;

  const pool = employees.filter(
    (e) => e.includeInOverheadAllocation && e.overheadOverride === null,
  );
  const overridden = employees.filter((e) => e.overheadOverride !== null);

  for (const e of overridden) {
    result[e.id] = e.overheadOverride ?? 0;
  }

  const overriddenTotal = overridden.reduce(
    (sum, e) => sum + (e.overheadOverride ?? 0),
    0,
  );
  const remainingOverhead = Math.max(0, totalOverhead - overriddenTotal);

  if (pool.length === 0) return result;

  const weight = weightFn(settings.allocationMethod);
  const totalWeight = pool.reduce((sum, e) => sum + weight(e), 0);

  for (const e of pool) {
    const share = totalWeight > 0 ? weight(e) / totalWeight : 1 / pool.length;
    result[e.id] = remainingOverhead * share;
  }

  return result;
}

function weightFn(
  method: OverheadAllocationMethod,
): (e: Employee) => number {
  switch (method) {
    case "byPayroll":
      return (e) => directMonthlyCost(e);
    case "byHours":
      return (e) => availableWorkHours(e);
    default:
      return () => 1;
  }
}

export interface EmployeeEconomics {
  employeeId: string;
  standardMonthlyHours: number;
  paidAbsenceHours: number;
  availableWorkHours: number;
  payrollCost: number;
  directMonthlyCost: number;
  allocatedOverhead: number;
  /** Полная (fully-loaded) стоимость сотрудника для фирмы, руб/мес */
  fullyLoadedMonthlyCost: number;
  billableHoursAtTarget: number;
  /** Себестоимость часа при плановой загрузке, руб/ч */
  costPerHourAtTarget: number;
  /** Теоретический минимум себестоимости часа при 100% загрузке, руб/ч */
  costPerHourAtFullUtilization: number;
  /** Часов в месяц, чтобы выйти в ноль по прибыли при текущей ставке */
  breakEvenHours: number;
  /** Загрузка (доля от доступного времени), чтобы выйти в ноль */
  breakEvenUtilization: number;
  /** Часов в месяц, чтобы выйти на целевую рентабельность при текущей ставке */
  hoursForTargetMargin: number;
  /** Загрузка, чтобы выйти на целевую рентабельность */
  utilizationForTargetMargin: number;
  /** Рекомендуемая ставка при плановой загрузке и целевой рентабельности, руб/ч */
  recommendedRate: number;
  revenueAtTarget: number;
  profitAtTarget: number;
  marginAtTarget: number;
}

export function calcEmployeeEconomics(
  e: Employee,
  allocatedOverhead: number,
): EmployeeEconomics {
  const stdHours = standardMonthlyHours(e);
  const absence = paidAbsenceHours(e);
  const available = availableWorkHours(e);
  const direct = directMonthlyCost(e);
  const flmc = direct + allocatedOverhead;

  const billableAtTarget = available * clamp01(e.targetUtilization);
  const costPerHourAtTarget = safeDiv(flmc, billableAtTarget);
  const costPerHourAtFullUtilization = safeDiv(flmc, available);

  const breakEvenHours = safeDiv(flmc, e.billingRate);
  const breakEvenUtilization = safeDiv(breakEvenHours, available);

  const marginDenominator = 1 - clamp01(e.targetMarginPct);
  const hoursForTargetMargin =
    marginDenominator > 0
      ? safeDiv(flmc, e.billingRate * marginDenominator)
      : Number.POSITIVE_INFINITY;
  const utilizationForTargetMargin = safeDiv(hoursForTargetMargin, available);

  const recommendedRate =
    marginDenominator > 0 && billableAtTarget > 0
      ? flmc / (billableAtTarget * marginDenominator)
      : 0;

  const revenueAtTarget = e.billingRate * billableAtTarget;
  const profitAtTarget = revenueAtTarget - flmc;
  const marginAtTarget = safeDiv(profitAtTarget, revenueAtTarget);

  return {
    employeeId: e.id,
    standardMonthlyHours: stdHours,
    paidAbsenceHours: absence,
    availableWorkHours: available,
    payrollCost: payrollCost(e),
    directMonthlyCost: direct,
    allocatedOverhead,
    fullyLoadedMonthlyCost: flmc,
    billableHoursAtTarget: billableAtTarget,
    costPerHourAtTarget,
    costPerHourAtFullUtilization,
    breakEvenHours,
    breakEvenUtilization,
    hoursForTargetMargin,
    utilizationForTargetMargin,
    recommendedRate,
    revenueAtTarget,
    profitAtTarget,
    marginAtTarget,
  };
}

export interface UtilizationPoint {
  utilization: number;
  billableHours: number;
  costPerHour: number;
  revenue: number;
  profit: number;
  margin: number;
}

/** Кривая чувствительности: себестоимость часа / прибыль / маржа в зависимости от загрузки */
export function utilizationSensitivity(
  e: Employee,
  allocatedOverhead: number,
  step = 0.05,
): UtilizationPoint[] {
  const available = availableWorkHours(e);
  const flmc = directMonthlyCost(e) + allocatedOverhead;
  const points: UtilizationPoint[] = [];

  for (let u = step; u <= 1 + 1e-9; u += step) {
    const utilization = Math.min(1, Number(u.toFixed(4)));
    const billableHours = available * utilization;
    const costPerHour = safeDiv(flmc, billableHours);
    const revenue = e.billingRate * billableHours;
    const profit = revenue - flmc;
    const margin = safeDiv(profit, revenue);
    points.push({ utilization, billableHours, costPerHour, revenue, profit, margin });
  }
  return points;
}

export interface ClientEconomics {
  clientId: string;
  totalHours: number;
  revenue: number;
  cost: number;
  profit: number;
  margin: number;
  byEmployee: {
    employeeId: string;
    hours: number;
    rate: number;
    revenue: number;
    cost: number;
    profit: number;
  }[];
}

export function calcClientEconomics(
  clientId: string,
  allocations: TimeAllocation[],
  employees: Employee[],
  employeeEconomics: Record<string, EmployeeEconomics>,
): ClientEconomics {
  const rows = allocations.filter((a) => a.clientId === clientId);
  const byEmployee = rows.map((a) => {
    const emp = employees.find((e) => e.id === a.employeeId);
    const rate = a.rateOverride ?? emp?.billingRate ?? 0;
    const costPerHour =
      employeeEconomics[a.employeeId]?.costPerHourAtTarget ?? 0;
    const revenue = rate * a.hoursPerMonth;
    const cost = costPerHour * a.hoursPerMonth;
    return {
      employeeId: a.employeeId,
      hours: a.hoursPerMonth,
      rate,
      revenue,
      cost,
      profit: revenue - cost,
    };
  });

  const totalHours = byEmployee.reduce((s, r) => s + r.hours, 0);
  const revenue = byEmployee.reduce((s, r) => s + r.revenue, 0);
  const cost = byEmployee.reduce((s, r) => s + r.cost, 0);
  const profit = revenue - cost;

  return {
    clientId,
    totalHours,
    revenue,
    cost,
    profit,
    margin: safeDiv(profit, revenue),
    byEmployee,
  };
}

export interface FirmEconomics {
  totalOverhead: number;
  totalFullyLoadedCost: number;
  totalRevenueAtTarget: number;
  totalProfitAtTarget: number;
  marginAtTarget: number;
  totalActualRevenue: number;
  totalActualCost: number;
  totalActualProfit: number;
  actualMargin: number;
  avgTargetUtilization: number;
  avgActualUtilization: number;
  totalAvailableHours: number;
  totalActualBillableHours: number;
}

export function calcFirmEconomics(
  state: FirmState,
  employeeEconomics: Record<string, EmployeeEconomics>,
): FirmEconomics {
  const { employees, settings, allocations } = state;
  const totalOverhead = settings.overheadItems.reduce(
    (s, i) => s + i.monthlyAmount,
    0,
  );

  let totalFullyLoadedCost = 0;
  let totalRevenueAtTarget = 0;
  let totalAvailableHours = 0;
  let totalTargetBillableHours = 0;

  for (const e of employees) {
    const econ = employeeEconomics[e.id];
    if (!econ) continue;
    totalFullyLoadedCost += econ.fullyLoadedMonthlyCost;
    totalRevenueAtTarget += econ.revenueAtTarget;
    totalAvailableHours += econ.availableWorkHours;
    totalTargetBillableHours += econ.billableHoursAtTarget;
  }

  const actualHoursByEmployee: Record<string, number> = {};
  for (const a of allocations) {
    actualHoursByEmployee[a.employeeId] =
      (actualHoursByEmployee[a.employeeId] ?? 0) + a.hoursPerMonth;
  }

  let totalActualRevenue = 0;
  let totalActualBillableHours = 0;
  for (const a of allocations) {
    const emp = employees.find((e) => e.id === a.employeeId);
    const rate = a.rateOverride ?? emp?.billingRate ?? 0;
    totalActualRevenue += rate * a.hoursPerMonth;
    totalActualBillableHours += a.hoursPerMonth;
  }

  const totalActualCost = totalFullyLoadedCost;
  const totalActualProfit = totalActualRevenue - totalActualCost;

  return {
    totalOverhead,
    totalFullyLoadedCost,
    totalRevenueAtTarget,
    totalProfitAtTarget: totalRevenueAtTarget - totalFullyLoadedCost,
    marginAtTarget: safeDiv(
      totalRevenueAtTarget - totalFullyLoadedCost,
      totalRevenueAtTarget,
    ),
    totalActualRevenue,
    totalActualCost,
    totalActualProfit,
    actualMargin: safeDiv(totalActualProfit, totalActualRevenue),
    avgTargetUtilization: safeDiv(totalTargetBillableHours, totalAvailableHours),
    avgActualUtilization: safeDiv(totalActualBillableHours, totalAvailableHours),
    totalAvailableHours,
    totalActualBillableHours,
  };
}

export function safeDiv(a: number, b: number): number {
  if (!Number.isFinite(a) || !Number.isFinite(b) || b === 0) return 0;
  return a / b;
}

export function clamp01(x: number): number {
  return Math.min(1, Math.max(0, x));
}
