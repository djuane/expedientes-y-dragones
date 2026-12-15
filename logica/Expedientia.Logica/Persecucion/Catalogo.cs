using System;
using System.Collections.Generic;
using System.Linq;

namespace Expedientia.Logica.Persecucion
{
    /// <summary>Una ciudad del mapa. Las pistas describen la ciudad sin nombrarla: quien la reconoce, sabe a dónde viajar.</summary>
    public sealed class Ciudad
    {
        public string Id { get; }
        public string Nombre { get; }
        public string Region { get; }
        /// <summary>Coordenadas aproximadas (grados) para calcular las horas de viaje.</summary>
        public double Latitud { get; }
        public double Longitud { get; }
        /// <summary>Lo que se ve al llegar.</summary>
        public string Postal { get; }
        /// <summary>Frases que la describen sin nombrarla («quería ver el lago…»). Revisarlas antes de publicar (ver LEEME del modo).</summary>
        public IReadOnlyList<string> Pistas { get; }

        public Ciudad(string id, string nombre, string region, double latitud, double longitud, string postal, params string[] pistas)
        {
            if (pistas.Length < 3) throw new ArgumentException("Cada ciudad necesita al menos tres pistas (una por testigo).");
            Id = id; Nombre = nombre; Region = region; Latitud = latitud; Longitud = longitud; Postal = postal; Pistas = pistas;
        }
    }

    /// <summary>Un sitio de la ciudad donde se pregunta (cada ciudad tiene tres).</summary>
    public sealed class Sitio
    {
        public string Id { get; }
        public string Nombre { get; }
        /// <summary>Quién responde en ese sitio.</summary>
        public string Testigo { get; }
        public Sitio(string id, string nombre, string testigo) { Id = id; Nombre = nombre; Testigo = testigo; }
    }

    public enum TipoRasgo { Genero, Especialidad, Movilidad, Pasatiempo, Sena }

    /// <summary>Una característica de un sospechoso y la frase con que un testigo la delata.</summary>
    public sealed class Rasgo
    {
        public TipoRasgo Tipo { get; }
        public string Valor { get; }
        public string Delata { get; }
        public Rasgo(TipoRasgo tipo, string valor, string delata) { Tipo = tipo; Valor = valor; Delata = delata; }
    }

    /// <summary>Un integrante de la Cofradía del Folio Perdido (personajes de ficción).</summary>
    public sealed class Sospechoso
    {
        public string Id { get; }
        public string Nombre { get; }
        public string Apodo { get; }
        public string Retrato { get; }
        public IReadOnlyDictionary<TipoRasgo, string> Rasgos { get; }
        public Sospechoso(string id, string nombre, string apodo, string retrato, string genero, string especialidad, string movilidad, string pasatiempo, string sena)
        {
            Id = id; Nombre = nombre; Apodo = apodo; Retrato = retrato;
            Rasgos = new Dictionary<TipoRasgo, string>
            {
                [TipoRasgo.Genero] = genero, [TipoRasgo.Especialidad] = especialidad, [TipoRasgo.Movilidad] = movilidad,
                [TipoRasgo.Pasatiempo] = pasatiempo, [TipoRasgo.Sena] = sena,
            };
        }
        public bool Coincide(IReadOnlyDictionary<TipoRasgo, string> marcados) => marcados.All(m => Rasgos[m.Key] == m.Value);
    }

    /// <summary>Un rango del estudio: a más rango, rutas más largas, menos margen y menos rasgos regalados.</summary>
    public sealed class Rango
    {
        public int Nivel { get; }
        public string Nombre { get; }
        /// <summary>Capturas necesarias para llegar a este rango.</summary>
        public int Capturas { get; }
        /// <summary>Ciudades de la ruta, contando la del robo y la del escondite.</summary>
        public int Ciudades { get; }
        /// <summary>Viajes equivocados (ida y vuelta) que caben en el plazo además de la ruta perfecta.</summary>
        public int Perdones { get; }
        /// <summary>Horas de holgura además de los perdones.</summary>
        public int Extra { get; }
        public Rango(int nivel, string nombre, int capturas, int ciudades, int perdones, int extra)
        { Nivel = nivel; Nombre = nombre; Capturas = capturas; Ciudades = ciudades; Perdones = perdones; Extra = extra; }
    }

