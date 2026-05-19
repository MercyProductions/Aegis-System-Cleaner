namespace Aegis.Core.Data;

public sealed class SchemaMigration
{
    public int Version { get; init; }
    public required string Name { get; init; }
    public required string Sql { get; init; }
}
