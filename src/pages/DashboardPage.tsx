import {
  Bar,
  BarChart,
  CartesianGrid,
  Cell,
  Legend,
  ResponsiveContainer,
  Tooltip,
  XAxis,
  YAxis,
} from "recharts";
import { KpiCard } from "../components/KpiCard";
import { formatMoney, formatMoneyPerHour, formatPercent } from "../lib/format";
import { useFirmStore } from "../store/useFirmStore";
import { useFirmEconomics } from "../lib/useFirmEconomics";

export function DashboardPage() {
  const employees = useFirmStore((s) => s.employees);
  const clients = useFirmStore((s) => s.clients);
  const { employeeEconomics, clientEconomics, firm } = useFirmEconomics();

  const profitTone = firm.totalActualProfit >= 0 ? "good" : "bad";
  const marginTone =
    firm.actualMargin >= 0.2 ? "good" : firm.actualMargin >= 0 ? "warn" : "bad";

  const employeeChartData = employees.map((e) => {
    const econ = employeeEconomics[e.id];
    return {
      name: e.name.split(" ")[0],
      Прибыль: Math.round(econ?.profitAtTarget ?? 0),
      Себестоимость: Math.round(econ?.fullyLoadedMonthlyCost ?? 0),
    };
  });

  const clientChartData = clients.map((c) => {
    const econ = clientEconomics[c.id];
    return {
      name: c.name,
      Прибыль: Math.round(econ?.profit ?? 0),
      margin: econ?.margin ?? 0,
    };
  });

  return (
    <div className="flex flex-col gap-6">
      <section>
        <h2 className="mb-3 text-sm font-semibold uppercase tracking-wide text-slate-500">
          Факт (по загруженным клиентам и часам)
        </h2>
        <div className="grid grid-cols-2 gap-3 sm:grid-cols-3 lg:grid-cols-4">
          <KpiCard label="Выручка" value={formatMoney(firm.totalActualRevenue)} />
          <KpiCard
            label="Полная себестоимость команды"
            value={formatMoney(firm.totalActualCost)}
            sub="ФОТ + взносы + доп.расходы + накладные"
          />
          <KpiCard
            label="Прибыль"
            value={formatMoney(firm.totalActualProfit)}
            tone={profitTone}
          />
          <KpiCard
            label="Рентабельность"
            value={formatPercent(firm.actualMargin, 1)}
            tone={marginTone}
          />
          <KpiCard
            label="Фактическая загрузка"
            value={formatPercent(firm.avgActualUtilization, 1)}
            sub={`${Math.round(firm.totalActualBillableHours)} ч из ${Math.round(firm.totalAvailableHours)} доступных`}
          />
          <KpiCard label="Накладные расходы фирмы" value={formatMoney(firm.totalOverhead)} />
        </div>
      </section>

      <section>
        <h2 className="mb-3 text-sm font-semibold uppercase tracking-wide text-slate-500">
          План (при целевой загрузке по каждому сотруднику)
        </h2>
        <div className="grid grid-cols-2 gap-3 sm:grid-cols-3 lg:grid-cols-4">
          <KpiCard label="Плановая выручка" value={formatMoney(firm.totalRevenueAtTarget)} />
          <KpiCard label="Плановая прибыль" value={formatMoney(firm.totalProfitAtTarget)} />
          <KpiCard label="Плановая рентабельность" value={formatPercent(firm.marginAtTarget, 1)} />
          <KpiCard label="Средняя целевая загрузка" value={formatPercent(firm.avgTargetUtilization, 1)} />
        </div>
      </section>

      <section className="rounded-xl border border-slate-200 bg-white p-4 shadow-sm dark:border-slate-700 dark:bg-slate-800">
        <h2 className="mb-3 text-sm font-semibold text-slate-700 dark:text-slate-200">
          Прибыль и себестоимость по сотрудникам (при плановой загрузке)
        </h2>
        <div style={{ width: "100%", height: 280 }}>
          <ResponsiveContainer>
            <BarChart data={employeeChartData}>
              <CartesianGrid strokeDasharray="3 3" stroke="#e2e8f0" />
              <XAxis dataKey="name" tick={{ fontSize: 12 }} />
              <YAxis tick={{ fontSize: 12 }} />
              <Tooltip formatter={(v) => formatMoney(Number(v))} />
              <Legend />
              <Bar dataKey="Себестоимость" fill="#94a3b8" radius={[4, 4, 0, 0]} />
              <Bar dataKey="Прибыль" fill="#059669" radius={[4, 4, 0, 0]}>
                {employeeChartData.map((d, i) => (
                  <Cell key={i} fill={d["Прибыль"] >= 0 ? "#059669" : "#e11d48"} />
                ))}
              </Bar>
            </BarChart>
          </ResponsiveContainer>
        </div>
      </section>

      <section className="rounded-xl border border-slate-200 bg-white p-4 shadow-sm dark:border-slate-700 dark:bg-slate-800">
        <h2 className="mb-3 text-sm font-semibold text-slate-700 dark:text-slate-200">
          Прибыль по клиентам (факт)
        </h2>
        <div style={{ width: "100%", height: 280 }}>
          <ResponsiveContainer>
            <BarChart data={clientChartData} layout="vertical" margin={{ left: 24 }}>
              <CartesianGrid strokeDasharray="3 3" stroke="#e2e8f0" />
              <XAxis type="number" tick={{ fontSize: 12 }} />
              <YAxis type="category" dataKey="name" width={140} tick={{ fontSize: 12 }} />
              <Tooltip formatter={(v) => formatMoney(Number(v))} />
              <Bar dataKey="Прибыль" fill="#059669" radius={[0, 4, 4, 0]}>
                {clientChartData.map((d, i) => (
                  <Cell key={i} fill={d["Прибыль"] >= 0 ? "#059669" : "#e11d48"} />
                ))}
              </Bar>
            </BarChart>
          </ResponsiveContainer>
        </div>
      </section>

      <section className="overflow-x-auto rounded-xl border border-slate-200 bg-white shadow-sm dark:border-slate-700 dark:bg-slate-800">
        <h2 className="p-4 pb-0 text-sm font-semibold text-slate-700 dark:text-slate-200">
          Минимальная выработка по сотрудникам
        </h2>
        <table className="mt-3 w-full min-w-[720px] text-sm">
          <thead>
            <tr className="border-b border-slate-200 text-left text-xs uppercase tracking-wide text-slate-500 dark:border-slate-700">
              <th className="px-4 py-2">Сотрудник</th>
              <th className="px-4 py-2">Себестоимость часа</th>
              <th className="px-4 py-2">Безубыточность, ч/мес</th>
              <th className="px-4 py-2">Безубыточность, загрузка</th>
              <th className="px-4 py-2">Часы на целевую маржу</th>
              <th className="px-4 py-2">Рекоменд. ставка</th>
            </tr>
          </thead>
          <tbody>
            {employees.map((e) => {
              const econ = employeeEconomics[e.id];
              if (!econ) return null;
              const overBudget = econ.breakEvenUtilization > 1;
              return (
                <tr key={e.id} className="border-b border-slate-100 last:border-0 dark:border-slate-700/60">
                  <td className="px-4 py-2 font-medium text-slate-800 dark:text-slate-100">
                    {e.name}
                    <div className="text-xs font-normal text-slate-400">{e.role}</div>
                  </td>
                  <td className="px-4 py-2">{formatMoneyPerHour(econ.costPerHourAtTarget)}</td>
                  <td className="px-4 py-2">{econ.breakEvenHours.toFixed(1)} ч</td>
                  <td className={`px-4 py-2 ${overBudget ? "text-rose-600 dark:text-rose-400" : ""}`}>
                    {formatPercent(econ.breakEvenUtilization, 1)}
                    {overBudget && " ⚠"}
                  </td>
                  <td className="px-4 py-2">{econ.hoursForTargetMargin.toFixed(1)} ч</td>
                  <td className="px-4 py-2">{formatMoneyPerHour(econ.recommendedRate)}</td>
                </tr>
              );
            })}
          </tbody>
        </table>
      </section>
    </div>
  );
}
