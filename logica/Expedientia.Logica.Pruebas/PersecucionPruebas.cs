using Expedientia.Logica.Persecucion;

namespace Expedientia.Logica.Pruebas;

/// <summary>Modo persecución (v0.15.0): casos generados, reloj, orden de captura y finales.</summary>
public class PersecucionPruebas
{
    public static IEnumerable<object[]> Rangos => Catalogo.Rangos.Select(r => new object[] { r.Nivel });

    /// <summary>Un jugador que conoce todas las pistas: pregunta en los tres sitios, sigue la ruta y pide la orden apenas puede.</summary>
    internal static PartidaDePersecucion JugarAtento(CasoDePersecucion caso, int desviosPermitidos = 0, Random? azar = null, bool pedirOrden = true)
    {
        var p = new PartidaDePersecucion(caso);
        var desvios = 0;
        while (!p.Termino)
        {
            foreach (var d in p.ParadaActual.Declaraciones.Where(d => !d.Escondite).Take(p.EnRuta ? 3 : 1))
            {
                if (p.Termino || p.Preguntado(d.Sitio)) continue;
                var paso = p.Preguntar(d.Sitio);
                if (paso.Rasgo is TipoRasgo t) p.Marcar(t, Catalogo.Sospechoso(caso.Profugo).Rasgos[t]);
            }
            if (p.Termino) break;
            if (pedirOrden && p.Orden == null && p.Candidatos.Count == 1) p.PedirOrden();
            if (p.Termino) break;
            if (!p.EnRuta) { p.Viajar(p.Destinos[0]); continue; }
            if (p.Ciudad == caso.Destino)
            {
                p.Preguntar(p.ParadaActual.Declaraciones.First(d => d.Escondite).Sitio);
                break;
            }
            // Deduce el destino por las pistas: la ciudad del catálogo que tiene esas frases.
            var pista = p.ParadaActual.Declaraciones[0].Texto;
            var siguiente = p.Destinos.First(c => Catalogo.Ciudad(c).Pistas.Any(x => pista.StartsWith(x)));
            if (desvios < desviosPermitidos && azar != null)
            {
                desvios++;
                p.Viajar(p.Destinos.First(c => c != siguiente));
                continue;
            }
            p.Viajar(siguiente);
        }
        return p;
    }

    [Theory, MemberData(nameof(Rangos))]
    public void Cientos_de_casos_generados_son_validos_y_se_pueden_ganar(int rango)
    {
        for (var semilla = 0; semilla < 300; semilla++)
        {
            var caso = Generador.Generar(rango, semilla);
            Assert.Equal(Catalogo.Rangos[rango - 1].Ciudades, caso.Ruta.Count);
            var p = JugarAtento(caso);
            Assert.Equal(FinDePersecucion.Capturado, p.Fin);
            Assert.True(p.Honorarios > 0);
        }
    }

    public static IEnumerable<object[]> RangosQuePerdonan => Catalogo.Rangos.Where(r => r.Perdones > 0).Select(r => new object[] { r.Nivel });

    [Theory, MemberData(nameof(RangosQuePerdonan))]
    public void Un_viaje_equivocado_se_perdona(int rango)
    {
        for (var semilla = 0; semilla < 200; semilla++)
        {
            var p = JugarAtento(Generador.Generar(rango, semilla), desviosPermitidos: 1, azar: new Random(semilla));
            Assert.Equal(1, p.ViajesEquivocados);
            Assert.True(p.Fin == FinDePersecucion.Capturado, $"{p.Caso.Id}: {p.Fin}, faltaron horas");
        }
    }

    [Fact]
    public void Muchos_viajes_equivocados_hacen_vencer_el_plazo()
    {
        var perdidas = Enumerable.Range(0, 100)
            .Count(s => JugarAtento(Generador.Generar(3, s), desviosPermitidos: 6, azar: new Random(s)).Fin == FinDePersecucion.SinPlazo);
        Assert.True(perdidas > 80, $"Solo {perdidas} de 100 vencieron el plazo.");
    }

    [Fact]
    public void Ninguna_secuencia_al_azar_rompe_las_reglas()
    {
        var rng = new Random(11);
        var tipos = Enum.GetValues<TipoRasgo>();
        for (var s = 0; s < 1500; s++)
        {
            var caso = Generador.Generar(1 + s % 5, s);
            var p = new PartidaDePersecucion(caso);
            for (var paso = 0; paso < 120 && !p.Termino; paso++)
            {
                var antes = p.Hora;
                switch (rng.Next(6))
                {
                    case 0: case 1: p.Preguntar(p.ParadaActual.Declaraciones[rng.Next(3)].Sitio); break;
                    case 2: if (p.Destinos.Count > 0) p.Viajar(p.Destinos[rng.Next(p.Destinos.Count)]); break;
                    case 3: var t = tipos[rng.Next(tipos.Length)]; var v = Catalogo.Valores(t).ToList(); p.Marcar(t, rng.Next(5) == 0 ? null : v[rng.Next(v.Count)]); break;
                    case 4: p.PedirOrden(); break;
                    default: p.PedirConsejo(); break;
                }
                Assert.True(p.Hora >= antes);
                Assert.True(p.Hora <= caso.HoraLimite);
                Assert.True(p.Hora % 24 >= PartidaDePersecucion.HoraDeDespertar && p.Hora % 24 < PartidaDePersecucion.HoraDeDormir || p.Hora == caso.HoraLimite);
                Assert.True(caso.Paradas.ContainsKey(p.Ciudad));
            }
            Assert.Throws<InvalidOperationException>(() => { if (p.Termino) p.PedirOrden(); else throw new InvalidOperationException(); });
        }
    }

