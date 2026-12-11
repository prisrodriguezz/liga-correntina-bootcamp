# .NET: resultados y partidos

**Pedido:** "Quiero cargar resultados y consultar los partidos de un equipo."

## Los 2 endpoints

| Endpoint | Para qué |
|---|---|
| `POST /partidos` | Cargar el resultado de un partido |
| `GET /equipos/{id}/partidos` | Ver los partidos de un equipo |

Forma de un partido:

```json
{ "id": 1, "fecha": 1, "local": "camba-cua", "visitante": "river", "golesLocal": 2, "golesVisitante": 1 }
```

Los datos se guardan en memoria.

- Dónde: los dos endpoints en `src/Liga.Api/Program.cs`.
- Ejemplo a seguir: `GET /equipos` y `tests/Liga.Api.Tests/EquiposTests.cs`.
- E2E: un test con `[Trait("Category", "E2E")]`. Una sola prueba: cargar un resultado y verlo al consultar el equipo.

El pedido está incompleto a propósito: descubrí qué falta decidir.

Probar a mano: `dotnet run --project src/Liga.Api` (puerto 5080)

## Implementado
- `POST /partidos`: crea un partido con `id` autoincremental (`201`) o actualiza los goles si ya existe `fecha` + `local` + `visitante` (`200`). Valida goles `>= 0`, `fecha >= 1`, `local != visitante` (`400`) y existencia de equipos (`404`).
- `GET /equipos/{id}/partidos`: devuelve todos los partidos del equipo (jugados y pendientes) ordenados por `fecha`, o `404` si no existe.
- Tests: `dotnet test --filter "Category!=E2E"` (unitarios) y `dotnet test --filter "Category=E2E"` (E2E).
