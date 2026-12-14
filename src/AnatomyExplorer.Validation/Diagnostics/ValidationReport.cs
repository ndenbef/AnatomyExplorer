namespace AnatomyExplorer.Validation.Diagnostics;

public sealed class ValidationReport
{
    public ValidationReport(IEnumerable<ValidationDiagnostic> diagnostics)
    {
        ArgumentNullException.ThrowIfNull(diagnostics);
        Diagnostics = diagnostics.ToArray();
    }

    public IReadOnlyList<ValidationDiagnostic> Diagnostics { get; }

    public bool IsValid => ErrorCount == 0;

    public int ErrorCount => Diagnostics.Count(d => d.Severity == Severity.Error);

    public int WarningCount => Diagnostics.Count(d => d.Severity == Severity.Warning);

    public ValidationReport Map(Func<ValidationDiagnostic, ValidationDiagnostic> transform)
    {
        ArgumentNullException.ThrowIfNull(transform);
        return new ValidationReport(Diagnostics.Select(transform));
    }
}