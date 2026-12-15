using System;
using System.Collections.Generic;
using System.Linq;
using Expedientia.Logica.Expedientes;

namespace Expedientia.Logica.Persecucion
{
    public enum FinDePersecucion { EnCurso, Capturado, Fugado, SinPlazo }

    /// <summary>Lo que pasó al hacer algo.</summary>
    public sealed class Paso
    {
        public IReadOnlyList<LineaDeGuion> Lineas { get; }
        /// <summary>El estudio tuvo que dormir (de 22:00 a 7:00).</summary>
        public bool Durmio { get; internal set; }
        /// <summary>Rasgo del prófugo que se acaba de saber (se anota solo en la libreta).</summary>
        public TipoRasgo? Rasgo { get; internal set; }
        /// <summary>Se encontró el escondite: la partida terminó (captura o fuga).</summary>
        public bool Encuentro { get; internal set; }
        internal Paso(IEnumerable<LineaDeGuion> lineas) { Lineas = lineas.ToList(); }
    }

    /// <summary>Una nota de la libreta: lo que dijo un testigo, dónde y cuándo.</summary>
    public sealed class Nota
    {
        public string Ciudad { get; }
        public string Sitio { get; }
        public string Texto { get; }
        public Nota(string ciudad, string sitio, string texto) { Ciudad = ciudad; Sitio = sitio; Texto = texto; }
    }

    /// <summary>
    /// Una partida de persecución. Preguntar cuesta 2 horas; viajar, según la distancia; pedir la orden, 1 hora.
    /// De 22:00 a 7:00 el estudio duerme. Si vence el plazo, el prófugo se escapa con el botín.
    /// </summary>
    public sealed class PartidaDePersecucion
    {
        public const int HorasPorPregunta = 2;
        public const int HorasPorOrden = 1;
        public const int HoraDeDormir = 22;
        public const int HoraDeDespertar = 7;

        private readonly HashSet<(string, string)> _preguntados = new HashSet<(string, string)>();
        private readonly List<Nota> _libreta = new List<Nota>();
        private readonly Dictionary<TipoRasgo, string> _marcados = new Dictionary<TipoRasgo, string>();
        private readonly HashSet<string> _descartados = new HashSet<string>();
        private int _indiceRuta;

        public CasoDePersecucion Caso { get; }
        public int Hora { get; private set; }
        public string Ciudad { get; private set; }
        public FinDePersecucion Fin { get; private set; } = FinDePersecucion.EnCurso;
        public string? Orden { get; private set; }
        public int Viajes { get; private set; }
        public int ViajesEquivocados { get; private set; }
        public int ConsejosDeLion { get; private set; }

        public PartidaDePersecucion(CasoDePersecucion caso)
        {
            Caso = caso ?? throw new ArgumentNullException(nameof(caso));
            Hora = caso.HoraDeInicio;
            Ciudad = caso.Origen;
        }

        public bool Termino => Fin != FinDePersecucion.EnCurso;
        public int HorasRestantes => Math.Max(0, Caso.HoraLimite - Hora);
        public Parada ParadaActual => Caso.Paradas[Ciudad];
        public bool EnRuta => ParadaActual.EnRuta;
        /// <summary>Ciudades de la ruta ya alcanzadas (la del robo cuenta).</summary>
        public int CiudadesDeRutaAlcanzadas => _indiceRuta + 1;
        public IReadOnlyList<Nota> Libreta => _libreta;
        public IReadOnlyDictionary<TipoRasgo, string> Marcados => _marcados;
        public bool Preguntado(string sitio) => _preguntados.Contains((Ciudad, sitio));

        /// <summary>Consejos de Lion por caso: descarta dos destinos equivocados de la ciudad donde están.</summary>
        public int ConsejosPorCaso => Caso.Rango <= 1 ? 2 : 1;
        public int ConsejosRestantes => ConsejosPorCaso - ConsejosDeLion;

        /// <summary>Destinos a los que se puede viajar desde aquí. En una ciudad equivocada, solo volver.</summary>
        public IReadOnlyList<string> Destinos
        {
            get
            {
                if (!EnRuta) return new[] { Caso.Ruta[_indiceRuta] };
                return ParadaActual.Destinos.Where(d => !_descartados.Contains(Ciudad + ">" + d)).ToList();
            }
        }

        /// <summary>Avanza el reloj; si la acción termina entre las 22:00 y las 7:00, el estudio duerme hasta las 7:00 (un viaje largo de noche se hace durmiendo en el bus).</summary>
        public static int Avanzar(int hora, int horas, out bool durmio)
        {
            var t = hora + horas;
            var h = t % 24;
            durmio = false;
            if (h >= HoraDeDormir || h < HoraDeDespertar)
            {
                var dia = h >= HoraDeDormir ? t / 24 + 1 : t / 24;
                t = dia * 24 + HoraDeDespertar;
                durmio = true;
            }
            return t;
        }

        private bool Gastar(int horas, out bool durmio)
        {
            Hora = Avanzar(Hora, horas, out durmio);
            if (Hora <= Caso.HoraLimite) return true;
            Hora = Caso.HoraLimite;
            Fin = FinDePersecucion.SinPlazo;
            return false;
        }

