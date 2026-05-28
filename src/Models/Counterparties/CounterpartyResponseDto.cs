namespace Models.Counterparties;

public class CounterpartyResponseDto
{
    public bool IsSuccess { get; init; }

    public string Message { get; init; } = string.Empty;
}