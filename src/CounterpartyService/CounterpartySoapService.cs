namespace CounterpartyService;

public class CounterpartySoapService : CounterpartyPortType
{
    private readonly FileMessageWriter _messageWriter;

    public CounterpartySoapService(FileMessageWriter messageWriter)
    {
        _messageWriter = messageWriter;
    }
    
    public void ReceiveCounterparty(ReceiveCounterparty request)
    {
        ReceiveCounterpartyAsync(request).GetAwaiter().GetResult();
    }

    public async Task ReceiveCounterpartyAsync(ReceiveCounterparty request)
    {
        var mdmObjectValue = request.Counterparty.Map();
        var json = CounterpartyJsonSerializer.Serialize(mdmObjectValue);
        await _messageWriter.WriteAsync(json);
    }
}