namespace AnatomyExplorer.Validation.Diagnostics
{
    public sealed record ValidationDiagnostic(string Code, Severity Severity, string Message, string ElementKind, string? ElementId, int? Line = null, int? Column = null);
}