        public Paso Preguntar(string sitio)
        {
            Exigir();
            var d = ParadaActual.Declaraciones.FirstOrDefault(x => x.Sitio == sitio) ?? throw new InvalidOperationException("No hay ese sitio en esta ciudad.");
            if (!Gastar(HorasPorPregunta, out var durmio)) return Vencido(durmio);
            var primera = _preguntados.Add((Ciudad, sitio));
            if (primera) _libreta.Add(new Nota(Ciudad, sitio, d.Texto));
            if (d.Escondite) return Encuentro(durmio);
            var paso = new Paso(new[] { new LineaDeGuion(d.Testigo, d.Texto) }) { Durmio = durmio, Rasgo = d.Rasgo };
            return paso;
        }

        public Paso Viajar(string ciudad)
        {
            Exigir();
            if (!Destinos.Contains(ciudad)) throw new InvalidOperationException("No se puede viajar ahí desde aquí.");
            if (!Gastar(Catalogo.HorasDeViaje(Ciudad, ciudad), out var durmio)) return Vencido(durmio);
            Viajes++;
            Ciudad = ciudad;
            var p = ParadaActual;
            if (p.EnRuta) _indiceRuta = Caso.Ruta.ToList().IndexOf(ciudad);
            else ViajesEquivocados++;
            return new Paso(new[] { new LineaDeGuion(Guion.Narrador, Catalogo.Ciudad(ciudad).Postal) }) { Durmio = durmio };
        }

        /// <summary>Anota (o borra, con null) un rasgo en el registro de sospechosos. No cuesta tiempo.</summary>
        public void Marcar(TipoRasgo tipo, string? valor)
        {
            if (valor == null) _marcados.Remove(tipo);
            else if (Catalogo.Valores(tipo).Contains(valor)) _marcados[tipo] = valor;
            else throw new ArgumentException("Ese valor no existe para ese rasgo.");
        }

        public IReadOnlyList<Sospechoso> Candidatos => Catalogo.Sospechosos.Where(s => s.Coincide(_marcados)).ToList();

        /// <summary>La jueza firma la orden de captura si el registro deja un solo sospechoso. Cuesta una hora.</summary>
        public Paso PedirOrden()
        {
            Exigir();
            var c = Candidatos;
            if (c.Count != 1)
                return new Paso(new[] { new LineaDeGuion(Guion.Valdivia, c.Count == 0
                    ? "Doctor, con esos rasgos no hay nadie en el registro. Revise sus notas."
                    : $"Doctor, con esos rasgos hay {c.Count} posibles. No firmo una orden contra media Cofradía.") });
            if (!Gastar(HorasPorOrden, out var durmio)) return Vencido(durmio);
            Orden = c[0].Id;
            return new Paso(new[]
            {
                new LineaDeGuion(Guion.Valdivia, $"Orden de captura contra {c[0].Nombre}, alias «{c[0].Apodo}». Firmada y sellada."),
                new LineaDeGuion(Guion.Gonzabio, "Ahora sí, socio: si lo alcanzamos, no se nos escapa."),
            }) { Durmio = durmio };
        }

        /// <summary>Lion descarta dos destinos equivocados de la ciudad actual (si los hay).</summary>
        public Paso PedirConsejo()
        {
            Exigir();
            if (ConsejosRestantes <= 0) return new Paso(new[] { new LineaDeGuion(Guion.Lion, "Ya no tengo corazonadas para este caso, socio. Lea bien a los testigos.") });
            if (!EnRuta) return new Paso(new[] { new LineaDeGuion(Guion.Lion, "Aquí nadie lo vio. Yo volvería por donde vinimos.") });
            var malos = Destinos.Where(d => d != SiguienteDeRuta).ToList();
            if (malos.Count == 0 || SiguienteDeRuta == null)
                return new Paso(new[] { new LineaDeGuion(Guion.Lion, "Aquí no hay nada que descartar. El prófugo está cerca: pregunten.") });
            ConsejosDeLion++;
            var quitar = malos.Take(Math.Min(2, malos.Count)).ToList();
            foreach (var q in quitar) _descartados.Add(Ciudad + ">" + q);
            var nombres = string.Join(" ni a ", quitar.Select(q => Catalogo.Ciudad(q).Nombre));
            return new Paso(new[] { new LineaDeGuion(Guion.Lion, $"Por lo que dicen los testigos, yo no iría a {nombres}.") });
        }

        private string? SiguienteDeRuta => _indiceRuta + 1 < Caso.Ruta.Count && EnRuta ? Caso.Ruta[_indiceRuta + 1] : null;

        private Paso Encuentro(bool durmio)
        {
            var p = Catalogo.Sospechoso(Caso.Profugo);
            var lineas = new List<LineaDeGuion> { new LineaDeGuion(Guion.Narrador, $"¡Ahí está! {p.Nombre}, «{p.Apodo}», con {Caso.Botin} bajo el brazo.") };
            if (Orden == Caso.Profugo) { Fin = FinDePersecucion.Capturado; lineas.AddRange(Caso.Captura); }
            else if (Orden == null) { Fin = FinDePersecucion.Fugado; lineas.AddRange(Caso.SinOrden); }
            else { Fin = FinDePersecucion.Fugado; lineas.AddRange(Caso.OrdenEquivocada); }
            return new Paso(lineas) { Durmio = durmio, Encuentro = true };
        }

        private Paso Vencido(bool durmio) => new Paso(Caso.SinPlazo) { Durmio = durmio };

        private void Exigir()
        {
            if (Termino) throw new InvalidOperationException("La persecución ya terminó.");
        }

        /// <summary>Honorarios al capturar: base por rango más un extra por cada hora que sobró.</summary>
        public int Honorarios => Fin == FinDePersecucion.Capturado ? 100 * Caso.Rango + 2 * HorasRestantes : 0;
    }
}
