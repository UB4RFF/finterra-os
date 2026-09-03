// Все денежные суммы — в рублях, если не указано иное.
// Все доли (rate, utilization, margin) — числа от 0 до 1 (0.3 = 30%).

export interface OverheadItem {
  id: string;
  name: string;
  monthlyAmount: number;
}

export type OverheadAllocationMethod = "equal" | "byPayroll" | "byHours";

export interface FirmSettings {
  name: string;
  overheadItems: OverheadItem[];
  allocationMethod: OverheadAllocationMethod;
}

export interface Employee {
  id: string;
  name: string;
  role: string;
  /** Оклад по договору, руб/мес, до начисления страховых взносов и до вычета НДФЛ */
  grossSalary: number;
  /** Страховые взносы работодателя, доля от оклада+премии (РФ по умолчанию ~0.302) */
  payrollTaxRate: number;
  /** Средние премии/бонусы, руб/мес */
  monthlyBonus: number;
  /** ДМС, обучение, техника/амортизация, связь, ПО — прочие расходы на сотрудника, руб/мес */
  benefitsMonthly: number;
  /** Рабочих дней в месяце (норма) */
  workingDaysPerMonth: number;
  /** Часов в рабочем дне */
  hoursPerDay: number;
  /** Отпуск + больничные, в среднем дней в месяц */
  vacationSickDaysPerMonth: number;
  /** Плановая загрузка на клиентские (billable) задачи, доля от доступного рабочего времени */
  targetUtilization: number;
  /** Ставка выставления клиенту, руб/час */
  billingRate: number;
  /** Целевая рентабельность (маржа к выручке), доля */
  targetMarginPct: number;
  /** Ручное переопределение доли накладных расходов, руб/мес (если не задано — считается автоматически) */
  overheadOverride: number | null;
  /** Учитывать ли сотрудника при распределении накладных расходов фирмы */
  includeInOverheadAllocation: boolean;
}

export interface Client {
  id: string;
  name: string;
}

export interface TimeAllocation {
  id: string;
  clientId: string;
  employeeId: string;
  /** Часов в месяц, которые сотрудник тратит на клиента */
  hoursPerMonth: number;
  /** Переопределение ставки для этого клиента, руб/час (если не задано — берётся ставка сотрудника) */
  rateOverride: number | null;
}

export interface FirmState {
  settings: FirmSettings;
  employees: Employee[];
  clients: Client[];
  allocations: TimeAllocation[];
}
