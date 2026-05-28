using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using Models.Counterparties;

namespace CounterpartyService.Actions;

public static class CounterpartyJsonSerializer
{
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true,
        DefaultIgnoreCondition =  JsonIgnoreCondition.WhenWritingNull,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };
    
    public static string Serialize(MdmObjectValue value)
    {
        return JsonSerializer.Serialize(value, Options);
    }
}