    [Fact]
    public void Sin_orden_el_profugo_se_escapa()
    {
        var p = JugarAtento(Generador.Generar(1, 5), pedirOrden: false);
        Assert.Equal(FinDePersecucion.Fugado, p.Fin);
    }

    [Fact]
    public void Con_la_orden_equivocada_el_profugo_se_escapa()
    {
        var caso = Generador.Generar(1, 9);
        var p = new PartidaDePersecucion(caso);
        var otro = Catalogo.Sospechosos.First(s => s.Id != caso.Profugo);
        foreach (var t in otro.Rasgos) p.Marcar(t.Key, t.Value);
        p.PedirOrden();
        Assert.Equal(otro.Id, p.Orden);
        foreach (var siguiente in caso.Ruta.Skip(1)) p.Viajar(siguiente);
        p.Preguntar(p.ParadaActual.Declaraciones.First(d => d.Escondite).Sitio);
        Assert.Equal(FinDePersecucion.Fugado, p.Fin);
    }

    [Fact]
    public void La_jueza_no_firma_si_quedan_varios_sospechosos()
    {
        var p = new PartidaDePersecucion(Generador.Generar(1, 1));
        p.Marcar(TipoRasgo.Genero, "Mujer");
        var hora = p.Hora;
        p.PedirOrden();
        Assert.Null(p.Orden);
        Assert.Equal(hora, p.Hora);
    }

    [Fact]
    public void La_misma_semilla_da_el_mismo_caso()
    {
        var a = Generador.Generar(2, 42);
        var b = Generador.Generar(2, 42);
        Assert.Equal(a.Ruta, b.Ruta);
        Assert.Equal(a.Profugo, b.Profugo);
        Assert.Equal(a.HoraLimite, b.HoraLimite);
        Assert.Equal(a.Paradas[a.Origen].Declaraciones.Select(d => d.Texto), b.Paradas[b.Origen].Declaraciones.Select(d => d.Texto));
    }

    [Fact]
    public void De_noche_el_estudio_duerme_hasta_las_siete()
    {
        Assert.Equal(24 + 7, PartidaDePersecucion.Avanzar(21, 2, out var durmio));
        Assert.True(durmio);
        Assert.Equal(12, PartidaDePersecucion.Avanzar(10, 2, out durmio));
        Assert.False(durmio);
        Assert.Equal(24 + 7, PartidaDePersecucion.Avanzar(20, 8, out durmio));
        Assert.True(durmio);
    }

    [Fact]
    public void Desde_una_ciudad_equivocada_solo_se_puede_volver()
    {
        var caso = Generador.Generar(1, 3);
        var p = new PartidaDePersecucion(caso);
        var malo = p.Destinos.First(d => d != caso.Ruta[1]);
        p.Viajar(malo);
        Assert.False(p.EnRuta);
        Assert.Equal(new[] { caso.Origen }, p.Destinos);
        Assert.All(p.ParadaActual.Declaraciones, d => Assert.Null(d.Rasgo));
    }

    [Fact]
    public void Lion_descarta_dos_destinos_equivocados()
    {
        var caso = Generador.Generar(1, 8);
        var p = new PartidaDePersecucion(caso);
        p.PedirConsejo();
        Assert.Equal(2, p.Destinos.Count);
        Assert.Contains(caso.Ruta[1], p.Destinos);
        Assert.Equal(1, p.ConsejosRestantes);
    }

    [Fact]
    public void Cada_sospechoso_tiene_rasgos_unicos_y_cada_ciudad_tres_pistas()
    {
        var perfiles = Catalogo.Sospechosos.Select(s => string.Join("|", s.Rasgos.Values)).ToList();
        Assert.Equal(perfiles.Count, perfiles.Distinct().Count());
        foreach (var s in Catalogo.Sospechosos)
            foreach (var r in s.Rasgos) Assert.Contains(r.Value, Catalogo.Valores(r.Key));
        Assert.All(Catalogo.Ciudades, c => Assert.True(c.Pistas.Count >= 3));
        // Ninguna pista se repite entre ciudades (si no, no se podría deducir el destino).
        var pistas = Catalogo.Ciudades.SelectMany(c => c.Pistas).ToList();
        Assert.Equal(pistas.Count, pistas.Distinct().Count());
    }

    [Fact]
    public void Los_rangos_suben_con_las_capturas()
    {
        Assert.Equal("Practicante", Catalogo.RangoPorCapturas(0).Nombre);
        Assert.Equal(2, Catalogo.RangoPorCapturas(2).Nivel);
        Assert.Equal(5, Catalogo.RangoPorCapturas(99).Nivel);
    }
}
