// Exporta los casos del modo investigación a JSON para la demo web (la misma fuente que el juego).
using System.Text.Encodings.Web;
using System.Text.Json;
using Expedientia.Logica.Investigacion;

var opciones = new JsonSerializerOptions
{
    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
    Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
};
var salida = args.Length > 0 ? args[0] : "casos.json";
File.WriteAllText(salida, JsonSerializer.Serialize(CasosDeInvestigacion.Todos, opciones));
Console.WriteLine($"{CasosDeInvestigacion.Todos.Count} casos → {salida}");
