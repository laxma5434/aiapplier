using FluentValidation.Results;

namespace AIJobCopilot.Application.Exceptions;

/// <summary>
/// Exception thrown when one or more validation failures occur in the pipeline.
/// </summary>
public sealed class ValidationException : Exception
{
    /// <summary>
    /// Gets the dictionary of field-level validation errors.
    /// Keys are property names; values are arrays of error messages for that property.
    /// </summary>
    public IDictionary<string, string[]> Errors { get; }

    public ValidationException()
        : base("One or more validation failures have occurred.")
    {
        Errors = new Dictionary<string, string[]>();
    }

    public ValidationException(IEnumerable<ValidationFailure> failures)
        : this()
    {
        Errors = failures
            .GroupBy(f => f.PropertyName, f => f.ErrorMessage)
            .ToDictionary(g => g.Key, g => g.ToArray());
    }
}
