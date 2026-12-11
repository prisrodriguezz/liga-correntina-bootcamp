var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

Equipo[] equipos =
[
    new Equipo("camba-cua", "Camba Cuá FC"),
    new Equipo("mandiyu", "Deportivo Mandiyú"),
    new Equipo("boca-unidos", "Boca Unidos"),
    new Equipo("alvear", "Alvear"),
    new Equipo("curupay", "Curupay"),
    new Equipo("sportivo", "Sportivo"),
    new Equipo("river", "River Plate"),
    new Equipo("boca", "Boca Juniors"),
];

// Partidos en memoria: se reinician al reiniciar la API.
List<Partido> partidos =
[
    new(1, 1, "camba-cua", "river", 2, 1),
    new(2, 1, "mandiyu", "boca", 1, 1),
    new(3, 1, "boca-unidos", "alvear", 3, 0),
    new(4, 1, "curupay", "sportivo", 0, 2),
    new(5, 2, "river", "mandiyu", 0, 1),
    new(6, 2, "boca", "camba-cua", 2, 2),
    new(7, 2, "alvear", "curupay", 1, 0),
    new(8, 2, "sportivo", "boca-unidos", 1, 1),
    new(9, 3, "camba-cua", "mandiyu", null, null),
    new(10, 3, "boca-unidos", "river", null, null),
    new(11, 3, "boca", "alvear", null, null),
    new(12, 3, "sportivo", "curupay", null, null),
];

const int FechaMinima = 1;
const int GolesMinimos = 0;

app.MapGet("/equipos", () => equipos);
app.MapPost("/partidos", (CargaPartido carga) => GuardarPartido(partidos, equipos, carga));
app.MapGet("/equipos/{id}/partidos", (string id) => ObtenerPartidosEquipo(partidos, equipos, id));

app.Run();

static bool EsCargaValida(CargaPartido carga) =>
    carga.Fecha >= FechaMinima
    && carga.GolesLocal >= GolesMinimos
    && carga.GolesVisitante >= GolesMinimos
    && carga.Local != carga.Visitante;

static bool ExistenEquipos(Equipo[] equipos, CargaPartido carga) =>
    equipos.Any(e => e.Id == carga.Local) && equipos.Any(e => e.Id == carga.Visitante);

static IResult GuardarPartido(List<Partido> partidos, Equipo[] equipos, CargaPartido carga)
{
    if (!EsCargaValida(carga)) return Results.BadRequest();
    if (!ExistenEquipos(equipos, carga)) return Results.NotFound();

    var idx = partidos.FindIndex(p => p.Fecha == carga.Fecha && p.Local == carga.Local && p.Visitante == carga.Visitante);
    if (idx >= 0)
    {
        partidos[idx] = partidos[idx] with { GolesLocal = carga.GolesLocal, GolesVisitante = carga.GolesVisitante };
        return Results.Ok(partidos[idx]);
    }

    var nuevoId = partidos.Count == 0 ? 1 : partidos.Max(p => p.Id) + 1;
    var creado = new Partido(nuevoId, carga.Fecha, carga.Local, carga.Visitante, carga.GolesLocal, carga.GolesVisitante);
    partidos.Add(creado);
    return Results.Created($"/partidos/{creado.Id}", creado);
}

static IResult ObtenerPartidosEquipo(List<Partido> partidos, Equipo[] equipos, string id)
{
    if (!equipos.Any(e => e.Id == id)) return Results.NotFound();

    var resultado = partidos
        .Where(p => p.Local == id || p.Visitante == id)
        .OrderBy(p => p.Fecha)
        .ThenBy(p => p.Id)
        .ToArray();
    return Results.Ok(resultado);
}

public record Equipo(string Id, string Nombre);

public record Partido(int Id, int Fecha, string Local, string Visitante, int? GolesLocal, int? GolesVisitante);

public record CargaPartido(int Fecha, string Local, string Visitante, int GolesLocal, int GolesVisitante);

public partial class Program;
