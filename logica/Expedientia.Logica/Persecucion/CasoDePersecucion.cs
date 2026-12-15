using System;
using System.Collections.Generic;
using System.Linq;
using Expedientia.Logica.Expedientes;

namespace Expedientia.Logica.Persecucion
{
    /// <summary>Lo que dice un testigo en un sitio de una ciudad.</summary>
    public sealed class Declaracion
    {
        public string Sitio { get; }
        public string Testigo { get; }
        public string Texto { get; }
        /// <summary>Rasgo del prófugo que delata esta declaración; null si no delata ninguno.</summary>
        public TipoRasgo? Rasgo { get; }
        /// <summary>Aquí se esconde el prófugo (solo en la última ciudad de la ruta).</summary>
        public bool Escondite { get; }
        public Declaracion(string sitio, string testigo, string texto, TipoRasgo? rasgo = null, bool escondite = false)
        { Sitio = sitio; Testigo = testigo; Texto = texto; Rasgo = rasgo; Escondite = escondite; }
    }

    /// <summary>Una ciudad tal como está en este caso: qué dice cada testigo y a dónde se puede viajar desde ahí.</summary>
    public sealed class Parada
    {
        public string Ciudad { get; }
        /// <summary>Está en la ruta del prófugo (si no, es un destino equivocado y los testigos no lo vieron).</summary>
        public bool EnRuta { get; }
        public IReadOnlyList<Declaracion> Declaraciones { get; }
        /// <summary>Destinos que se ofrecen desde aquí (en una ciudad equivocada se ofrece solo volver, y lo decide la partida).</summary>
        public IReadOnlyList<string> Destinos { get; }
        public Parada(string ciudad, bool enRuta, Declaracion[] declaraciones, string[] destinos)
        { Ciudad = ciudad; EnRuta = enRuta; Declaraciones = declaraciones; Destinos = destinos; }
    }

    /// <summary>
    /// Un caso de persecución: un integrante de la Cofradía del Folio Perdido se robó algo y huye por el país.
    /// El estudio sigue las pistas de ciudad en ciudad, pide la orden de captura con los rasgos que juntó
    /// y lo alcanza en su escondite antes de que venza el plazo.
    /// </summary>
    public sealed class CasoDePersecucion
    {
        public string Id { get; }
        public int Semilla { get; }
        public int Rango { get; }
        public string Botin { get; }
        public string Profugo { get; }
        public IReadOnlyList<string> Ruta { get; }
        /// <summary>Hora (desde el lunes 00:00) en que empieza la persecución.</summary>
        public int HoraDeInicio { get; }
        /// <summary>Hora (desde el lunes 00:00) en que vence el plazo.</summary>
        public int HoraLimite { get; }
        public IReadOnlyDictionary<string, Parada> Paradas { get; }
        public IReadOnlyList<LineaDeGuion> Introduccion { get; }
        public IReadOnlyList<LineaDeGuion> Captura { get; }
        public IReadOnlyList<LineaDeGuion> SinOrden { get; }
        public IReadOnlyList<LineaDeGuion> OrdenEquivocada { get; }
        public IReadOnlyList<LineaDeGuion> SinPlazo { get; }

        public CasoDePersecucion(string id, int semilla, int rango, string botin, string profugo, string[] ruta, int horaDeInicio, int horaLimite,
            Dictionary<string, Parada> paradas, LineaDeGuion[] introduccion, LineaDeGuion[] captura, LineaDeGuion[] sinOrden,
            LineaDeGuion[] ordenEquivocada, LineaDeGuion[] sinPlazo)
        {
            Id = id; Semilla = semilla; Rango = rango; Botin = botin; Profugo = profugo; Ruta = ruta; HoraDeInicio = horaDeInicio; HoraLimite = horaLimite;
            Paradas = paradas; Introduccion = introduccion; Captura = captura; SinOrden = sinOrden; OrdenEquivocada = ordenEquivocada; SinPlazo = sinPlazo;
            Validar();
        }

        public string Origen => Ruta[0];
        public string Destino => Ruta[Ruta.Count - 1];

        private void Validar()
        {
            if (Ruta.Count < 3 || Ruta.Distinct().Count() != Ruta.Count) throw new ArgumentException("La ruta necesita al menos tres ciudades distintas.");
            foreach (var c in Ruta)
                if (!Paradas.TryGetValue(c, out var p) || !p.EnRuta) throw new ArgumentException($"Falta la parada de {c}.");
            for (var i = 0; i < Ruta.Count - 1; i++)
                if (!Paradas[Ruta[i]].Destinos.Contains(Ruta[i + 1])) throw new ArgumentException("Desde cada ciudad se tiene que poder seguir la ruta.");
            if (Paradas[Destino].Declaraciones.Count(d => d.Escondite) != 1) throw new ArgumentException("La última ciudad tiene exactamente un escondite.");
            if (Paradas.Values.Where(p => !p.EnRuta).Any(p => Ruta.Contains(p.Ciudad))) throw new ArgumentException("Un destino equivocado no puede estar en la ruta.");
            // Con todos los rasgos que se pueden juntar, tiene que quedar un solo sospechoso.
            var rasgos = Paradas.Values.SelectMany(p => p.Declaraciones).Where(d => d.Rasgo != null).Select(d => d.Rasgo!.Value).Distinct()
                .ToDictionary(t => t, t => Catalogo.Sospechoso(Profugo).Rasgos[t]);
            if (Catalogo.Sospechosos.Count(s => s.Coincide(rasgos)) != 1) throw new ArgumentException("Los rasgos del caso no bastan para identificar al prófugo.");
            if (HoraLimite <= HoraDeInicio) throw new ArgumentException("El plazo tiene que vencer después de empezar.");
        }

        private static readonly string[] Dias = { "lunes", "martes", "miércoles", "jueves", "viernes", "sábado", "domingo" };

        /// <summary>«martes 14:00» para una hora contada desde el lunes 00:00.</summary>
        public static string Reloj(int hora) => $"{Dias[(hora / 24) % 7]} {hora % 24:00}:00";
    }
}
