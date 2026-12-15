// Juega miles de casos generados del modo persecución con tres tipos de jugador simulado y mide la dificultad de cada rango.
// Uso: dotnet run -c Release [casos por rango]
using Expedientia.Logica.Persecucion;

var n = args.Length > 0 ? int.Parse(args[0]) : 2000;
var tipos = new (string nombre, double acierta, int pregunta)[] { ("novato", 0.65, 2), ("atento", 0.85, 3), ("experto", 0.97, 3) };
Console.WriteLine($"{n} casos por rango y tipo de jugador\n");
Console.WriteLine("Rango | Jugador | Captura | Sin plazo | Sin orden u orden mala | Viajes equivocados | Horas que sobran");
foreach (var r in Catalogo.Rangos)
    foreach (var (nombre, acierta, pregunta) in tipos)
    {
        var rng = new Random(42);
        int captura = 0, plazo = 0, fuga = 0; double malos = 0, horas = 0;
        for (var s = 0; s < n; s++)
        {
            var p = Jugar(new PartidaDePersecucion(Generador.Generar(r.Nivel, s)), acierta, pregunta, rng);
            if (p.Fin == FinDePersecucion.Capturado) { captura++; horas += p.HorasRestantes; }
            else if (p.Fin == FinDePersecucion.SinPlazo) plazo++;
            else fuga++;
            malos += p.ViajesEquivocados;
        }
        Console.WriteLine($"{r.Nombre} | {nombre} | {100.0 * captura / n:0}% | {100.0 * plazo / n:0}% | {100.0 * fuga / n:0}% | {malos / n:0.0} | {(captura > 0 ? horas / captura : 0):0}");
    }

static PartidaDePersecucion Jugar(PartidaDePersecucion p, double acierta, int pregunta, Random rng)
{
    var caso = p.Caso;
    var profugo = Catalogo.Sospechoso(caso.Profugo);
    while (!p.Termino)
    {
        if (!p.EnRuta)
        {
            p.Preguntar(p.ParadaActual.Declaraciones[0].Sitio);
            if (!p.Termino) p.Viajar(p.Destinos[0]);
            continue;
        }
        var ultima = p.Ciudad == caso.Destino;
        foreach (var d in p.ParadaActual.Declaraciones.OrderBy(_ => rng.Next()).Take(ultima ? 3 : pregunta))
        {
            if (p.Termino) break;
            if (p.Orden == null && p.Candidatos.Count == 1) p.PedirOrden();
            if (p.Termino || p.Preguntado(d.Sitio)) continue;
            var paso = p.Preguntar(d.Sitio);
            if (paso.Rasgo is TipoRasgo t) p.Marcar(t, profugo.Rasgos[t]);
        }
        if (p.Termino) break;
        if (p.Orden == null && p.Candidatos.Count == 1) p.PedirOrden();
        if (p.Termino) break;
        var i = caso.Ruta.ToList().IndexOf(p.Ciudad);
        var bien = caso.Ruta[i + 1];
        var malos = p.Destinos.Where(c => c != bien).ToList();
        p.Viajar(rng.NextDouble() < acierta || malos.Count == 0 ? bien : malos[rng.Next(malos.Count)]);
    }
    return p;
}
