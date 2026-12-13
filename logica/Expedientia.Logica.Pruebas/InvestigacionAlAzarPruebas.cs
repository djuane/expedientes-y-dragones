using Expedientia.Logica.Expedientes;
using Expedientia.Logica.Investigacion;

namespace Expedientia.Logica.Pruebas;

/// <summary>v0.14.3: miles de partidas con acciones al azar (incluidas las inválidas) para cazar estados imposibles.</summary>
public class InvestigacionAlAzarPruebas
{
    public static IEnumerable<object[]> Casos => CasosDeInvestigacion.Todos.Select(c => new object[] { c.Id });

    [Theory, MemberData(nameof(Casos))]
    public void Ninguna_secuencia_de_acciones_rompe_las_reglas(string id)
    {
        var caso = CasosDeInvestigacion.Buscar(id);
        var rng = new Random(7);
        var hallazgos = caso.Lugares.SelectMany(l => l.Hallazgos).ToList();
        for (var partida = 0; partida < 2000; partida++)
        {
            var estudio = new EstadoEstudio();
            var p = new PartidaDeInvestigacion(caso, estudio);
            for (var paso = 0; paso < 80 && p.Fase != Fase.Sentencia; paso++)
            {
                try
                {
                    switch (rng.Next(7))
                    {
                        case 0: case 1: p.Investigar(hallazgos[rng.Next(hallazgos.Count)].Id); break;
                        case 2: p.PedirPistaALion(); break;
                        case 3: p.ComprobarTeoria(caso.Teoria!.Huecos.Select(h => rng.Next(h.Opciones.Count)).ToArray()); break;
                        case 4: p.PresentarEscrito(rng.Next(caso.Pretensiones.Count)); break;
                        case 5: if (p.Fase == Fase.Audiencia) p.PedirPistaEnAudiencia(); else p.Repreguntar(0); break;
                        default:
                            var t = p.TestimonioActual;
                            var pr = caso.Pruebas[rng.Next(caso.Pruebas.Count)].Id;
                            p.Presentar(rng.Next(t?.Lineas.Count ?? 3), pr);
                            break;
                    }
                }
                catch (InvalidOperationException) { } // acción no permitida en ese momento: el motor la rechaza sin cambiar nada
                Assert.InRange(p.HorasRestantes, 0, caso.HorasDePlazo);
                Assert.InRange(p.Credibilidad, 0, PartidaDeInvestigacion.CredibilidadMaxima);
                Assert.InRange(p.PistasDeLionRestantes, 0, PartidaDeInvestigacion.PistasDeLionPorCaso);
                Assert.InRange(p.IndiceTestimonio, 0, caso.Testimonios.Count);
            }
            if (p.Fase == Fase.Sentencia)
            {
                Assert.NotNull(p.Fundado);
                Assert.Equal(p.Fundado == true ? 1 : 0, estudio.ExpedientesCerrados);
                Assert.InRange(p.Estrellas, p.Fundado == true ? 1 : 0, 3);
                Assert.True(p.Fundado == true || p.Credibilidad == 0);
            }
        }
    }
}
