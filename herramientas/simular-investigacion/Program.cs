// Juega miles de partidas del modo investigación con tres tipos de jugador simulado y mide la dificultad de cada caso.
// Uso: dotnet run -c Release [partidas]
using Expedientia.Logica.Investigacion;

var n = args.Length > 0 ? int.Parse(args[0]) : 5000;
Console.WriteLine($"{n} partidas por caso y tipo de jugador\n");
Console.WriteLine("Caso | Jugador | Gana | 3★ | Pruebas completas al ir a la audiencia | Errores medios | Horas que sobran");
foreach (var caso in CasosDeInvestigacion.Todos)
    foreach (var tipo in new[] { "novato", "atento", "experto" })
    {
        var rng = new Random(42);
        int gana = 0, tres = 0, completas = 0; double errores = 0, horas = 0;
        for (var i = 0; i < n; i++)
        {
            var p = new PartidaDeInvestigacion(caso);
            var r = Jugar(p, tipo, rng);
            if (p.Fundado == true) gana++;
            if (p.Estrellas == 3) tres++;
            if (r) completas++;
            errores += p.Errores; horas += p.HorasRestantes;
        }
        Console.WriteLine($"{caso.Numero} | {tipo} | {100.0 * gana / n:F0} % | {100.0 * tres / n:F0} % | {100.0 * completas / n:F0} % | {errores / n:F1} | {horas / n:F1}");
    }

// Devuelve si tenía todas las pruebas que rompen testimonios al ir a la audiencia.
static bool Jugar(PartidaDeInvestigacion p, string tipo, Random rng)
{
    var caso = p.Caso;
    var necesarias = caso.Testimonios.SelectMany(t => t.Lineas).Where(l => l.Contradice != null).Select(l => l.Contradice!).ToHashSet();
    // Investigación
    if (tipo == "experto")
    {
        for (var v = 0; v < 40; v++)
        {
            var h = p.LugaresAbiertos.SelectMany(l => p.Acciones(l.Id)).FirstOrDefault(x => x.Clave);
            if (h == null) break;
            p.Investigar(h.Id);
        }
    }
    else
    {
        var pistas = tipo == "atento" ? PartidaDeInvestigacion.PistasDeLionPorCaso : 0;
        while (p.HorasRestantes > 0)
        {
            var acciones = p.LugaresAbiertos.SelectMany(l => p.Acciones(l.Id)).Where(h => h.Horas <= p.HorasRestantes).ToList();
            if (acciones.Count == 0) break;
            // El atento evita al Coimero y sigue la pista de Lion cuando la pide.
            if (tipo == "atento") acciones = acciones.Where(h => !h.Atajo).ToList();
            if (acciones.Count == 0) break;
            Hallazgo elegido;
            if (pistas > 0 && rng.NextDouble() < 0.35)
            {
                pistas--;
                var lugar = p.LugaresAbiertos.FirstOrDefault(l => p.Acciones(l.Id).Any(h => h.Clave && h.Horas <= p.HorasRestantes));
                elegido = lugar != null ? p.Acciones(lugar.Id).First(h => h.Clave && h.Horas <= p.HorasRestantes) : acciones[rng.Next(acciones.Count)];
                p.PedirPistaALion();
            }
            else elegido = acciones[rng.Next(acciones.Count)];
            p.Investigar(elegido.Id);
            // El atento va a la audiencia si cree tener suficiente (aquí: si ya tiene todo lo necesario).
            if (tipo == "atento" && necesarias.All(p.Tiene)) break;
        }
    }
    var completas = necesarias.All(p.Tiene);
    // Escrito
    var correcta = caso.Pretensiones.ToList().FindIndex(x => x.Correcta);
    var pret = tipo == "experto" ? correcta : tipo == "atento" ? (rng.NextDouble() < 0.75 ? correcta : (correcta + 1) % caso.Pretensiones.Count) : rng.Next(caso.Pretensiones.Count);
    p.PresentarEscrito(pret);
    // Audiencia
    var fallidas = new HashSet<(int, int, string)>();
    while (p.Fase == Fase.Audiencia)
    {
        var t = p.TestimonioActual!;
        var presentables = p.Presentables.Where(x => !(tipo != "novato" && x.Viciada)).Select(x => x.Id).ToList();
        if (presentables.Count == 0) presentables = p.Presentables.Select(x => x.Id).ToList();
        int linea; string prueba;
        int? senalada = null;
        if (tipo == "atento" && p.PistasDeLionRestantes > 0) senalada = p.PedirPistaEnAudiencia().FraseSenalada;
        var buena = t.Lineas.ToList().FindIndex(l => l.Contradice != null);
        if (tipo == "experto" || (tipo == "atento" && rng.NextDouble() < 0.6 && p.Tiene(t.Lineas[buena].Contradice!)))
        { linea = buena; prueba = t.Lineas[buena].Contradice!; if (!p.Tiene(prueba)) prueba = presentables[rng.Next(presentables.Count)]; }
        else
        {
            var lineas = senalada != null ? new[] { senalada.Value } : Enumerable.Range(0, t.Lineas.Count).ToArray();
            var opciones = (from l in lineas from pr in presentables where !fallidas.Contains((p.IndiceTestimonio, l, pr)) select (l, pr)).ToList();
            if (opciones.Count == 0) opciones = (from l in Enumerable.Range(0, t.Lineas.Count) from pr in presentables select (l, pr)).ToList();
            (linea, prueba) = opciones[rng.Next(opciones.Count)];
        }
        var idx = p.IndiceTestimonio;
        var r = p.Presentar(linea, prueba);
        if (!r.Contradiccion && tipo != "novato") fallidas.Add((idx, linea, prueba));
    }
    return completas;
}
