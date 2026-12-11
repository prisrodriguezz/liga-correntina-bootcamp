# Partidos y resultados

**Módulo:** `dotnet`
**Estado:** implementada

## Problema
La API solo expone `GET /equipos`. Falta cargar resultados de partidos (`POST /partidos`) y consultar los partidos de un equipo (`GET /equipos/{id}/partidos`).

## Decisiones
- `POST /partidos`: si ya existe un partido con misma `fecha`, `local` y `visitante`, actualiza los goles y devuelve `200 OK` sin duplicar; si no existe, crea uno nuevo con `id` autoincremental y devuelve `201 Created`.
- Goles obligatorios (`>= 0`) y `fecha > 0`, con `local != visitante`; si falla devuelve `400 Bad Request`. Si algún equipo no existe, devuelve `404 Not Found`.
- `GET /equipos/{id}/partidos`: devuelve todos los partidos del equipo (jugados y pendientes con goles `null`) ordenados por `fecha` ascendente (y luego `id`), o `404 Not Found` si el equipo no existe.

## Historias de usuario

| ID | Como | Quiero | Para |
|---|---|---|---|
| HU-1 | usuario de la API | cargar resultados y consultar los partidos de un equipo | llevar el registro actualizado de la liga |

## Criterios de aceptación

| ID | Historia | Dado | Cuando | Entonces |
|---|---|---|---|---|
| CA-1 | HU-1 | equipos válidos y un partido nuevo (`fecha`, `local`, `visitante`, goles `>= 0`) | se envía `POST /partidos` | devuelve `201 Created` con el partido creado y nuevo `id` |
| CA-2 | HU-1 | un partido existente con misma `fecha`, `local` y `visitante` | se envía `POST /partidos` | actualiza los goles y devuelve `200 OK` sin duplicar |
| CA-3 | HU-1 | datos inválidos (`goles < 0`, `fecha <= 0`, `local == visitante`) o equipo inexistente | se consulta `POST /partidos` o `GET /equipos/{id}/partidos` | devuelve `400 Bad Request` o `404 Not Found` según corresponda |
| CA-4 | HU-1 | un equipo existente con partidos jugados y pendientes | se envía `GET /equipos/{id}/partidos` | devuelve `200 OK` con sus partidos ordenados por `fecha` ascendente |

## Fuera de alcance
- Persistencia en base de datos, eliminación de partidos y cálculo de tabla de posiciones.
