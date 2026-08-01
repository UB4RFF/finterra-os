import { useMemo } from "react";
import { useFirmStore } from "../store/useFirmStore";
import {
  allocateOverhead,
  calcClientEconomics,
  calcEmployeeEconomics,
  calcFirmEconomics,
  type ClientEconomics,
  type EmployeeEconomics,
  type FirmEconomics,
} from "./calculations";

export interface FirmEconomicsBundle {
  overheadByEmployee: Record<string, number>;
  employeeEconomics: Record<string, EmployeeEconomics>;
  clientEconomics: Record<string, ClientEconomics>;
  firm: FirmEconomics;
}

export function useFirmEconomics(): FirmEconomicsBundle {
  const settings = useFirmStore((s) => s.settings);
  const employees = useFirmStore((s) => s.employees);
  const clients = useFirmStore((s) => s.clients);
  const allocations = useFirmStore((s) => s.allocations);

  return useMemo(() => {
    const state = { settings, employees, clients, allocations };
    const overheadByEmployee = allocateOverhead(state);

    const employeeEconomics: Record<string, EmployeeEconomics> = {};
    for (const e of employees) {
      employeeEconomics[e.id] = calcEmployeeEconomics(
        e,
        overheadByEmployee[e.id] ?? 0,
      );
    }

    const clientEconomics: Record<string, ClientEconomics> = {};
    for (const c of clients) {
      clientEconomics[c.id] = calcClientEconomics(
        c.id,
        allocations,
        employees,
        employeeEconomics,
      );
    }

    const firm = calcFirmEconomics(state, employeeEconomics);

    return { overheadByEmployee, employeeEconomics, clientEconomics, firm };
  }, [settings, employees, clients, allocations]);
}