    /// <summary>
    /// Todo lo fijo del modo persecución. Los sospechosos, el estudio y la Cofradía son de ficción;
    /// las ciudades son del Perú y sus pistas son de cultura general (geografía, sitios y comidas conocidas), no de derecho.
    /// </summary>
    public static class Catalogo
    {
        public static readonly IReadOnlyList<Ciudad> Ciudades = new[]
        {
            new Ciudad("lima", "Lima", "Lima", -12.05, -77.04, "La garúa cubre la Plaza Mayor. Bocinas, combis y un mar gris al fondo.",
                "Dijo que iba a la ciudad que cruza el río Rímac.",
                "Quería ver los acantilados de la Costa Verde.",
                "Preguntó cómo llegar a la Plaza Mayor donde está Palacio de Gobierno.",
                "Comentó que allá la garúa de invierno no deja ver el sol."),
            new Ciudad("arequipa", "Arequipa", "Arequipa", -16.40, -71.54, "Casonas de sillar blanco y, al fondo, un volcán de cono perfecto.",
                "Quería conocer la Ciudad Blanca, la de las casonas de sillar.",
                "Dijo que iba a ver de cerca el volcán Misti.",
                "Preguntó dónde se come el mejor rocoto relleno.",
                "Quería visitar el Monasterio de Santa Catalina."),
            new Ciudad("cusco", "Cusco", "Cusco", -13.53, -71.97, "Muros incas de piedras que encajan sin mezcla y calles empinadas.",
                "Dijo que iba a la antigua capital de los incas.",
                "Quería ver los muros de Sacsayhuamán.",
                "Preguntó por el templo del Qoricancha.",
                "Comentó que no se quería perder el Inti Raymi de junio."),
            new Ciudad("puno", "Puno", "Puno", -15.84, -70.02, "Un lago inmenso a casi cuatro mil metros y bandas que ensayan para la fiesta.",
                "Quería navegar en el lago Titicaca.",
                "Dijo que iba a bailar en la fiesta de la Virgen de la Candelaria.",
                "Preguntó cómo llegar a las islas flotantes de los uros.",
                "Llevaba pastillas para el soroche: dijo que iba a la orilla de un lago muy alto."),
            new Ciudad("trujillo", "Trujillo", "La Libertad", -8.11, -79.03, "Una plaza de casonas pintadas y el sol de la ciudad de la eterna primavera.",
                "Quería recorrer Chan Chan, la ciudad de barro.",
                "Dijo que iba al Festival de la Marinera.",
                "Comentó que iba a la ciudad de la eterna primavera.",
                "Preguntó por los caballitos de totora de Huanchaco."),
            new Ciudad("chiclayo", "Chiclayo", "Lambayeque", -6.77, -79.84, "Un mercado enorme, olor a culantro y calor del norte.",
                "Quería ver el museo de las Tumbas Reales del Señor de Sipán.",
                "Preguntó dónde sirven el mejor arroz con pato.",
                "Dijo que iba a la Ciudad de la Amistad.",
                "Quería comprar hierbas en el mercado de brujos."),
            new Ciudad("piura", "Piura", "Piura", -5.19, -80.63, "Algarrobos, sol fuerte y un río que a veces llega seco.",
                "Quería comprar filigrana de plata en Catacaos.",
                "Dijo que iba a la ciudad del eterno calor, entre algarrobos.",
                "Preguntó dónde se toma la mejor chicha de jora del norte.",
                "Quería ver las playas de Máncora."),
            new Ciudad("iquitos", "Iquitos", "Loreto", -3.75, -73.25, "Mototaxis por todos lados y un río tan ancho que parece mar.",
                "Dijo que iba a una ciudad a la que no se llega por carretera.",
                "Quería navegar por el río Amazonas.",
                "Preguntó por la Casa de Fierro.",
                "Comentó que iba a comer juane y tacacho en la selva."),
            new Ciudad("huancayo", "Huancayo", "Junín", -12.07, -75.21, "Un valle verde entre cerros y la feria dominical en plena calle.",
                "Quería recorrer el valle del Mantaro.",
                "Preguntó dónde se come la auténtica papa a la huancaína.",
                "Dijo que iba a ver las formaciones de Torre Torre.",
                "Quería comprar mates burilados."),
            new Ciudad("ayacucho", "Ayacucho", "Ayacucho", -13.16, -74.22, "Iglesias por todas partes y talleres de retablos en cada calle.",
                "Quería comprar un retablo para su sala.",
                "Dijo que iba a pasar la Semana Santa en la ciudad de las muchas iglesias.",
                "Preguntó cómo llegar a la Pampa de la Quinua.",
                "Quería probar el puca picante."),
            new Ciudad("ica", "Ica", "Ica", -14.07, -75.73, "Dunas doradas, viñedos y un oasis rodeado de arena.",
                "Quería bajar en tabla por las dunas de Huacachina.",
                "Dijo que iba a la vendimia, entre viñedos y bodegas de pisco.",
                "Preguntó dónde comprar tejas, el dulce típico de la ciudad.",
                "Quería sobrevolar las líneas de Nasca."),
            new Ciudad("tacna", "Tacna", "Tacna", -18.01, -70.25, "Un arco de piedra en el paseo y gente que cruza la frontera de compras.",
                "Dijo que iba a la ciudad heroica del extremo sur.",
                "Quería fotografiarse junto al Arco Parabólico.",
                "Preguntó cuánto se demora el cruce de frontera con Chile.",
                "Quería probar el picante a la tacneña."),
            new Ciudad("cajamarca", "Cajamarca", "Cajamarca", -7.16, -78.51, "Campiña verde, vacas lecheras y aguas termales que humean.",
                "Quería bañarse en los Baños del Inca.",
                "Preguntó por el Cuarto del Rescate.",
                "Dijo que iba a comprar quesos y manjar blanco en la sierra norte.",
                "Quería llegar para su carnaval, uno de los más famosos del Perú."),
            new Ciudad("huaraz", "Huaraz", "Áncash", -9.53, -77.53, "Nevados blancos detrás de cada techo y mochileros con piolets.",
                "Quería ver el Huascarán, el nevado más alto del Perú.",
                "Dijo que iba a caminar por la Cordillera Blanca.",
                "Preguntó cómo llegar a la laguna 69.",
                "Llevaba un piolet y una carpa: iba a los nevados de Áncash."),
            new Ciudad("chachapoyas", "Chachapoyas", "Amazonas", -6.23, -77.87, "Neblina de ceja de selva y casas de balcones de madera.",
                "Quería subir a la fortaleza de Kuélap.",
                "Dijo que iba a ver la catarata de Gocta.",
                "Preguntó por los sarcófagos de Karajía.",
                "Comentó que iba a la tierra de los guerreros de las nubes."),
            new Ciudad("tumbes", "Tumbes", "Tumbes", -3.57, -80.45, "Manglares, calor húmedo y puestos de conchas negras.",
                "Quería recorrer los manglares en bote.",
                "Preguntó dónde comer ceviche de conchas negras.",
                "Dijo que iba a la ciudad de la frontera con Ecuador.",
                "Quería ver las playas de Zorritos."),
            new Ciudad("pucallpa", "Pucallpa", "Ucayali", -8.38, -74.55, "Calor, río marrón y botes peque peque en la orilla.",
                "Quería pasear en la laguna Yarinacocha.",
                "Dijo que iba a la orilla del río Ucayali.",
                "Preguntó por la cerámica shipibo-konibo.",
                "Dijo que iba a la capital de Ucayali."),
        };

