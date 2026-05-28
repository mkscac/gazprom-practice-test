namespace Models.Counterparties;

public class MdmObjectValue
{
    public List<MdmValue> Values { get; init; } = [];

    public void AddStringValue(string name, string? value)
    {
        if (string.IsNullOrWhiteSpace(name) || value == null)
            return;
        
        Values.Add(new MdmValue
        {
            Name = name,
            StringValue = value
        });
    }

    public void AddDateValue(string name, DateTime? value)
    {
        if (string.IsNullOrWhiteSpace(name) || value == null)
            return;
        
        Values.Add(new MdmValue
        {
            Name = name,
            DateValue = DateOnly.FromDateTime(value.Value),
        });
    }

    public void AddObjectValue(string name, List<MdmObjectValue>? values)
    {
        if (values == null || values.Count == 0)
            return;
        
        Values.Add(new MdmValue
        {
            Name = name,
            ObjectValues = values
        });
    }
}