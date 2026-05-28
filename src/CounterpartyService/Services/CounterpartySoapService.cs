using System.Text.RegularExpressions;
using CounterpartyService.Actions;
using CounterpartyService.Generated;
using Models.Counterparties;

namespace CounterpartyService.Services;

public partial class CounterpartySoapService(IFileMessageWriter messageWriter) : ICounterpartySoapService
{
    public CounterpartyResponseDto ReceiveCounterparty(ReceiveCounterpartyRequest request)
    {
        return ReceiveCounterpartyAsync(request.CounterpartyRequest).GetAwaiter().GetResult();
    }

    private async Task<CounterpartyResponseDto> ReceiveCounterpartyAsync(CounterpartyType counterparty)
    {
        if (!IsValidInn(counterparty.inn))
            return new CounterpartyResponseDto
            {
                IsSuccess = false,
                Message = "Invalid INN. INN must contain 10 or 12 digits."
            };
        
        var mdmObjectValue = counterparty.Map();
        var json = CounterpartyJsonSerializer.Serialize(mdmObjectValue);
        var filePath = await messageWriter.WriteAsync(json);
        
        return new CounterpartyResponseDto
        {
            IsSuccess = true,
            Message = $"AbsoluteFilePath: {filePath}"
        };
    }
    
    private static bool IsValidInn(string? inn)
    {
        return string.IsNullOrWhiteSpace(inn) || InnRegex().IsMatch(inn);
    }

    [GeneratedRegex(@"^(\d{10}|\d{12})$")]
    private static partial Regex InnRegex();
}
