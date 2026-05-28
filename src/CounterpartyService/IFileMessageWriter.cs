namespace CounterpartyService;

public interface IFileMessageWriter
{
    Task<string> WriteAsync(string value);
}