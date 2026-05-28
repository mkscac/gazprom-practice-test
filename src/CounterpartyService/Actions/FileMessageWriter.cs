namespace CounterpartyService.Actions;

public class FileMessageWriter : IFileMessageWriter
{
    private readonly string _directoryPath = Path.Combine(Directory.GetCurrentDirectory(), "Files");
    
    public async Task<string> WriteAsync(string value)
    {
        if (!Directory.Exists(_directoryPath))
            Directory.CreateDirectory(_directoryPath);
        
        var path = Path.Combine(
            _directoryPath, 
            $"counterparty-{DateTime.UtcNow:yyyyMMdd-HHmmss}-{Guid.NewGuid():N}.json");
        
        await using var sw = new StreamWriter(path, false);
        await sw.WriteAsync(value);
        return path;
    }
}