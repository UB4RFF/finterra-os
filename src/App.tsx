import { useState } from "react";
import { ClientsPage } from "./pages/ClientsPage";
import { DashboardPage } from "./pages/DashboardPage";
import { EmployeesPage } from "./pages/EmployeesPage";
import { OverheadPage } from "./pages/OverheadPage";
import { useFirmStore } from "./store/useFirmStore";

type Tab = "dashboard" | "employees" | "clients" | "overhead";

const tabs: { id: Tab; label: string }[] = [
  { id: "dashboard", label: "Обзор" },
  { id: "employees", label: "Сотрудники" },
  { id: "clients", label: "Клиенты" },
  { id: "overhead", label: "Накладные расходы" },
];

function App() {
  const [tab, setTab] = useState<Tab>("dashboard");
  const settings = useFirmStore((s) => s.settings);
  const resetToDemo = useFirmStore((s) => s.resetToDemo);

  return (
    <div className="min-h-screen bg-slate-100 dark:bg-slate-950">
      <header className="border-b border-slate-200 bg-white dark:border-slate-800 dark:bg-slate-900">
        <div className="mx-auto flex max-w-6xl flex-wrap items-center justify-between gap-3 px-4 py-4">
          <div>
            <h1 className="text-lg font-semibold text-slate-900 dark:text-slate-100">
              Экономика бухгалтерской фирмы
            </h1>
            <p className="text-sm text-slate-500 dark:text-slate-400">{settings.name}</p>
          </div>
          <button
            className="rounded-md border border-slate-300 px-3 py-1.5 text-sm text-slate-600 hover:bg-slate-50 dark:border-slate-600 dark:text-slate-300 dark:hover:bg-slate-800"
            onClick={() => {
              if (confirm("Сбросить все данные к демо-примеру? Текущие изменения будут потеряны.")) {
                resetToDemo();
              }
            }}
          >
            Сбросить к демо-данным
          </button>
        </div>
        <nav className="mx-auto flex max-w-6xl gap-1 px-4">
          {tabs.map((t) => (
            <button
              key={t.id}
              className={[
                "rounded-t-md px-4 py-2 text-sm font-medium transition-colors",
                tab === t.id
                  ? "border-b-2 border-indigo-600 text-indigo-600 dark:text-indigo-400"
                  : "text-slate-500 hover:text-slate-800 dark:text-slate-400 dark:hover:text-slate-100",
              ].join(" ")}
              onClick={() => setTab(t.id)}
            >
              {t.label}
            </button>
          ))}
        </nav>
      </header>

      <main className="mx-auto max-w-6xl px-4 py-6">
        {tab === "dashboard" && <DashboardPage />}
        {tab === "employees" && <EmployeesPage />}
        {tab === "clients" && <ClientsPage />}
        {tab === "overhead" && <OverheadPage />}
      </main>
    </div>
  );
}

export default App;
