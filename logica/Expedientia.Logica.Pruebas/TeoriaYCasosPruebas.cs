using Expedientia.Logica.Expedientes;
using Expedientia.Logica.Investigacion;

namespace Expedientia.Logica.Pruebas;

/// <summary>v0.14: casos 2 y 3 del modo investigación, teoría del caso, vademécum y rangos del estudio.</summary>
public class TeoriaYCasosPruebas
{
    public static IEnumerable<object[]> Casos => CasosDeInvestigacion.Todos.Select(c => new object[] { c.Id });

    private static void InvestigarLoClave(PartidaDeInvestigacion p)
    {
        for (var vuelta = 0; vuelta < 40; vuelta++)
        {
            var siguiente = p.LugaresAbiertos.SelectMany(l => p.Acciones(l.Id)).FirstOrDefault(h => h.Clave);
            if (siguiente == null) return;
            p.Investigar(siguiente.Id);
        }
    }

    /// <summary>Hace también lo que pide la teoría aunque no sea clave (el calendario del caso 2).</summary>
    private static void InvestigarParaLaTeoria(PartidaDeInvestigacion p)
    {
        var faltan = p.Caso.Teoria!.Huecos.Select(h => h.Opciones[h.Correcta].Requiere).Where(r => r != null).ToHashSet();
        for (var vuelta = 0; vuelta < 40; vuelta++)
        {
            var h = p.LugaresAbiertos.SelectMany(l => p.Acciones(l.Id)).FirstOrDefault(x => x.Da != null && faltan.Contains(x.Da) && !p.Tiene(x.Da));
            if (h == null) return;
            p.Investigar(h.Id);
        }
    }

    private static int[] Correctas(CasoDeInvestigacion c) => c.Teoria!.Huecos.Select(h => h.Correcta).ToArray();

    private static void GanarLaAudiencia(PartidaDeInvestigacion p)
    {
        while (p.Fase == Fase.Audiencia)
        {
            var t = p.TestimonioActual!;
            var i = t.Lineas.ToList().FindIndex(l => l.Contradice != null);
            Assert.True(p.Presentar(i, t.Lineas[i].Contradice!).Contradiccion);
        }
    }

    [Theory, MemberData(nameof(Casos))]
    public void Cada_caso_se_gana_con_tres_estrellas_siguiendo_lo_clave(string id)
    {
        var caso = CasosDeInvestigacion.Buscar(id);
        var estudio = new EstadoEstudio();
        var p = new PartidaDeInvestigacion(caso, estudio);
        InvestigarLoClave(p);
        p.PresentarEscrito(caso.Pretensiones.ToList().FindIndex(x => x.Correcta));
        GanarLaAudiencia(p);
        Assert.True(p.Fundado);
        Assert.Equal(3, p.Estrellas);
    }

    [Theory, MemberData(nameof(Casos))]
    public void En_cada_caso_caben_lo_clave_la_teoria_y_su_comprobacion(string id)
    {
        var caso = CasosDeInvestigacion.Buscar(id);
        Assert.NotNull(caso.Teoria);
        Assert.NotEmpty(caso.Vademecum);
        var p = new PartidaDeInvestigacion(caso);
        InvestigarLoClave(p);
        InvestigarParaLaTeoria(p);
        Assert.True(p.HorasRestantes >= 1, $"Quedan {p.HorasRestantes} h");
        var r = p.ComprobarTeoria(Correctas(caso));
        Assert.True(p.TeoriaSolida);
        Assert.True(p.ObjecionPreparada);
        Assert.NotEmpty(r.Lineas);
    }

