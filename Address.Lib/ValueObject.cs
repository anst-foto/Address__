using System;

namespace Address.Lib;

public interface IValueObject
{
    
}

public abstract class ValueObject<TValueType> where TValueType : struct, Enum
{
    public abstract required TValueType Type { get; init; }
    public abstract required string Value { get; init; }
}