using FluentValidation.Results;

namespace TaskManager.Api.Common.Exceptions;

public sealed class ValidationException(IEnumerable<ValidationFailure> failures)
    : Exception("One or more validation errors occurred.")
{
    public IDictionary<string, string[]> Errors { get; } = failures
        .GroupBy(f => f.PropertyName, StringComparer.OrdinalIgnoreCase)
        .ToDictionary(
            g => g.Key,
            g => g.Select(f => f.ErrorMessage).ToArray(),
            StringComparer.OrdinalIgnoreCase);
}