    [Theory, MemberData(nameof(Casos))]
    public void Las_palabras_de_la_teoria_aparecen_al_descubrir_las_pruebas(string id)
    {
        var caso = CasosDeInvestigacion.Buscar(id);
        var p = new PartidaDeInvestigacion(caso);
        for (var i = 0; i < caso.Teoria!.Huecos.Count; i++)
        {
            var h = caso.Teoria.Huecos[i];
            if (h.Opciones[h.Correcta].Requiere != null) Assert.DoesNotContain(h.Correcta, p.OpcionesDisponibles(i));
            Assert.NotEmpty(p.OpcionesDisponibles(i)); // siempre hay algo que elegir, aunque sea equivocado
        }
        InvestigarLoClave(p);
        InvestigarParaLaTeoria(p);
        for (var i = 0; i < caso.Teoria.Huecos.Count; i++) Assert.Contains(caso.Teoria.Huecos[i].Correcta, p.OpcionesDisponibles(i));
    }

    [Fact]
    public void Comprobar_la_teoria_cuesta_una_hora_y_solo_dice_cuantos_errores_hay_mas_o_menos()
    {
        var caso = CasosDeInvestigacion.EscritoFantasma;
        var p = new PartidaDeInvestigacion(caso);
        InvestigarLoClave(p);
        var horas = p.HorasRestantes;
        var casi = Correctas(caso);
        casi[0] = p.OpcionesDisponibles(0).First(o => o != casi[0]);
        var r = p.ComprobarTeoria(casi);
        Assert.Equal(horas - 1, p.HorasRestantes);
        Assert.False(p.TeoriaSolida);
        Assert.Contains("uno o dos", r.Lineas[0].Texto);

        var mal = Enumerable.Range(0, caso.Teoria!.Huecos.Count).Select(i => p.OpcionesDisponibles(i).First(o => o != caso.Teoria.Huecos[i].Correcta)).ToArray();
        r = p.ComprobarTeoria(mal);
        Assert.Contains("más de dos", r.Lineas[0].Texto);
        Assert.Equal(2, p.ComprobacionesDeTeoria);
    }

    [Fact]
    public void No_se_puede_usar_una_palabra_que_todavia_no_se_descubrio()
    {
        var caso = CasosDeInvestigacion.EscritoFantasma;
        var p = new PartidaDeInvestigacion(caso);
        Assert.Throws<InvalidOperationException>(() => p.ComprobarTeoria(Correctas(caso)));
        Assert.Equal(caso.HorasDePlazo, p.HorasRestantes);
    }

    [Fact]
    public void La_objecion_preparada_perdona_el_primer_error_pero_no_un_papel_del_Coimero()
    {
        var caso = CasosDeInvestigacion.EscritoFantasma;
        var p = new PartidaDeInvestigacion(caso);
        InvestigarLoClave(p);
        p.ComprobarTeoria(Correctas(caso));
        p.PresentarEscrito(caso.Pretensiones.ToList().FindIndex(x => x.Correcta));
        var r = p.Presentar(0, "fotocopia");
        Assert.True(r.Salvado);
        Assert.Equal(PartidaDeInvestigacion.CredibilidadMaxima, p.Credibilidad);
        Assert.Equal(0, p.Errores);
        Assert.False(p.ObjecionPreparada);
        r = p.Presentar(0, "fotocopia");
        Assert.False(r.Salvado);
        Assert.Equal(PartidaDeInvestigacion.CredibilidadMaxima - 1, p.Credibilidad);
    }

    [Fact]
    public void Los_papeles_viciados_no_se_salvan_con_la_objecion()
    {
        var caso = CasosDeInvestigacion.PlazoEnLlamas;
        var p = new PartidaDeInvestigacion(caso);
        InvestigarLoClave(p);
        p.Investigar("c2-biblioteca-calendario");
        p.ComprobarTeoria(Correctas(caso));
        // Al Coimero ya no le alcanza el tiempo en este recorrido: se prueba en una partida aparte.
        var q = new PartidaDeInvestigacion(caso);
        q.Investigar("c2-pasillo-coimero");
        q.PresentarEscrito(1);
        var r = q.Presentar(1, "corregida");
        Assert.Equal(2, r.CredibilidadPerdida);
        Assert.True(p.TeoriaSolida);
    }

