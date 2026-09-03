import type { OverheadAllocationMethod } from "../lib/types";
import { formatMoney, formatPercent } from "../lib/format";
import { useFirmEconomics } from "../lib/useFirmEconomics";
import { useFirmStore } from "../store/useFirmStore";

const methodLabels: Record<OverheadAllocationMethod, string> = {
  equal: "Поровну между сотрудниками",
  byPayroll: "Пропорционально прямым затратам (ФОТ + доп.расходы)",
  byHours: "Пропорционально доступным рабочим часам",
};

export function OverheadPage() {
  const settings = useFirmStore((s) => s.settings);
  const employees = useFirmStore((s) => s.employees);
  const updateSettings = useFirmStore((s) => s.updateSettings);
  const addOverheadItem = useFirmStore((s) => s.addOverheadItem);
  const updateOverheadItem = useFirmStore((s) => s.updateOverheadItem);
  const removeOverheadItem = useFirmStore((s) => s.removeOverheadItem);
  const updateEmployee = useFirmStore((s) => s.updateEmployee);
  const { overheadByEmployee, firm } = useFirmEconomics();

  return (
    <div className="flex flex-col gap-6">
      <section className="rounded-xl border border-slate-200 bg-white p-4 shadow-sm dark:border-slate-700 dark:bg-slate-800">
        <div className="flex flex-wrap items-end justify-between gap-3">
          <label className="flex flex-col gap-1 text-sm">
            <span className="text-slate-600 dark:text-slate-300">Название фирмы</span>
            <input
              className="rounded-md border border-slate-300 bg-white px-2 py-1.5 text-slate-900 shadow-sm focus:border-indigo-500 focus:outline-none dark:border-slate-600 dark:bg-slate-800 dark:text-slate-100"
              value={settings.name}
              onChange={(ev) => updateSettings({ name: ev.target.value })}
            />
          </label>
          <label className="flex flex-col gap-1 text-sm">
            <span className="text-slate-600 dark:text-slate-300">Метод распределения накладных расходов</span>
            <select
              className="rounded-md border border-slate-300 bg-white px-2 py-1.5 text-slate-900 shadow-sm focus:border-indigo-500 focus:outline-none dark:border-slate-600 dark:bg-slate-800 dark:text-slate-100"
              value={settings.allocationMethod}
              onChange={(ev) =>
                updateSettings({ allocationMethod: ev.target.value as OverheadAllocationMethod })
              }
            >
              {Object.entries(methodLabels).map(([value, label]) => (
                <option key={value} value={value}>
                  {label}
                </option>
              ))}
            </select>
          </label>
        </div>
      </section>

      <section className="rounded-xl border border-slate-200 bg-white p-4 shadow-sm dark:border-slate-700 dark:bg-slate-800">
        <div className="mb-3 flex items-center justify-between">
          <h2 className="text-sm font-semibold text-slate-700 dark:text-slate-200">
            Статьи накладных расходов фирмы, руб/мес
          </h2>
          <button
            className="rounded-md bg-indigo-600 px-3 py-1.5 text-sm font-medium text-white hover:bg-indigo-500"
            onClick={addOverheadItem}
          >
            + Добавить статью
          </button>
        </div>
        <div className="flex flex-col gap-2">
          {settings.overheadItems.map((item) => (
            <div key={item.id} className="flex items-center gap-2">
              <input
                className="flex-1 rounded-md border border-slate-300 bg-white px-2 py-1.5 text-sm text-slate-900 shadow-sm focus:border-indigo-500 focus:outline-none dark:border-slate-600 dark:bg-slate-800 dark:text-slate-100"
                value={item.name}
                onChange={(ev) => updateOverheadItem(item.id, { name: ev.target.value })}
              />
              <input
                type="number"
                className="w-36 rounded-md border border-slate-300 bg-white px-2 py-1.5 text-sm text-slate-900 shadow-sm focus:border-indigo-500 focus:outline-none dark:border-slate-600 dark:bg-slate-800 dark:text-slate-100"
                value={item.monthlyAmount}
                onChange={(ev) =>
                  updateOverheadItem(item.id, { monthlyAmount: Number(ev.target.value) || 0 })
                }
              />
              <button
                className="shrink-0 rounded-md px-2 py-1.5 text-sm text-rose-600 hover:bg-rose-50 dark:hover:bg-rose-950"
                onClick={() => removeOverheadItem(item.id)}
              >
                Удалить
              </button>
            </div>
          ))}
        </div>
        <div className="mt-3 flex justify-end text-sm font-semibold text-slate-700 dark:text-slate-200">
          Итого: {formatMoney(firm.totalOverhead)} / мес
        </div>
      </section>

      <section className="overflow-x-auto rounded-xl border border-slate-200 bg-white shadow-sm dark:border-slate-700 dark:bg-slate-800">
        <h2 className="p-4 pb-0 text-sm font-semibold text-slate-700 dark:text-slate-200">
          Распределение накладных расходов между сотрудниками
        </h2>
        <table className="mt-3 w-full min-w-[640px] text-sm">
          <thead>
            <tr className="border-b border-slate-200 text-left text-xs uppercase tracking-wide text-slate-500 dark:border-slate-700">
              <th className="px-4 py-2">Сотрудник</th>
              <th className="px-4 py-2">Учитывать в распределении</th>
              <th className="px-4 py-2">Доля накладных</th>
              <th className="px-4 py-2">Ручное значение (override)</th>
            </tr>
          </thead>
          <tbody>
            {employees.map((e) => (
              <tr key={e.id} className="border-b border-slate-100 last:border-0 dark:border-slate-700/60">
                <td className="px-4 py-2 font-medium text-slate-800 dark:text-slate-100">{e.name}</td>
                <td className="px-4 py-2">
                  <input
                    type="checkbox"
                    checked={e.includeInOverheadAllocation}
                    onChange={(ev) =>
                      updateEmployee(e.id, { includeInOverheadAllocation: ev.target.checked })
                    }
                  />
                </td>
                <td className="px-4 py-2">{formatMoney(overheadByEmployee[e.id] ?? 0)}</td>
                <td className="px-4 py-2">
                  <input
                    type="number"
                    placeholder="авто"
                    className="w-32 rounded-md border border-slate-300 bg-white px-2 py-1 text-sm text-slate-900 shadow-sm focus:border-indigo-500 focus:outline-none dark:border-slate-600 dark:bg-slate-800 dark:text-slate-100"
                    value={e.overheadOverride ?? ""}
                    onChange={(ev) => {
                      const raw = ev.target.value;
                      updateEmployee(e.id, {
                        overheadOverride: raw === "" ? null : Number(raw) || 0,
                      });
                    }}
                  />
                </td>
              </tr>
            ))}
          </tbody>
        </table>
        <p className="p-4 pt-3 text-xs text-slate-400">
          Доля накладных = {formatPercent(1, 0)} накладных расходов минус ручные override, распределённые между
          остальными сотрудниками согласно выбранному методу.
        </p>
      </section>
    </div>
  );
}
