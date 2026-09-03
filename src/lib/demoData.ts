import { v4 as uuid } from "uuid";
import type { FirmState } from "./types";

export function buildDemoState(): FirmState {
  const eGlavbuh = uuid();
  const eBuhgalter = uuid();
  const eMladshiy = uuid();
  const eNalog = uuid();

  const cRomashka = uuid();
  const cVektor = uuid();
  const cAlfaStroy = uuid();
  const cSmirnov = uuid();

  return {
    settings: {
      name: "ООО «ФинЭксперт»",
      allocationMethod: "byPayroll",
      overheadItems: [
        { id: uuid(), name: "Аренда офиса", monthlyAmount: 80_000 },
        { id: uuid(), name: "ПО и лицензии (1С, СБИС, ЭДО)", monthlyAmount: 25_000 },
        { id: uuid(), name: "Связь и интернet", monthlyAmount: 8_000 },
        { id: uuid(), name: "Банковское обслуживание", monthlyAmount: 5_000 },
        { id: uuid(), name: "Маркетинг и реклама", monthlyAmount: 20_000 },
        { id: uuid(), name: "Администрирование (руководитель, HR)", monthlyAmount: 60_000 },
        { id: uuid(), name: "Канцелярия и прочее", monthlyAmount: 7_000 },
      ],
    },
    employees: [
      {
        id: eGlavbuh,
        name: "Иванова Мария",
        role: "Главный бухгалтер",
        grossSalary: 120_000,
        payrollTaxRate: 0.302,
        monthlyBonus: 10_000,
        benefitsMonthly: 8_000,
        workingDaysPerMonth: 21,
        hoursPerDay: 8,
        vacationSickDaysPerMonth: 2.5,
        targetUtilization: 0.65,
        billingRate: 2_500,
        targetMarginPct: 0.25,
        overheadOverride: null,
        includeInOverheadAllocation: true,
      },
      {
        id: eBuhgalter,
        name: "Петров Сергей",
        role: "Бухгалтер",
        grossSalary: 80_000,
        payrollTaxRate: 0.302,
        monthlyBonus: 5_000,
        benefitsMonthly: 5_000,
        workingDaysPerMonth: 21,
        hoursPerDay: 8,
        vacationSickDaysPerMonth: 2.5,
        targetUtilization: 0.75,
        billingRate: 1_800,
        targetMarginPct: 0.2,
        overheadOverride: null,
        includeInOverheadAllocation: true,
      },
      {
        id: eMladshiy,
        name: "Сидорова Анна",
        role: "Младший бухгалтер",
        grossSalary: 60_000,
        payrollTaxRate: 0.302,
        monthlyBonus: 0,
        benefitsMonthly: 4_000,
        workingDaysPerMonth: 21,
        hoursPerDay: 8,
        vacationSickDaysPerMonth: 2.5,
        targetUtilization: 0.8,
        billingRate: 1_200,
        targetMarginPct: 0.15,
        overheadOverride: null,
        includeInOverheadAllocation: true,
      },
      {
        id: eNalog,
        name: "Козлов Дмитрий",
        role: "Налоговый консультант",
        grossSalary: 150_000,
        payrollTaxRate: 0.302,
        monthlyBonus: 15_000,
        benefitsMonthly: 10_000,
        workingDaysPerMonth: 21,
        hoursPerDay: 8,
        vacationSickDaysPerMonth: 2.5,
        targetUtilization: 0.6,
        billingRate: 3_500,
        targetMarginPct: 0.3,
        overheadOverride: null,
        includeInOverheadAllocation: true,
      },
    ],
    clients: [
      { id: cRomashka, name: "ООО «Ромашка»" },
      { id: cVektor, name: "ООО «Вектор»" },
      { id: cAlfaStroy, name: "ООО «Альфа-Строй»" },
      { id: cSmirnov, name: "ИП Смирнов А.В." },
    ],
    allocations: [
      { id: uuid(), clientId: cRomashka, employeeId: eBuhgalter, hoursPerMonth: 30, rateOverride: null },
      { id: uuid(), clientId: cRomashka, employeeId: eGlavbuh, hoursPerMonth: 5, rateOverride: null },
      { id: uuid(), clientId: cVektor, employeeId: eMladshiy, hoursPerMonth: 25, rateOverride: null },
      { id: uuid(), clientId: cVektor, employeeId: eBuhgalter, hoursPerMonth: 10, rateOverride: null },
      { id: uuid(), clientId: cAlfaStroy, employeeId: eGlavbuh, hoursPerMonth: 20, rateOverride: null },
      { id: uuid(), clientId: cAlfaStroy, employeeId: eNalog, hoursPerMonth: 15, rateOverride: null },
      { id: uuid(), clientId: cSmirnov, employeeId: eMladshiy, hoursPerMonth: 12, rateOverride: null },
      { id: uuid(), clientId: cSmirnov, employeeId: eNalog, hoursPerMonth: 6, rateOverride: null },
    ],
  };
}
