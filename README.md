# Finterra — экономика бухгалтерской фирмы

Приложение для расчёта себестоимости сотрудников, точки безубыточности, минимальной
выработки и рентабельности бухгалтерской/консалтинговой фирмы в разрезе затрат
времени на клиента.

## Что считает

- **Полная стоимость сотрудника (FLMC)** — оклад + страховые взносы + премии +
  прочие расходы (ДМС, обучение, техника) + доля накладных расходов фирмы.
- **Себестоимость часа** — при плановой загрузке и при 100% загрузке (ориентир-минимум).
- **Точка безубыточности** — сколько часов/какая загрузка нужна, чтобы сотрудник
  окупил себя при текущей ставке.
- **Минимальная выработка на целевую рентабельность** — часы/загрузка, чтобы выйти
  на заданный % прибыли, и рекомендуемая ставка для этого.
- **Экономика по клиентам** — выручка, себестоимость, прибыль и маржа по каждому
  клиенту, с разбивкой по сотрудникам и часам.
- **Экономика фирмы целиком** — факт (по фактически распределённым часам клиентов)
  и план (при целевой загрузке каждого сотрудника), накладные расходы и их
  распределение (поровну / по ФОТ / по часам).
- **Чувствительность к загрузке** — график себестоимости часа и прибыли в
  зависимости от % загрузки сотрудника.

## Стек

React + TypeScript + Vite, Tailwind CSS, Recharts, Zustand (состояние в localStorage).
Расчётная логика вынесена в `src/lib/calculations.ts` и покрыта тестами (Vitest).

## Разработка

```bash
npm install
npm run dev       # http://localhost:5173
npm run test      # unit-тесты расчётной логики
npm run build     # production-сборка
```

Приложение стартует с демо-данными условной фирмы «ФинЭксперт» — их можно
редактировать напрямую или сбросить кнопкой «Сбросить к демо-данным».

## Сборка Windows-приложения (.exe)

Приложение полностью клиентское (без бэкенда), поэтому его можно упаковать в
десктопное Windows-приложение. Есть два варианта — рекомендуется первый:

### Вариант 1 — Tauri (лёгкий, ~15-20 МБ)

Использует системный WebView2 (уже стоит почти на всех Windows 10/11) вместо
встроенного Chromium, поэтому получается один компактный `.exe`.

```bash
npm run build
cp -r dist tauri-package/dist
rustup target add x86_64-pc-windows-gnu   # один раз
# на Debian/Ubuntu для линковки под Windows нужен mingw-w64:
#   apt-get install -y mingw-w64
cd tauri-package/src-tauri
cargo build --release --target x86_64-pc-windows-gnu
```

Готовый `.exe`: `target/x86_64-pc-windows-gnu/release/finterra.exe`. **Важно:**
рядом с ним обязательно нужен файл `WebView2Loader.dll` из той же папки сборки
(`target/x86_64-pc-windows-gnu/release/WebView2Loader.dll`) — без него Windows
не запустит приложение. Переносите на Windows-машину оба файла вместе, в одной
папке.

Готовый файл: `tauri-package/src-tauri/target/x86_64-pc-windows-gnu/release/finterra.exe`.
Никакой установки не требует — просто запустить. Если на машине нет
WebView2 Runtime (редко, обычно уже встроен в Windows), Windows покажет
ссылку на установку — это отдельный компонент от Microsoft, ставится за
минуту.

### Вариант 2 — Electron (тяжелее, ~150+ МБ, полностью автономный движок)

```bash
npm run build                     # собирает dist/ с относительными путями
cp -r dist electron-package/dist  # кладёт сборку в обёртку electron-package/
npx electron-packager ./electron-package Finterra \
  --platform=win32 --arch=x64 --electron-version=<см. `npm view electron version`> \
  --out=release --overwrite
```

Готовое приложение появится в `release/Finterra-win32-x64/Finterra.exe` —
папку целиком можно скопировать на Windows и запустить `Finterra.exe`.
`electron-package/main.cjs` — точка входа Electron, которая просто открывает
`dist/index.html` в окне.

Примечание: `--icon`, `--app-version`, `--app-copyright` и прочие параметры
`win32metadata` при сборке под Windows с Linux/macOS требуют Wine (см.
[electron-packager: building Windows apps from non-Windows platforms](https://github.com/electron/electron-packager#building-windows-apps-from-non-windows-platforms)).
Без Wine сборка проходит, но .exe остаётся без кастомной иконки/версии.
