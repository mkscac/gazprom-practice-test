namespace Models.Counterparties;

public class MdmValue
{
    public string Name { get; init; } = string.Empty;
    
    public string? StringValue { get; init; }
    
    public DateOnly? DateValue { get; init; }
    
    public List<MdmObjectValue>? ObjectValues { get; init; }
}