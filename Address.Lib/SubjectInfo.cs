namespace Address.Lib;

public class SubjectInfo : ValueObject<SubjectRfType>, IValueObject
{
    public override required SubjectRfType Type { get; init; }
    public override required string Value { get; init; }

    public override string ToString() =>
        $"{Value} {EnumsMap.ToDisplay(Type, EnumsMap.SubjectRfTypeMap)}";
}