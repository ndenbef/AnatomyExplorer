namespace AnatomyExplorer.Dsl.Parsing;

public sealed record DslDiagnostic(
    string Code,
    string Message,
    int Line,
    int Column);