        /// <summary>Sitios donde se pregunta en cada ciudad (el generador elige tres por ciudad).</summary>
        public static readonly IReadOnlyList<Sitio> Sitios = new[]
        {
            new Sitio("mesa", "Mesa de Partes de la Corte", "la técnica de Mesa de Partes"),
            new Sitio("notaria", "Notaría de la plaza", "el notario"),
            new Sitio("terminal", "Terminal terrestre", "el boletero"),
            new Sitio("mercado", "Mercado central", "la casera del puesto de jugos"),
            new Sitio("comisaria", "Comisaría", "el suboficial de guardia"),
            new Sitio("colegio", "Biblioteca del Colegio de Abogados", "la bibliotecaria"),
            new Sitio("archivo", "Archivo de la Corte", "el archivero"),
            new Sitio("hotel", "Hostal de la esquina", "la recepcionista"),
            new Sitio("fotocopias", "Fotocopiadora frente al juzgado", "el chico de las fotocopias"),
        };

        public static readonly IReadOnlyList<Rasgo> Rasgos = new[]
        {
            new Rasgo(TipoRasgo.Genero, "Mujer", "Era una señora, eso sí lo vi."),
            new Rasgo(TipoRasgo.Genero, "Hombre", "Era un señor, de eso estoy seguro."),
            new Rasgo(TipoRasgo.Especialidad, "Penal", "Hablaba del Código Penal como si fuera su novela favorita."),
            new Rasgo(TipoRasgo.Especialidad, "Civil", "No paraba de hablar de contratos, herencias y linderos."),
            new Rasgo(TipoRasgo.Especialidad, "Laboral", "Me preguntó si me pagaban mis gratificaciones completas."),
            new Rasgo(TipoRasgo.Especialidad, "Tributario", "Me pidió boleta hasta por un caramelo y habló de impuestos media hora."),
            new Rasgo(TipoRasgo.Movilidad, "Combi", "Se fue colgado de la puerta de una combi."),
            new Rasgo(TipoRasgo.Movilidad, "Mototaxi", "Lo esperaba un mototaxi con el motor prendido."),
            new Rasgo(TipoRasgo.Movilidad, "Bicicleta", "Llegó en bicicleta y con el maletín en la canasta."),
            new Rasgo(TipoRasgo.Movilidad, "Auto antiguo", "Se fue en un auto antiguo que soltaba humo negro."),
            new Rasgo(TipoRasgo.Pasatiempo, "Ajedrez", "Llevaba un tablero de ajedrez de bolsillo."),
            new Rasgo(TipoRasgo.Pasatiempo, "Marinera", "Practicaba pasos de marinera mientras esperaba."),
            new Rasgo(TipoRasgo.Pasatiempo, "Fútbol", "Me preguntó el resultado del partido de anoche."),
            new Rasgo(TipoRasgo.Pasatiempo, "Crucigramas", "Me preguntó una palabra de siete letras para «demora»."),
            new Rasgo(TipoRasgo.Sena, "Lentes oscuros", "No se quitó los lentes oscuros ni bajo techo."),
            new Rasgo(TipoRasgo.Sena, "Bigote", "Se acariciaba un bigote frondoso."),
            new Rasgo(TipoRasgo.Sena, "Sombrero", "Llevaba un sombrero de ala ancha."),
            new Rasgo(TipoRasgo.Sena, "Anillo de oro", "Tenía un anillo de oro enorme en el meñique."),
        };

