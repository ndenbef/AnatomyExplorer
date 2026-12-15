using System;
using System.Collections.Generic;
using System.Linq;
using AnatomyExplorer.Metamodel.Source;

namespace AnatomyExplorer.Dsl.Parsing;

public sealed class DslParseResult
{
    private DslParseResult(
        AnatomyPlatform? platform,
        SourceMap sourceMap,
        IEnumerable<DslDiagnostic> diagnostics)
    {
        Platform = platform;
        SourceMap = sourceMap;
        Diagnostics = diagnostics.ToArray();
    }

    public AnatomyPlatform? Platform { get; }

    public SourceMap SourceMap { get; }

    public IReadOnlyList<DslDiagnostic> Diagnostics { get; }

    public bool Success =>
        Platform != null && Diagnostics.Count == 0;

    public static DslParseResult Fail(
        params DslDiagnostic[] diagnostics)
    {
        ArgumentNullException.ThrowIfNull(diagnostics);

        return new DslParseResult(
            null,
            new SourceMap(),
            diagnostics);
    }

    public static DslParseResult Ok(
        AnatomyPlatform platform,
        SourceMap map)
    {
        ArgumentNullException.ThrowIfNull(platform);
        ArgumentNullException.ThrowIfNull(map);

        return new DslParseResult(
            platform,
            map,
            Array.Empty<DslDiagnostic>());
    }
}