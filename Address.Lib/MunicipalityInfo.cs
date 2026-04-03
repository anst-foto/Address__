namespace Address.Lib;

public class MunicipalityInfo : ValueObject<MunicipalityType>, IValueObject
{
    public override required MunicipalityType Type { get; init; }
    public override required string Value { get; init; }

    public override string ToString() =>
        $"{EnumsMap.ToDisplay(Type, EnumsMap.MunicipalityTypeMap)} {Value}";
}