        public static Rasgo Rasgo(TipoRasgo tipo, string valor) => Rasgos.First(r => r.Tipo == tipo && r.Valor == valor);
        public static IEnumerable<string> Valores(TipoRasgo tipo) => Rasgos.Where(r => r.Tipo == tipo).Select(r => r.Valor);

        public static string NombreDeRasgo(TipoRasgo t) => t switch
        {
            TipoRasgo.Genero => "Género",
            TipoRasgo.Especialidad => "Especialidad",
            TipoRasgo.Movilidad => "Se moviliza en",
            TipoRasgo.Pasatiempo => "Pasatiempo",
            _ => "Seña particular",
        };

        /// <summary>La Cofradía del Folio Perdido: doce integrantes de ficción, cada uno con una combinación distinta de rasgos.</summary>
        public static readonly IReadOnlyList<Sospechoso> Sospechosos = new[]
        {
            new Sospechoso("ursula", "Úrsula Pajares", "La Foliadora", "rosita", "Mujer", "Civil", "Combi", "Crucigramas", "Anillo de oro"),
            new Sospechoso("tiburcio", "Tiburcio Lanas", "El Desglose", "tramitador", "Hombre", "Penal", "Mototaxi", "Fútbol", "Bigote"),
            new Sospechoso("filomena", "Filomena Cárdenas", "La Cautelar", "cliente", "Mujer", "Tributario", "Auto antiguo", "Ajedrez", "Lentes oscuros"),
            new Sospechoso("eustaquio", "Eustaquio Rondón", "El Sello Mojado", "eusebio", "Hombre", "Laboral", "Bicicleta", "Marinera", "Sombrero"),
            new Sospechoso("rebeca", "Rebeca Salinas", "La Notificadora", "usuario", "Mujer", "Penal", "Bicicleta", "Marinera", "Lentes oscuros"),
            new Sospechoso("anselmo", "Anselmo Quea", "El Cargo Perdido", "coimero", "Hombre", "Civil", "Auto antiguo", "Crucigramas", "Sombrero"),
            new Sospechoso("dorotea", "Dorotea Vílchez", "La Prórroga", "mendoza", "Mujer", "Laboral", "Mototaxi", "Fútbol", "Sombrero"),
            new Sospechoso("gumercindo", "Gumercindo Pazos", "El Improcedente", "narrador", "Hombre", "Tributario", "Combi", "Ajedrez", "Anillo de oro"),
            new Sospechoso("casimira", "Casimira Huallpa", "La Ventanilla", "rosita", "Mujer", "Civil", "Mototaxi", "Ajedrez", "Bigote"),
            new Sospechoso("leoncio", "Leoncio Barrantes", "El Plazo Vencido", "tramitador", "Hombre", "Penal", "Combi", "Crucigramas", "Lentes oscuros"),
            new Sospechoso("eduviges", "Eduviges Málaga", "La Fe de Erratas", "cliente", "Mujer", "Tributario", "Bicicleta", "Fútbol", "Anillo de oro"),
            new Sospechoso("pancracio", "Pancracio Ugarte", "El Copia Simple", "eusebio", "Hombre", "Laboral", "Auto antiguo", "Marinera", "Bigote"),
        };

