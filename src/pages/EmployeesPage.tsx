import { EmployeeCard } from "../components/EmployeeCard";
import { useFirmEconomics } from "../lib/useFirmEconomics";
import { useFirmStore } from "../store/useFirmStore";

export function EmployeesPage() {
  const employees = useFirmStore((s) => s.employees);
  const addEmployee = useFirmStore((s) => s.addEmployee);
  const { employeeEconomics, overheadByEmployee } = useFirmEconomics();

  return (
    <div className="flex flex-col gap-4">
      <div className="flex items-center justify-between">
        <h2 className="text-sm font-semibold uppercase tracking-wide text-slate-500">
          Сотрудники ({employees.length})
        </h2>
        <button
          className="rounded-md bg-indigo-600 px-3 py-1.5 text-sm font-medium text-white hover:bg-indigo-500"
          onClick={addEmployee}
        >
          + Добавить сотрудника
        </button>
      </div>

      {employees.length === 0 && (
        <p className="rounded-xl border border-dashed border-slate-300 p-6 text-center text-sm text-slate-500">
          Пока нет ни одного сотрудника. Добавьте первого, чтобы увидеть расчёт себестоимости.
        </p>
      )}

      <div className="flex flex-col gap-4">
        {employees.map((e) => {
          const econ = employeeEconomics[e.id];
          if (!econ) return null;
          return (
            <EmployeeCard
              key={e.id}
              employee={e}
              economics={econ}
              allocatedOverhead={overheadByEmployee[e.id] ?? 0}
            />
          );
        })}
      </div>
    </div>
  );
}
