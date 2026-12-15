// Exporta a JSON, para la demo web, los casos del modo investigación y casos generados del modo persecución (la misma fuente que el juego).
// Uso: dotnet run -- casos.json [persecucion.json]
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using Expedientia.Logica.Investigacion;
using Expedientia.Logica.Persecucion;

var opciones = new JsonSerializerOptions
{
    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
    Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    Converters = { new JsonStringEnumConverter() },
};
var salida = args.Length > 0 ? args[0] : "casos.json";
File.WriteAllText(salida, JsonSerializer.Serialize(CasosDeInvestigacion.Todos, opciones));
Console.WriteLine($"{CasosDeInvestigacion.Todos.Count} casos de investigación → {salida}");

if (args.Length > 1)
{
    const int porRango = 10;
    var ciudades = Catalogo.Ciudades;
    var persecucion = new
    {
        ciudades = ciudades.Select(c => new { c.Id, c.Nombre, c.Region, c.Latitud, c.Longitud, c.Postal }),
        horas = ciudades.ToDictionary(a => a.Id, a => ciudades.ToDictionary(b => b.Id, b => a.Id == b.Id ? 0 : Catalogo.HorasDeViaje(a.Id, b.Id))),
        sitios = Catalogo.Sitios,
        rasgos = Catalogo.Rasgos.Select(r => new { Tipo = r.Tipo.ToString(), r.Valor, r.Delata }),
        tipos = Enum.GetValues<TipoRasgo>().Select(t => new { Id = t.ToString(), Nombre = Catalogo.NombreDeRasgo(t) }),
        sospechosos = Catalogo.Sospechosos,
        rangos = Catalogo.Rangos,
        reglas = new
        {
            PartidaDePersecucion.HorasPorPregunta, PartidaDePersecucion.HorasPorOrden,
            PartidaDePersecucion.HoraDeDormir, PartidaDePersecucion.HoraDeDespertar,
        },
        casos = Catalogo.Rangos.ToDictionary(r => r.Nivel.ToString(), r => Enumerable.Range(1, porRango).Select(s => Generador.Generar(r.Nivel, s)).ToList()),
    };
    // Sin los valores por defecto (false, null) para que la página pese menos.
    var compactas = new JsonSerializerOptions(opciones) { DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingDefault };
    File.WriteAllText(args[1], JsonSerializer.Serialize(persecucion, compactas));
    Console.WriteLine($"{porRango * Catalogo.Rangos.Count} casos de persecución → {args[1]}");
}
