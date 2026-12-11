# Revisión: Tarjeta de partido

- **Historias:** HU-1 cumplida (`react/e2e/partidos.spec.ts`: `HU-1 muestra las tarjetas de partidos con ganador, empate y por jugar`).
- **Criterios:** CA-1 a CA-4 cumplidos en `react/src/components/TarjetaPartido.test.tsx` (tests `CA-1` a `CA-4`).
- **T3 y tasks.md:** T1–T5 marcadas `[x]` y coinciden con lo implementado (T3 marcada antes de T4/T5 en el archivo).
- **Casos borde sin test:** Un solo gol en `null` (CA-3 solo prueba ambos `null`) y verificación de `<strong>` en el equipo ganador.
- **Código para pasar tests / Fuera de alcance:** Ninguno detectado; cambios acotados a `TarjetaPartido.tsx`, `TarjetaPartido.test.tsx`, `App.tsx`, `e2e/partidos.spec.ts` y `README.md`.
- **Estándares (`general.md` / `react.md`):** Cumple límites (≤ 20 líneas/función, ≤ 3 params, ≤ 5 props), `import type`, `<article>` sin `data-testid` y `key={partido.id}`; detalle menor: `'vs'` inline sin constante y subcomponente privado `NombreEquipo` en `TarjetaPartido.tsx`.
