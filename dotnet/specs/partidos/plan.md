# Plan: Partidos y resultados

**Módulo:** `dotnet`
**Spec:** `spec.md`

## Archivo de código
- `dotnet/src/Liga.Api/Program.cs` (único archivo de código de producción, según `dotnet/README.md`).

## Enfoque
- Definir un `record CargaPartido(int Fecha, string Local, string Visitante, int GolesLocal, int GolesVisitante)` en `Program.cs`.
- Extraer funciones pequeñas de validación y actualización sobre la lista en memoria `partidos`, separadas del mapeo HTTP.
- Mapear `POST /partidos` (valida entrada, busca partido existente por `fecha` + `local` + `visitante` para actualizar o agregar con `id` autoincremental) y `GET /equipos/{id}/partidos` (valida existencia del equipo y filtra/ordena por `fecha` e `id`).

## Estándares que aplican
- `general.md`: máx. 20 líneas/función, máx. 3 parámetros, máx. 2 niveles de anidamiento, sin números mágicos.
- `dotnet.md`: máx. 15 líneas por endpoint, máx. 120 líneas en `Program.cs`, `record` inmutables, `int?` para goles sin jugar, `400`/`404` según corresponda.

## Riesgos y casos borde
- Estado en memoria compartido entre tests de `WebApplicationFactory`: los tests deben usar datos determinísticos o instancias aisladas para no interferir entre sí.
- Partido de fecha 3 sin jugar (`null`, `null`) debe poder actualizarse vía `POST /partidos` sin duplicarse.