        /// <summary>Lo que se roban: piezas del sistema de justicia de ficción.</summary>
        public static readonly IReadOnlyList<string> Botines = new[]
        {
            "el expediente original del caso Huamán",
            "el sello de la Mesa de Partes",
            "el libro de actas de la Notaría",
            "la llave del Archivo Central",
            "las grabaciones de la audiencia de ayer",
            "el padrón de peritos de la Corte",
            "el disco duro del juzgado",
            "la toga de la Doctora Valdivia",
            "el cuaderno de cargos de todo el año",
            "la campana de la sala de audiencias",
        };

        public static readonly IReadOnlyList<Rango> Rangos = new[]
        {
            new Rango(1, "Practicante", 0, 4, 2, 6),
            new Rango(2, "Asistente legal", 2, 5, 1, 6),
            new Rango(3, "Asociado", 5, 6, 1, 3),
            new Rango(4, "Asociado sénior", 9, 7, 1, 0),
            new Rango(5, "Socio", 14, 8, 0, 8),
        };

        public static Rango RangoPorCapturas(int capturas) => Rangos.Last(r => capturas >= r.Capturas);

        public static Ciudad Ciudad(string id) => Ciudades.First(c => c.Id == id);
        public static Sitio Sitio(string id) => Sitios.First(s => s.Id == id);
        public static Sospechoso Sospechoso(string id) => Sospechosos.First(s => s.Id == id);

        /// <summary>Horas de viaje entre dos ciudades: 2 de embarque más una por cada 180 km en línea recta (aprox.).</summary>
        public static int HorasDeViaje(string a, string b)
        {
            var x = Ciudad(a); var y = Ciudad(b);
            const double rad = Math.PI / 180;
            var dlat = (y.Latitud - x.Latitud) * rad; var dlon = (y.Longitud - x.Longitud) * rad;
            var h = Math.Sin(dlat / 2) * Math.Sin(dlat / 2) + Math.Cos(x.Latitud * rad) * Math.Cos(y.Latitud * rad) * Math.Sin(dlon / 2) * Math.Sin(dlon / 2);
            var km = 2 * 6371 * Math.Asin(Math.Sqrt(h));
            return 2 + (int)Math.Ceiling(km / 180);
        }
    }
}
