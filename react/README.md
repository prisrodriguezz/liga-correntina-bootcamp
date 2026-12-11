# React: tarjeta de resultado

**Pedido:** "Quiero ver cada partido en una tarjeta, y que se note quién ganó."

- Datos: `src/data/partidos.json` y `src/data/equipos.json`.
- Dónde: un componente nuevo `src/components/TarjetaPartido.tsx`, mostrado en `src/App.tsx`.
- Ejemplo a seguir: `src/components/ListaEquipos.tsx` y su test.
- E2E: en `e2e/`.

El pedido está incompleto a propósito: descubrí qué falta decidir.

Probar a mano: `npm run dev`

## Tarjeta de partido (`TarjetaPartido`)
- Muestra cada partido de `src/data/partidos.json` en `src/App.tsx` con fecha, nombres completos de equipos, marcador y resultado (`Ganador: <equipo>` con el ganador en negrita, `Empate` o `Por jugar`).
- Tests unitarios: `npm test` (en `react/`).
- E2E: `npm run e2e` (en `react/`).
