interface NumberFieldProps {
  label: string;
  value: number;
  onChange: (value: number) => void;
  step?: number;
  min?: number;
  max?: number;
  suffix?: string;
  /** Если задано — значение хранится как доля (0..1), но вводится в процентах */
  asPercent?: boolean;
  hint?: string;
}

export function NumberField({
  label,
  value,
  onChange,
  step,
  min,
  max,
  suffix,
  asPercent,
  hint,
}: NumberFieldProps) {
  const displayValue = asPercent ? Number((value * 100).toFixed(4)) : value;

  return (
    <label className="flex flex-col gap-1 text-sm">
      <span className="text-slate-600 dark:text-slate-300">{label}</span>
      <div className="flex items-center gap-1">
        <input
          type="number"
          className="w-full rounded-md border border-slate-300 bg-white px-2 py-1.5 text-slate-900 shadow-sm focus:border-indigo-500 focus:outline-none focus:ring-1 focus:ring-indigo-500 dark:border-slate-600 dark:bg-slate-800 dark:text-slate-100"
          value={Number.isFinite(displayValue) ? displayValue : 0}
          step={step}
          min={min}
          max={max}
          onChange={(ev) => {
            const raw = Number(ev.target.value);
            const next = asPercent ? raw / 100 : raw;
            onChange(Number.isFinite(next) ? next : 0);
          }}
        />
        {(suffix || asPercent) && (
          <span className="shrink-0 text-xs text-slate-500">
            {asPercent ? "%" : suffix}
          </span>
        )}
      </div>
      {hint && <span className="text-xs text-slate-400">{hint}</span>}
    </label>
  );
}