    [Theory]
    [InlineData(0, "Practicante")]
    [InlineData(1, "Asociado junior")]
    [InlineData(4, "Asociado")]
    [InlineData(6, "Asociado senior")]
    [InlineData(12, "Socio")]
    public void El_rango_del_estudio_sube_con_los_casos_ganados(int ganados, string rango)
    {
        var e = EstadoEstudio.Restaurar(0, 0, 50, 0, ganados);
        Assert.Equal(rango, e.Rango);
        if (ganados >= 10) Assert.Null(e.ProximoRango);
        else Assert.True(e.ProximoRango!.Value.Faltan > 0);
    }

    [Fact]
    public void Los_casos_estan_en_orden_y_tienen_ids_unicos()
    {
        var todos = CasosDeInvestigacion.Todos;
        Assert.Equal(new[] { 1, 2, 3 }, todos.Select(c => c.Numero));
        Assert.Equal(todos.Count, todos.Select(c => c.Id).Distinct().Count());
        Assert.Equal(7, CasosDeInvestigacion.PlazoEnLlamas.HoraDeInicio);
    }
}

/// <summary>v0.14.1: ayudas que salieron de la simulación de jugadores (Lion avisa cuántas pruebas faltan y señala la frase en la audiencia).</summary>
public class AyudasDeLionPruebas
{
    [Fact]
    public void Lion_dice_cuantas_pruebas_faltan_sin_decir_cuales()
    {
        var p = new PartidaDeInvestigacion(CasosDeInvestigacion.EscritoFantasma);
        Assert.Equal(5, p.PruebasQueFaltan);
        p.Investigar("soporte-tecnico");
        Assert.Equal(4, p.PruebasQueFaltan);
    }

    [Fact]
    public void En_la_audiencia_Lion_senala_la_frase_que_miente_y_gasta_una_pista()
    {
        var c = CasosDeInvestigacion.PlazoEnLlamas;
        var p = new PartidaDeInvestigacion(c);
        p.PresentarEscrito(1);
        var r = p.PedirPistaEnAudiencia();
        Assert.Equal(1, r.FraseSenalada);
        Assert.Equal(PartidaDeInvestigacion.PistasDeLionPorCaso - 1, p.PistasDeLionRestantes);
        p.PedirPistaEnAudiencia(); p.PedirPistaEnAudiencia();
        Assert.Null(p.PedirPistaEnAudiencia().FraseSenalada);
        Assert.Equal(PartidaDeInvestigacion.CredibilidadMaxima, p.Credibilidad);
    }

    [Fact]
    public void Sin_audiencia_no_hay_pista_de_frase()
    {
        var p = new PartidaDeInvestigacion(CasosDeInvestigacion.EscritoFantasma);
        Assert.Throws<InvalidOperationException>(() => p.PedirPistaEnAudiencia());
    }
}

/// <summary>v0.14.2: la teoría no se puede adivinar eligiendo «la palabra que apareció al último».</summary>
public class TeoriaNoAdivinablePruebas
{
    public static IEnumerable<object[]> Casos => CasosDeInvestigacion.Todos.Select(c => new object[] { c.Id });

    [Theory, MemberData(nameof(Casos))]
    public void Cada_hueco_tiene_al_menos_dos_palabras_que_se_desbloquean(string id)
    {
        foreach (var h in CasosDeInvestigacion.Buscar(id).Teoria!.Huecos)
            Assert.True(h.Opciones.Count(o => o.Requiere != null) >= 2, h.Antes);
    }

    [Theory, MemberData(nameof(Casos))]
    public void Con_todo_descubierto_hay_al_menos_tres_opciones_por_hueco(string id)
    {
        var c = CasosDeInvestigacion.Buscar(id);
        var p = new PartidaDeInvestigacion(c);
        // Descubre todo lo honesto que hay, sin atajos ni límite de tiempo práctico.
        var todas = c.Lugares.SelectMany(l => l.Hallazgos).Where(h => h.Da != null).Select(h => h.Da!).Concat(c.PruebasIniciales).ToHashSet();
        for (var i = 0; i < c.Teoria!.Huecos.Count; i++)
            Assert.True(c.Teoria.Huecos[i].Opciones.Count(o => o.Requiere == null || todas.Contains(o.Requiere)) >= 3);
    }
}
