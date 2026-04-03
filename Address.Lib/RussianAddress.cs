using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Address.Lib;

public class RussianAddress : PostalAddress, IEnumerable<IValueObject>
{
    public override string Index { get; init; }
    public required SubjectInfo Subject {get; init; }
    public MunicipalityInfo? Municipality { get; init; }
    
    public IEnumerator<IValueObject> GetEnumerator()
    {
        var properties = this.GetType().GetProperties();
        foreach (var property in properties)
        {
            if (property.GetValue(this) is IValueObject value)
            {
                yield return value;
            }
        }
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
    
    protected override string GenerateFullAddress()
    {
        var list = this.Select(v => v.ToString()).ToList();
        return string.Join(", ", list);
    }
}