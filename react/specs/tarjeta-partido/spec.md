# Tarjeta de partido

**Módulo:** react/
**Estado:** implementada

## Problema
Los partidos cargados en `partidos.json` no se muestran en pantalla. Se necesita una tarjeta por partido donde se vea el resultado y se note quién ganó.

## Decisiones
- Resolver `local` y `visitante` con `equipos` para mostrar el nombre completo (si falta, usar el ID).
- Mostrar `Fecha <n>`, equipos, marcador y estado: `Ganador: <nombre>` (con el equipo ganador destacado en `<strong>`) o `Empate`.
- Si `golesLocal === null` o `golesVisitante === null`, mostrar `"Por jugar"` sin ganador ni empate.
- Mostrar todos los partidos en `App.tsx` en una sección `"Partidos"` debajo de `ListaEquipos`, sin filtros.
- Supuesto: los goles son enteros `>= 0` o `null`.

## Historias de usuario

| ID | Como | Quiero | Para |
|---|---|---|---|
| HU-1 | hincha | ver cada partido en una tarjeta con su resultado y quién ganó | seguir la fecha de la liga |

## Criterios de aceptación

| ID | Historia | Dado | Cuando | Entonces |
|---|---|---|---|---|
| CA-1 | HU-1 | un partido con ganador | se renderiza `TarjetaPartido` | muestra `Fecha <n>`, nombres, goles y `Ganador: <equipo>` |
| CA-2 | HU-1 | un partido empatado | se renderiza `TarjetaPartido` | muestra nombres, goles y `Empate` |
| CA-3 | HU-1 | un partido con goles en `null` | se renderiza `TarjetaPartido` | muestra `"Por jugar"` sin ganador ni empate |
| CA-4 | HU-1 | un ID de equipo ausente en `equipos` | se renderiza `TarjetaPartido` | muestra el ID como nombre del equipo |

## Fuera de alcance
- Filtros por fecha o equipo, carga remota o edición de resultados.
