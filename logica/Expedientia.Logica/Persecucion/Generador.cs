using System;
using System.Collections.Generic;
using System.Linq;
using Expedientia.Logica.Expedientes;

namespace Expedientia.Logica.Persecucion
{
    /// <summary>
    /// Arma casos de persecución a partir del catálogo: elige prófugo, botín y ruta; reparte en cada ciudad
    /// tres pistas hacia la siguiente y los rasgos justos para identificarlo; y calcula un plazo que alcanza
    /// para la ruta perfecta más un margen según el rango. La misma semilla da siempre el mismo caso.
    /// </summary>
    public static class Generador
    {
        private static readonly string[] NoLoVieron =
        {
            "No he visto a nadie así por aquí, doctor.",
            "¿Alguien apurado con un paquete? Aquí no pasó nadie así.",
            "Ni idea. Hoy ha sido un día tranquilo.",
            "Le juro que no. Pregunte en otro lado.",
            "Por aquí no vino. ¿Seguro que es esta ciudad?",
        };

        private static readonly string[] Cerca =
        {
            "Cuidado, doctor: alguien así pasó hace un rato. Anda muy cerca.",
            "Lo vi entrar y salir varias veces. Está escondido por aquí.",
            "Se fue corriendo hace nada. Tenga cuidado.",
        };

        private static readonly string[] Secuaz =
        {
            "Por cierto, un tipo con terno raído me preguntó si alguien lo venía siguiendo.",
            "Ah, y otro señor me dejó una tarjeta de la «Cofradía del Folio Perdido». Qué raro.",
            "Un compinche suyo me pidió que le dijera que se olvide del caso. Eso le aviso.",
        };

