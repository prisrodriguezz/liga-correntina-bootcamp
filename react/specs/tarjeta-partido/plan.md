# Plan: Tarjeta de partido

**Módulo:** react/
**Spec:** `spec.md`

## Archivo de código
- `react/src/components/TarjetaPartido.tsx` (e integración en `react/src/App.tsx` según `react/README.md`).

## Enfoque
- Crear `TarjetaPartido` como componente funcional que recibe `partido` y `equipos` (≤ 5 props), resuelve nombres por ID con una función pura auxiliar y determina si está `"Por jugar"`, empatado o tiene ganador.
- Renderizar la tarjeta en un `<article>` semántico y mostrarla en `App.tsx` dentro de una sección `"Partidos"` usando `partidos.json` y `equipos.json`.

## Estándares que aplican
- `general.md`: funciones ≤ 20 líneas, ≤ 3 parámetros, anidamiento ≤ 2, archivo ≤ 150 líneas, sin `any`, textos en constante o explícitos.
- `react.md`: componente ≤ 60 líneas, props ≤ 5, `<article>` semántico sin `data-testid`, `"Por jugar"` para `null`, `key` por `partido.id`, `import type`.

## Riesgos y casos borde
- ID de equipo no encontrado en `equipos`: fallback al ID.
- Un solo gol en `null`: tratar todo el partido como `"Por jugar"`.
