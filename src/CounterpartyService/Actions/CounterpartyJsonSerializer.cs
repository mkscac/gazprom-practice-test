using System.Text.Json;
using System.Text.Json.Serialization;
using Models.Counterparties;

namespace CounterpartyService;

public static class CounterpartyJsonSerializer
{
    private static readonly JsonSerializerOptions Options = new JsonSerializerOptions()
    {
        DefaultIgnoreCondition =  JsonIgnoreCondition.WhenWritingNull,
    };
    
    public static string Serialize(MdmObjectValue value)
    {
        return JsonSerializer.Serialize(value, Options);
    }
}