        /// <summary>Genera el caso de la semilla dada para el rango dado (1 a 5).</summary>
        public static CasoDePersecucion Generar(int rango, int semilla)
        {
            var r = Catalogo.Rangos.First(x => x.Nivel == Math.Max(1, Math.Min(Catalogo.Rangos.Count, rango)));
            var azar = new Random(semilla * 7919 + r.Nivel);

            var profugo = Catalogo.Sospechosos[azar.Next(Catalogo.Sospechosos.Count)];
            var botin = Catalogo.Botines[azar.Next(Catalogo.Botines.Count)];

            // Ruta: ciudades distintas, cada salto de al menos 6 horas para que se sienta el viaje.
            var ciudades = Catalogo.Ciudades.Select(c => c.Id).ToList();
            var ruta = new List<string> { ciudades[azar.Next(ciudades.Count)] };
            while (ruta.Count < r.Ciudades)
            {
                var opciones = ciudades.Where(c => !ruta.Contains(c) && Catalogo.HorasDeViaje(ruta[ruta.Count - 1], c) >= 5).ToList();
                ruta.Add(opciones[azar.Next(opciones.Count)]);
            }
            var fuera = ciudades.Where(c => !ruta.Contains(c)).ToList();

            // Rasgos: los mínimos para identificarlo, más uno o dos de regalo en los rangos bajos.
            var tipos = RasgosMinimos(profugo, azar);
            var extra = r.Nivel <= 1 ? 2 : r.Nivel == 2 ? 1 : 0;
            foreach (var t in Enum.GetValues(typeof(TipoRasgo)).Cast<TipoRasgo>().Where(t => !tipos.Contains(t)).OrderBy(_ => azar.Next()).Take(extra)) tipos.Add(t);

            // Cada rasgo va en una declaración distinta antes de la última ciudad: así la orden se puede pedir antes de llegar al escondite.
            var huecos = new List<(int ciudad, int testigo)>();
            for (var i = 0; i < ruta.Count - 1; i++)
                for (var j = 0; j < 3; j++) huecos.Add((i, j));
            var escondite = azar.Next(3);
            var conRasgo = new Dictionary<(int, int), TipoRasgo>();
            foreach (var (t, h) in tipos.Zip(huecos.OrderBy(_ => azar.Next()), (t, h) => (t, h))) conRasgo[h] = t;

            var paradas = new Dictionary<string, Parada>();
            var secuazEn = 1 + azar.Next(Math.Max(1, ruta.Count - 2));
            for (var i = 0; i < ruta.Count; i++)
            {
                var sitios = Catalogo.Sitios.OrderBy(_ => azar.Next()).Take(3).ToList();
                var declaraciones = new Declaracion[3];
                var ultima = i == ruta.Count - 1;
                var pistas = ultima ? Cerca.OrderBy(_ => azar.Next()).ToList() : Catalogo.Ciudad(ruta[i + 1]).Pistas.OrderBy(_ => azar.Next()).Take(3).ToList();
                for (var j = 0; j < 3; j++)
                {
                    var s = sitios[j];
                    if (ultima && j == escondite)
                    {
                        declaraciones[j] = new Declaracion(s.Id, Capitalizar(s.Testigo), "¡Shh! Se metió detrás del mostrador hace un minuto.", escondite: true);
                        continue;
                    }
                    var texto = pistas[j];
                    TipoRasgo? rasgo = null;
                    if (conRasgo.TryGetValue((i, j), out var t)) { rasgo = t; texto += " " + Catalogo.Rasgo(t, profugo.Rasgos[t]).Delata; }
                    if (i == secuazEn && j == 0) texto += " " + Secuaz[azar.Next(Secuaz.Length)];
                    declaraciones[j] = new Declaracion(s.Id, Capitalizar(s.Testigo), texto, rasgo);
                }
                string[] destinos;
                if (ultima) destinos = Array.Empty<string>();
                else
                {
                    var malos = fuera.OrderBy(_ => azar.Next()).Take(3).ToList();
                    destinos = malos.Append(ruta[i + 1]).OrderBy(_ => azar.Next()).ToArray();
                    foreach (var m in malos)
                        if (!paradas.ContainsKey(m))
                        {
                            var ss = Catalogo.Sitios.OrderBy(_ => azar.Next()).Take(3).ToList();
                            var nadie = NoLoVieron.OrderBy(_ => azar.Next()).ToList();
                            paradas[m] = new Parada(m, false,
                                ss.Select((x, k) => new Declaracion(x.Id, Capitalizar(x.Testigo), nadie[k])).ToArray(),
                                Array.Empty<string>());
                        }
                }
                paradas[ruta[i]] = new Parada(ruta[i], true, declaraciones, destinos);
            }

            // Plazo: la ruta perfecta (preguntar en todos los sitios, pedir la orden) con el peor desvío posible
            // (ir y volver de un destino equivocado preguntando una vez). Del segundo perdón en adelante se suma el desvío más caro más una noche.
            const int inicio = 8; // lunes 8:00
            // La orden se puede pedir en cualquier ciudad: se toma el peor momento.
            var limite = 0;
            for (var k = 0; k < ruta.Count; k++) limite = Math.Max(limite, Recorrido(ruta, inicio, k, -1, null));
            var desvio = 0;
            for (var i = 0; i < ruta.Count - 1; i++)
                foreach (var m in paradas[ruta[i]].Destinos.Where(d => d != ruta[i + 1]))
                {
                    if (r.Perdones > 0)
                        for (var k = 0; k < ruta.Count; k++) limite = Math.Max(limite, Recorrido(ruta, inicio, k, i, m));
                    desvio = Math.Max(desvio, 2 * Catalogo.HorasDeViaje(ruta[i], m) + PartidaDePersecucion.HorasPorPregunta + 24 - PartidaDePersecucion.HoraDeDormir + PartidaDePersecucion.HoraDeDespertar);
                }
            limite += Math.Max(0, r.Perdones - 1) * desvio + r.Extra;
            // Si cae de noche, vence a las 7:00 del día siguiente (nadie trabaja de madrugada).
            limite = PartidaDePersecucion.Avanzar(limite, 0, out _);

            var origen = Catalogo.Ciudad(ruta[0]);
            var vence = CasoDePersecucion.Reloj(limite);
            var introduccion = new[]
            {
                new LineaDeGuion(Guion.Gonzabio, $"¡Socio! Se robaron {botin} en {origen.Nombre}. Fue alguien de la Cofradía del Folio Perdido."),
                new LineaDeGuion(Guion.Gonzabio, $"Sin eso, la audiencia se cae. El plazo vence el {vence}: hay que alcanzarlo antes."),
                new LineaDeGuion(Guion.Lion, "Pregunten en cada ciudad: los testigos dirán a dónde fue y cómo es. Anoten todo."),
                new LineaDeGuion(Guion.Valdivia, "Y tráiganme rasgos, doctores. Sin una orden de captura con nombre propio, no lo pueden detener."),
            };
            var captura = new[]
            {
                new LineaDeGuion(Guion.Quispe, "Queda usted detenido por orden del juzgado. Entregue eso."),
                new LineaDeGuion(Guion.Valdivia, $"Bien hecho, doctores. {Capitalizar(botin)} vuelve al juzgado y la audiencia va."),
                new LineaDeGuion(Guion.Gonzabio, "¡Así se trabaja! Uno menos de la Cofradía."),
            };
            var sinOrden = new[]
            {
                new LineaDeGuion(profugo.Nombre, "¿Orden de captura? ¿No tiene? Entonces, con su permiso…"),
                new LineaDeGuion(Guion.Quispe, "Sin orden no puedo detenerlo, doctor. Se nos fue."),
                new LineaDeGuion(Guion.Lion, "Teníamos que pedir la orden antes de llegar. La próxima, socio."),
            };
            var equivocada = new[]
            {
                new LineaDeGuion(Guion.Quispe, "Doctor, esta orden es contra otra persona. Con esto no lo puedo detener."),
                new LineaDeGuion(profugo.Nombre, "Revise mejor sus notas, colega. Hasta nunca."),
                new LineaDeGuion(Guion.Lion, "Algún rasgo anotamos mal. Hay que leer con calma a los testigos."),
            };
            var sinPlazo = new[]
            {
                new LineaDeGuion(Guion.Narrador, "Se venció el plazo. La audiencia se frustró y el prófugo se esfumó con el botín."),
                new LineaDeGuion(Guion.Gonzabio, "Perdimos demasiado tiempo en viajes equivocados. La próxima, socio."),
            };

            return new CasoDePersecucion($"p{r.Nivel}-{semilla}", semilla, r.Nivel, botin, profugo.Id, ruta.ToArray(), inicio, limite, paradas,
                introduccion, captura, sinOrden, equivocada, sinPlazo);
        }

