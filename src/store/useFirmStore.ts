import { v4 as uuid } from "uuid";
import { create } from "zustand";
import { persist } from "zustand/middleware";
import { buildDemoState } from "../lib/demoData";
import type {
  Client,
  Employee,
  FirmSettings,
  FirmState,
  OverheadItem,
  TimeAllocation,
} from "../lib/types";

interface FirmStore extends FirmState {
  updateSettings: (patch: Partial<FirmSettings>) => void;
  addOverheadItem: () => void;
  updateOverheadItem: (id: string, patch: Partial<OverheadItem>) => void;
  removeOverheadItem: (id: string) => void;

  addEmployee: () => void;
  updateEmployee: (id: string, patch: Partial<Employee>) => void;
  removeEmployee: (id: string) => void;

  addClient: () => void;
  updateClient: (id: string, patch: Partial<Client>) => void;
  removeClient: (id: string) => void;

  addAllocation: (clientId: string) => void;
  updateAllocation: (id: string, patch: Partial<TimeAllocation>) => void;
  removeAllocation: (id: string) => void;

  resetToDemo: () => void;
  loadState: (state: FirmState) => void;
}

function newEmployee(): Employee {
  return {
    id: uuid(),
    name: "Новый сотрудник",
    role: "Бухгалтер",
    grossSalary: 80_000,
    payrollTaxRate: 0.302,
    monthlyBonus: 0,
    benefitsMonthly: 3_000,
    workingDaysPerMonth: 21,
    hoursPerDay: 8,
    vacationSickDaysPerMonth: 2.5,
    targetUtilization: 0.75,
    billingRate: 1_500,
    targetMarginPct: 0.2,
    overheadOverride: null,
    includeInOverheadAllocation: true,
  };
}

export const useFirmStore = create<FirmStore>()(
  persist(
    (set) => ({
      ...buildDemoState(),

      updateSettings: (patch) =>
        set((s) => ({ settings: { ...s.settings, ...patch } })),

      addOverheadItem: () =>
        set((s) => ({
          settings: {
            ...s.settings,
            overheadItems: [
              ...s.settings.overheadItems,
              { id: uuid(), name: "Новая статья", monthlyAmount: 0 },
            ],
          },
        })),
      updateOverheadItem: (id, patch) =>
        set((s) => ({
          settings: {
            ...s.settings,
            overheadItems: s.settings.overheadItems.map((i) =>
              i.id === id ? { ...i, ...patch } : i,
            ),
          },
        })),
      removeOverheadItem: (id) =>
        set((s) => ({
          settings: {
            ...s.settings,
            overheadItems: s.settings.overheadItems.filter((i) => i.id !== id),
          },
        })),

      addEmployee: () => set((s) => ({ employees: [...s.employees, newEmployee()] })),
      updateEmployee: (id, patch) =>
        set((s) => ({
          employees: s.employees.map((e) => (e.id === id ? { ...e, ...patch } : e)),
        })),
      removeEmployee: (id) =>
        set((s) => ({
          employees: s.employees.filter((e) => e.id !== id),
          allocations: s.allocations.filter((a) => a.employeeId !== id),
        })),

      addClient: () =>
        set((s) => ({
          clients: [...s.clients, { id: uuid(), name: "Новый клиент" }],
        })),
      updateClient: (id, patch) =>
        set((s) => ({
          clients: s.clients.map((c) => (c.id === id ? { ...c, ...patch } : c)),
        })),
      removeClient: (id) =>
        set((s) => ({
          clients: s.clients.filter((c) => c.id !== id),
          allocations: s.allocations.filter((a) => a.clientId !== id),
        })),

      addAllocation: (clientId) =>
        set((s) => ({
          allocations: [
            ...s.allocations,
            {
              id: uuid(),
              clientId,
              employeeId: s.employees[0]?.id ?? "",
              hoursPerMonth: 5,
              rateOverride: null,
            },
          ],
        })),
      updateAllocation: (id, patch) =>
        set((s) => ({
          allocations: s.allocations.map((a) => (a.id === id ? { ...a, ...patch } : a)),
        })),
      removeAllocation: (id) =>
        set((s) => ({ allocations: s.allocations.filter((a) => a.id !== id) })),

      resetToDemo: () => set(() => buildDemoState()),
      loadState: (state) => set(() => state),
    }),
    { name: "finterra-firm-state" },
  ),
);
