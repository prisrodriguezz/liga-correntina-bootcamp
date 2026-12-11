# Revisión general — Liga Correntina Bootcamp

## Resumen por módulo
- **Backend (`dotnet/`):** Implementación de `POST /partidos` y `GET /equipos/{id}/partidos` siguiendo SDD + TDD (tests en rojo en T1, implementación en T2, prueba manual en T3, E2E en T4 y cierre en T5). Detalle completo en `dotnet/specs/partidos/revision.md`.
- **Frontend (`react/`):** Implementación de `TarjetaPartido` e integración en `App.tsx` con tests unitarios y E2E en Playwright. Detalle completo en `react/specs/tarjeta-partido/revision.md`.

## Estándares y observaciones
- Se actualizaron `docs/estandares/dotnet.md` y `docs/estandares/react.md` antes de ejecutar las tareas.
- Durante el flujo se detectaron ajustes menores de estructura/cobertura registrados en los `revision.md` de cada módulo y se verificó el comportamiento real tanto en consola/API como en el navegador.