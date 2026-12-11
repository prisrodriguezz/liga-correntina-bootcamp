# Revisión: Partidos y resultados (`dotnet/`)

- **Historias de usuario:** `HU-1` cumplida — probada por el E2E `HU1_cargar_resultado_y_consultar_partidos_del_equipo` (`PartidosTests.cs`).
- **Criterios de aceptación:** `CA-1` (`CA1_crea_partido_nuevo_con_id_autoincremental`), `CA-2` (`CA2_actualiza_partido_existente_sin_duplicar`), `CA-3` (`CA3_post_datos_invalidos_devuelve_400`, `CA3_post_equipo_inexistente_devuelve_404`, `CA3_get_equipo_inexistente_devuelve_404`) y `CA-4` (`CA4_devuelve_partidos_del_equipo_ordenados_por_fecha`) — todos cumplidos.
- **T3 y `tasks.md`:** T1–T5 marcadas `[x]` (T3 marcada; sin historial git no se verifica el orden temporal previo a T4) y coinciden con `Program.cs`, `PartidosTests.cs`, `README.md` y `spec.md` (`Estado: implementada`).
- **Casos borde sin test:** `golesVisitante < 0` en `POST /partidos`, `visitante` inexistente en `POST /partidos`, desempate por `id` en una misma `fecha` y goles límite `0` en `CA-1`.
- **Código para pasar tests / Fuera de alcance:** Ninguno; sin código artificial ni funcionalidades fuera de la spec.
- **Estándares (`general.md` y `dotnet.md`):** Cumple límites (funciones <= 20, `Program.cs` 87 líneas, `PartidosTests.cs` 111 líneas), constantes (`FechaMinima`, `GolesMinimos`), `record`, `int?`, nombres y `[Trait("Category", "E2E")]`. Única salvedad: `dotnet.md` indica separar `Modelos/`/`Endpoints/` y `un tipo público = un archivo`, pero `plan.md` y `dotnet/README.md` centralizan todo en `Program.cs`.
