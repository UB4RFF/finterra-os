import { formatMoney, formatPercent } from "../lib/format";
import { useFirmEconomics } from "../lib/useFirmEconomics";
import { useFirmStore } from "../store/useFirmStore";

export function ClientsPage() {
  const clients = useFirmStore((s) => s.clients);
  const employees = useFirmStore((s) => s.employees);
  const allocations = useFirmStore((s) => s.allocations);
  const addClient = useFirmStore((s) => s.addClient);
  const updateClient = useFirmStore((s) => s.updateClient);
  const removeClient = useFirmStore((s) => s.removeClient);
  const addAllocation = useFirmStore((s) => s.addAllocation);
  const updateAllocation = useFirmStore((s) => s.updateAllocation);
  const removeAllocation = useFirmStore((s) => s.removeAllocation);
  const { clientEconomics, employeeEconomics } = useFirmEconomics();

  return (
    <div className="flex flex-col gap-4">
      <div className="flex items-center justify-between">
        <h2 className="text-sm font-semibold uppercase tracking-wide text-slate-500">
          Клиенты ({clients.length})
        </h2>
        <button
          className="rounded-md bg-indigo-600 px-3 py-1.5 text-sm font-medium text-white hover:bg-indigo-500"
          onClick={addClient}
        >
          + Добавить клиента
        </button>
      </div>

      {clients.length === 0 && (
        <p className="rounded-xl border border-dashed border-slate-300 p-6 text-center text-sm text-slate-500">
          Пока нет клиентов. Добавьте клиента и распределите на него часы сотрудников.
        </p>
      )}

      <div className="flex flex-col gap-4">
        {clients.map((c) => {
          const econ = clientEconomics[c.id];
          const rows = allocations.filter((a) => a.clientId === c.id);
          const profitTone = (econ?.profit ?? 0) >= 0;
          return (
            <div
              key={c.id}
              className="rounded-xl border border-slate-200 bg-white shadow-sm dark:border-slate-700 dark:bg-slate-800"
            >
              <div className="flex flex-wrap items-center justify-between gap-2 border-b border-slate-100 p-4 dark:border-slate-700/60">
                <input
                  className="min-w-[12rem] rounded-md border border-slate-300 bg-white px-2 py-1.5 text-sm font-semibold text-slate-900 shadow-sm focus:border-indigo-500 focus:outline-none dark:border-slate-600 dark:bg-slate-800 dark:text-slate-100"
                  value={c.name}
                  onChange={(ev) => updateClient(c.id, { name: ev.target.value })}
                />
                <div className="flex flex-wrap items-center gap-4 text-sm">
                  <span className="text-slate-500">
                    Часов/мес: <b className="text-slate-800 dark:text-slate-100">{(econ?.totalHours ?? 0).toFixed(1)}</b>
                  </span>
                  <span className="text-slate-500">
                    Выручка: <b className="text-slate-800 dark:text-slate-100">{formatMoney(econ?.revenue ?? 0)}</b>
                  </span>
                  <span className="text-slate-500">
                    Себестоимость: <b className="text-slate-800 dark:text-slate-100">{formatMoney(econ?.cost ?? 0)}</b>
                  </span>
                  <span className="text-slate-500">
                    Прибыль:{" "}
                    <b className={profitTone ? "text-emerald-600 dark:text-emerald-400" : "text-rose-600 dark:text-rose-400"}>
                      {formatMoney(econ?.profit ?? 0)}
                    </b>
                  </span>
                  <span className="text-slate-500">
                    Маржа: <b className="text-slate-800 dark:text-slate-100">{formatPercent(econ?.margin ?? 0, 1)}</b>
                  </span>
                  <button
                    className="rounded-md px-2 py-1 text-rose-600 hover:bg-rose-50 dark:hover:bg-rose-950"
                    onClick={() => removeClient(c.id)}
                  >
                    Удалить клиента
                  </button>
                </div>
              </div>

              <div className="p-4">
                <table className="w-full min-w-[600px] text-sm">
                  <thead>
                    <tr className="border-b border-slate-200 text-left text-xs uppercase tracking-wide text-slate-500 dark:border-slate-700">
                      <th className="py-2 pr-2">Сотрудник</th>
                      <th className="py-2 pr-2">Часов/мес</th>
                      <th className="py-2 pr-2">Ставка, руб/ч</th>
                      <th className="py-2 pr-2">Выручка</th>
                      <th className="py-2 pr-2">Себестоимость</th>
                      <th className="py-2 pr-2">Прибыль</th>
                      <th className="py-2 pr-2" />
                    </tr>
                  </thead>
                  <tbody>
                    {rows.map((a) => {
                      const emp = employees.find((e) => e.id === a.employeeId);
                      const costPerHour = employeeEconomics[a.employeeId]?.costPerHourAtTarget ?? 0;
                      const rate = a.rateOverride ?? emp?.billingRate ?? 0;
                      const revenue = rate * a.hoursPerMonth;
                      const cost = costPerHour * a.hoursPerMonth;
                      return (
                        <tr key={a.id} className="border-b border-slate-100 last:border-0 dark:border-slate-700/60">
                          <td className="py-1.5 pr-2">
                            <select
                              className="rounded-md border border-slate-300 bg-white px-2 py-1 text-sm dark:border-slate-600 dark:bg-slate-800 dark:text-slate-100"
                              value={a.employeeId}
                              onChange={(ev) => updateAllocation(a.id, { employeeId: ev.target.value })}
                            >
                              {employees.map((e) => (
                                <option key={e.id} value={e.id}>
                                  {e.name}
                                </option>
                              ))}
                            </select>
                          </td>
                          <td className="py-1.5 pr-2">
                            <input
                              type="number"
                              className="w-20 rounded-md border border-slate-300 bg-white px-2 py-1 text-sm dark:border-slate-600 dark:bg-slate-800 dark:text-slate-100"
                              value={a.hoursPerMonth}
                              onChange={(ev) =>
                                updateAllocation(a.id, { hoursPerMonth: Number(ev.target.value) || 0 })
                              }
                            />
                          </td>
                          <td className="py-1.5 pr-2">
                            <input
                              type="number"
                              placeholder={String(emp?.billingRate ?? 0)}
                              className="w-24 rounded-md border border-slate-300 bg-white px-2 py-1 text-sm dark:border-slate-600 dark:bg-slate-800 dark:text-slate-100"
                              value={a.rateOverride ?? ""}
                              onChange={(ev) => {
                                const raw = ev.target.value;
                                updateAllocation(a.id, {
                                  rateOverride: raw === "" ? null : Number(raw) || 0,
                                });
                              }}
                            />
                          </td>
                          <td className="py-1.5 pr-2">{formatMoney(revenue)}</td>
                          <td className="py-1.5 pr-2 text-slate-500">{formatMoney(cost)}</td>
                          <td className={`py-1.5 pr-2 ${revenue - cost >= 0 ? "text-emerald-600" : "text-rose-600"}`}>
                            {formatMoney(revenue - cost)}
                          </td>
                          <td className="py-1.5 pr-2 text-right">
                            <button
                              className="text-xs text-rose-600 hover:underline"
                              onClick={() => removeAllocation(a.id)}
                            >
                              удалить
                            </button>
                          </td>
                        </tr>
                      );
                    })}
                  </tbody>
                </table>
                <button
                  className="mt-3 rounded-md border border-dashed border-slate-300 px-3 py-1.5 text-sm text-slate-600 hover:border-indigo-400 hover:text-indigo-600 dark:border-slate-600 dark:text-slate-300"
                  onClick={() => addAllocation(c.id)}
                >
                  + Добавить сотрудника на клиента
                </button>
              </div>
            </div>
          );
        })}
      </div>

      <p className="text-xs text-slate-400">
        Себестоимость часа сотрудника берётся из его плановой загрузки (вкладка «Сотрудники»). Ставка по умолчанию —
        ставка сотрудника, но её можно переопределить индивидуально для клиента.
      </p>
    </div>
  );
}
