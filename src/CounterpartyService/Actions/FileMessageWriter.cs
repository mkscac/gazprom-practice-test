namespace CounterpartyService;

public class FileMessageWriter
{
    public async Task WriteAsync(string value)
    {
        var path = $"counterparty-json-{DateTime.UtcNow:yyyyMMdd-HHmmss}.txt";
        
        await using var sw = new StreamWriter(path, false);
        await sw.WriteAsync(value);
    }
}