        /// <summary>Hora a la que termina la ruta perfecta, pidiendo la orden en la ciudad <paramref name="orden"/> y con un desvío opcional desde la ciudad <paramref name="desde"/> hacia <paramref name="equivocada"/>.</summary>
        private static int Recorrido(IReadOnlyList<string> ruta, int inicio, int orden, int desde, string? equivocada)
        {
            var hora = inicio;
            for (var i = 0; i < ruta.Count; i++)
            {
                if (i > 0) hora = PartidaDePersecucion.Avanzar(hora, Catalogo.HorasDeViaje(ruta[i - 1], ruta[i]), out _);
                for (var j = 0; j < 3; j++) hora = PartidaDePersecucion.Avanzar(hora, PartidaDePersecucion.HorasPorPregunta, out _);
                if (i == orden) hora = PartidaDePersecucion.Avanzar(hora, PartidaDePersecucion.HorasPorOrden, out _);
                if (i == desde && equivocada != null)
                {
                    hora = PartidaDePersecucion.Avanzar(hora, Catalogo.HorasDeViaje(ruta[i], equivocada), out _);
                    hora = PartidaDePersecucion.Avanzar(hora, PartidaDePersecucion.HorasPorPregunta, out _);
                    hora = PartidaDePersecucion.Avanzar(hora, Catalogo.HorasDeViaje(equivocada, ruta[i]), out _);
                }
            }
            return hora;
        }

        /// <summary>El conjunto más chico de tipos de rasgo que deja solo al prófugo en el registro (si hay varios, uno al azar).</summary>
        public static List<TipoRasgo> RasgosMinimos(Sospechoso profugo, Random azar)
        {
            var todos = Enum.GetValues(typeof(TipoRasgo)).Cast<TipoRasgo>().ToArray();
            for (var tam = 1; tam <= todos.Length; tam++)
            {
                var conjuntos = Combinaciones(todos, tam)
                    .Where(c => Catalogo.Sospechosos.Count(s => c.All(t => s.Rasgos[t] == profugo.Rasgos[t])) == 1).ToList();
                if (conjuntos.Count > 0) return conjuntos[azar.Next(conjuntos.Count)].ToList();
            }
            throw new InvalidOperationException("Hay dos sospechosos con los mismos rasgos.");
        }

        private static IEnumerable<TipoRasgo[]> Combinaciones(TipoRasgo[] tipos, int tam)
        {
            if (tam == 0) { yield return Array.Empty<TipoRasgo>(); yield break; }
            for (var i = 0; i <= tipos.Length - tam; i++)
                foreach (var resto in Combinaciones(tipos.Skip(i + 1).ToArray(), tam - 1))
                    yield return new[] { tipos[i] }.Concat(resto).ToArray();
        }

        private static string Capitalizar(string s) => s.Length == 0 ? s : char.ToUpperInvariant(s[0]) + s.Substring(1);
    }
}
