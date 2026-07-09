namespace AIJobCopilot.Domain.Exceptions;

/// <summary>
/// Exception thrown when a requested entity is not found.
/// </summary>
public sealed class NotFoundException : DomainException
{
    /// <summary>
    /// The name of the entity that was not found.
    /// </summary>
    public string EntityName { get; }

    /// <summary>
    /// The key used to look up the entity.
    /// </summary>
    public object Key { get; }

    public NotFoundException(string entityName, object key)
        : base($"Entity \"{entityName}\" ({key}) was not found.")
    {
        EntityName = entityName;
        Key = key;
    }
}
