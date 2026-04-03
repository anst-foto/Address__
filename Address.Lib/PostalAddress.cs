namespace Address.Lib;

public abstract class PostalAddress
{
    public abstract string Index { get; init; }
    public required string Country { get; init; }
    
    protected abstract string GenerateFullAddress();

    public override string ToString() => GenerateFullAddress();
}