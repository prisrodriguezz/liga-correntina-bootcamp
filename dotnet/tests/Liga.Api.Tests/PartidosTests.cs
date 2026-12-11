using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace Liga.Api.Tests;

public class PartidosTests
{
    [Fact]
    public async Task CA1_crea_partido_nuevo_con_id_autoincremental()
    {
        using var factory = new WebApplicationFactory<Program>();
        var client = factory.CreateClient();
        var nuevo = new { fecha = 4, local = "camba-cua", visitante = "alvear", golesLocal = 3, golesVisitante = 1 };

        var respuesta = await client.PostAsJsonAsync("/partidos", nuevo);

        Assert.Equal(HttpStatusCode.Created, respuesta.StatusCode);
        var creado = await respuesta.Content.ReadFromJsonAsync<Partido>();
        Assert.NotNull(creado);
        Assert.Equal(13, creado.Id);
        Assert.Equal(3, creado.GolesLocal);
    }

    [Fact]
    public async Task CA2_actualiza_partido_existente_sin_duplicar()
    {
        using var factory = new WebApplicationFactory<Program>();
        var client = factory.CreateClient();
        var carga = new { fecha = 3, local = "camba-cua", visitante = "mandiyu", golesLocal = 2, golesVisitante = 0 };

        var respuesta = await client.PostAsJsonAsync("/partidos", carga);

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        var actualizado = await respuesta.Content.ReadFromJsonAsync<Partido>();
        Assert.NotNull(actualizado);
        Assert.Equal(9, actualizado.Id);
        Assert.Equal(2, actualizado.GolesLocal);
        var partidos = await client.GetFromJsonAsync<Partido[]>("/equipos/camba-cua/partidos");
        Assert.Single(partidos!, p => p.Fecha == 3);
    }

    [Theory]
    [InlineData(4, "river", -1)]
    [InlineData(0, "river", 1)]
    [InlineData(4, "camba-cua", 1)]
    public async Task CA3_post_datos_invalidos_devuelve_400(int fecha, string visitante, int golesLocal)
    {
        using var factory = new WebApplicationFactory<Program>();
        var client = factory.CreateClient();
        var carga = new { fecha, local = "camba-cua", visitante, golesLocal, golesVisitante = 0 };

        var respuesta = await client.PostAsJsonAsync("/partidos", carga);

        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
    }

    [Fact]
    public async Task CA3_post_equipo_inexistente_devuelve_404()
    {
        using var factory = new WebApplicationFactory<Program>();
        var client = factory.CreateClient();
        var carga = new { fecha = 4, local = "inexistente", visitante = "river", golesLocal = 1, golesVisitante = 0 };

        var respuesta = await client.PostAsJsonAsync("/partidos", carga);

        Assert.Equal(HttpStatusCode.NotFound, respuesta.StatusCode);
    }

    [Fact]
    public async Task CA3_get_equipo_inexistente_devuelve_404()
    {
        using var factory = new WebApplicationFactory<Program>();
        var client = factory.CreateClient();

        var respuesta = await client.GetAsync("/equipos/inexistente/partidos");

        Assert.Equal(HttpStatusCode.NotFound, respuesta.StatusCode);
    }

    [Fact]
    public async Task CA4_devuelve_partidos_del_equipo_ordenados_por_fecha()
    {
        using var factory = new WebApplicationFactory<Program>();
        var client = factory.CreateClient();

        var respuesta = await client.GetAsync("/equipos/camba-cua/partidos");

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        var partidos = await respuesta.Content.ReadFromJsonAsync<Partido[]>();
        Assert.NotNull(partidos);
        Assert.Equal([1, 2, 3], partidos.Select(p => p.Fecha).ToArray());
    }

    [Fact]
    [Trait("Category", "E2E")]
    public async Task HU1_cargar_resultado_y_consultar_partidos_del_equipo()
    {
        using var factory = new WebApplicationFactory<Program>();
        var client = factory.CreateClient();
        var carga = new { fecha = 4, local = "river", visitante = "alvear", golesLocal = 2, golesVisitante = 1 };

        var post = await client.PostAsJsonAsync("/partidos", carga);
        post.EnsureSuccessStatusCode();
        var partidos = await client.GetFromJsonAsync<Partido[]>("/equipos/river/partidos");

        Assert.NotNull(partidos);
        Assert.Contains(partidos, p => p.Fecha == 4 && p.Visitante == "alvear" && p.GolesLocal == 2);
    }
}
