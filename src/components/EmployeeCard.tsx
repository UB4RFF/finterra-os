import { useState } from "react";
import {
  CartesianGrid,
  Legend,
  Line,
  LineChart,
  ReferenceLine,
  ResponsiveContainer,
  Tooltip,
  XAxis,
  YAxis,
} from "recharts";
import { utilizationSensitivity } from "../lib/calculations";
import { formatMoney, formatMoneyPerHour, formatPercent } from "../lib/format";
import type { Employee } from "../lib/types";
import { useFirmStore } from "../store/useFirmStore";
import type { EmployeeEconomics } from "../lib/calculations";
import { NumberField } from "./NumberField";

interface EmployeeCardProps {
  employee: Employee;
  economics: EmployeeEconomics;
  allocatedOverhead: number;
}

export function EmployeeCard({ employee, economics, allocatedOverhead }: EmployeeCardProps) {
  const updateEmployee = useFirmStore((s) => s.updateEmployee);
  const removeEmployee = useFirmStore((s) => s.removeEmployee);
  const [expanded, setExpanded] = useState(false);

  const patch = (p: Partial<Employee>) => updateEmployee(employee.id, p);

  const overBreakEven = economics.breakEvenUtilization > 1;
  const belowTargetMargin = economics.marginAtTarget < employee.targetMarginPct - 1e-6;

  const chartData = expanded
    ? utilizationSensitivity(employee, allocatedOverhead, 0.05).map((p) => ({
        utilization: Math.round(p.utilization * 100),
        "Себестоимость часа": Math.round(p.costPerHour),
        "Прибыль": Math.round(p.profit),
      }))
    : [];

  return (
    <div className="rounded-xl border border-slate-200 bg-white shadow-sm dark:border-slate-700 dark:bg-slate-800">
      <div className="flex flex-wrap items-center justify-between gap-2 border-b border-slate-100 p-4 dark:border-slate-700/60">
        <div className="flex flex-1 flex-wrap items-center gap-2">
          <input
            className="min-w-[10rem] rounded-md border border-slate-300 bg-white px-2 py-1.5 text-sm font-semibold text-slate-900 shadow-sm focus:border-indigo-500 focus:outline-none dark:border-slate-600 dark:bg-slate-800 dark:text-slate-100"
            value={employee.name}
            onChange={(ev) => patch({ name: ev.target.value })}
          />
          <input
            className="min-w-[8rem] rounded-md border border-slate-300 bg-white px-2 py-1.5 text-sm text-slate-500 shadow-sm focus:border-indigo-500 focus:outline-none dark:border-slate-600 dark:bg-slate-800 dark:text-slate-300"
            value={employee.role}
            onChange={(ev) => patch({ role: ev.target.value })}
          />
        </div>
        <div className="flex items-center gap-2">
          <button
            className="rounded-md px-2 py-1 text-sm text-indigo-600 hover:bg-indigo-50 dark:hover:bg-indigo-950"
            onClick={() => setExpanded((v) => !v)}
          >
            {expanded ? "Скрыть график" : "График по загрузке"}
          </button>
          <button
            className="rounded-md px-2 py-1 text-sm text-rose-600 hover:bg-rose-50 dark:hover:bg-rose-950"
            onClick={() => removeEmployee(employee.id)}
          >
            Удалить
          </button>
        </div>
      </div>

      <div className="grid grid-cols-1 gap-6 p-4 md:grid-cols-3">
        <div className="grid grid-cols-2 gap-3">
          <NumberField label="Оклад, руб/мес" value={employee.grossSalary} step={1000} onChange={(v) => patch({ grossSalary: v })} />
          <NumberField label="Взносы (СВ)" value={employee.payrollTaxRate} step={0.5} asPercent onChange={(v) => patch({ payrollTaxRate: v })} />
          <NumberField label="Премии, руб/мес" value={employee.monthlyBonus} step={500} onChange={(v) => patch({ monthlyBonus: v })} />
          <NumberField label="Прочие расходы, руб/мес" value={employee.benefitsMonthly} step={500} hint="ДМС, обучение, техника, связь" onChange={(v) => patch({ benefitsMonthly: v })} />
          <NumberField label="Рабочих дней/мес" value={employee.workingDaysPerMonth} step={0.5} onChange={(v) => patch({ workingDaysPerMonth: v })} />
          <NumberField label="Часов/день" value={employee.hoursPerDay} step={0.5} onChange={(v) => patch({ hoursPerDay: v })} />
          <NumberField label="Отпуск+больн., дней/мес" value={employee.vacationSickDaysPerMonth} step={0.25} onChange={(v) => patch({ vacationSickDaysPerMonth: v })} />
          <NumberField label="Плановая загрузка" value={employee.targetUtilization} step={1} asPercent onChange={(v) => patch({ targetUtilization: v })} />
          <NumberField label="Ставка клиенту, руб/ч" value={employee.billingRate} step={50} onChange={(v) => patch({ billingRate: v })} />
          <NumberField label="Целевая рентабельность" value={employee.targetMarginPct} step={1} asPercent onChange={(v) => patch({ targetMarginPct: v })} />
        </div>

        <div className="flex flex-col gap-2 rounded-lg bg-slate-50 p-3 text-sm dark:bg-slate-900/50">
          <Row label="Норма часов" value={`${economics.standardMonthlyHours.toFixed(0)} ч`} />
          <Row label="Доступно часов" value={`${economics.availableWorkHours.toFixed(0)} ч`} />
          <Row label="ФОТ с начислениями" value={formatMoney(economics.payrollCost)} />
          <Row label="Прямые затраты" value={formatMoney(economics.directMonthlyCost)} />
          <Row label="Накладные (доля)" value={formatMoney(allocatedOverhead)} />
          <Row label="Полная стоимость (FLMC)" value={formatMoney(economics.fullyLoadedMonthlyCost)} strong />
          <Row label="Billable часов при плане" value={`${economics.billableHoursAtTarget.toFixed(1)} ч`} />
        </div>

        <div className="flex flex-col gap-2 rounded-lg bg-slate-50 p-3 text-sm dark:bg-slate-900/50">
          <Row label="Себестоимость часа (план)" value={formatMoneyPerHour(economics.costPerHourAtTarget)} strong />
          <Row label="Мин. себестоимость (100% загрузка)" value={formatMoneyPerHour(economics.costPerHourAtFullUtilization)} />
          <Row
            label="Безубыточность"
            value={`${economics.breakEvenHours.toFixed(1)} ч (${formatPercent(economics.breakEvenUtilization, 1)})`}
            warn={overBreakEven}
          />
          <Row
            label="Часы на целевую маржу"
            value={`${economics.hoursForTargetMargin.toFixed(1)} ч (${formatPercent(economics.utilizationForTargetMargin, 1)})`}
          />
          <Row label="Рекомендуемая ставка" value={formatMoneyPerHour(economics.recommendedRate)} />
          <Row label="Прибыль при плане" value={formatMoney(economics.profitAtTarget)} strong warn={economics.profitAtTarget < 0} />
          <Row
            label="Рентабельность при плане"
            value={formatPercent(economics.marginAtTarget, 1)}
            warn={belowTargetMargin}
          />
        </div>
      </div>

      {overBreakEven && (
        <p className="border-t border-amber-200 bg-amber-50 px-4 py-2 text-xs text-amber-700 dark:border-amber-900 dark:bg-amber-950/40 dark:text-amber-300">
          ⚠ При текущей ставке точка безубыточности превышает доступное рабочее время — сотрудник не может окупиться
          даже при 100% загрузке. Повысьте ставку или снизьте затраты.
        </p>
      )}

      {expanded && (
        <div className="border-t border-slate-100 p-4 dark:border-slate-700/60">
          <div style={{ width: "100%", height: 260 }}>
            <ResponsiveContainer>
              <LineChart data={chartData}>
                <CartesianGrid strokeDasharray="3 3" stroke="#e2e8f0" />
                <XAxis dataKey="utilization" tickFormatter={(v) => `${v}%`} tick={{ fontSize: 12 }} />
                <YAxis yAxisId="left" tick={{ fontSize: 12 }} />
                <YAxis yAxisId="right" orientation="right" tick={{ fontSize: 12 }} />
                <Tooltip
                  formatter={(v, name) =>
                    name === "Себестоимость часа" ? formatMoneyPerHour(Number(v)) : formatMoney(Number(v))
                  }
                  labelFormatter={(v) => `Загрузка: ${v}%`}
                />
                <Legend />
                <ReferenceLine
                  yAxisId="right"
                  y={0}
                  stroke="#cbd5e1"
                  strokeDasharray="4 4"
                />
                <Line yAxisId="left" type="monotone" dataKey="Себестоимость часа" stroke="#6366f1" strokeWidth={2} dot={false} />
                <Line yAxisId="right" type="monotone" dataKey="Прибыль" stroke="#059669" strokeWidth={2} dot={false} />
              </LineChart>
            </ResponsiveContainer>
          </div>
        </div>
      )}
    </div>
  );
}

function Row({
  label,
  value,
  strong,
  warn,
}: {
  label: string;
  value: string;
  strong?: boolean;
  warn?: boolean;
}) {
  return (
    <div className="flex items-center justify-between gap-2">
      <span className="text-slate-500 dark:text-slate-400">{label}</span>
      <span
        className={[
          strong ? "font-semibold" : "",
          warn ? "text-rose-600 dark:text-rose-400" : "text-slate-800 dark:text-slate-100",
        ].join(" ")}
      >
        {value}
      </span>
    </div>
  );
}
