using System;
using System.Collections.Generic;
using System.Linq;
using AnatomyExplorer.Metamodel.Source;

namespace AnatomyExplorer.Dsl.Parsing;

public sealed class SourceMap
{
    private readonly Dictionary<(string Kind, string Id), SourceLocation>
        _locations = new();

    public void Register(
        string kind,
        string id,
        SourceLocation location)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(kind);
        ArgumentNullException.ThrowIfNull(id);

        if (!ElementKinds.All.Contains(kind))
        {
            throw new ArgumentException(
                $"Le type d'élément '{kind}' n'est pas reconnu.",
                nameof(kind));
        }

        // Une nouvelle position remplace l'ancienne.
        _locations[(kind, id)] = location;
    }

    public bool TryGetLocation(
        string kind,
        string? id,
        out SourceLocation location)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(kind);

        if (!ElementKinds.All.Contains(kind))
        {
            throw new ArgumentException(
                $"Le type d'élément '{kind}' n'est pas reconnu.",
                nameof(kind));
        }

        if (id is null)
        {
            location = default;
            return false;
        }

        return _locations.TryGetValue((kind, id), out location);
    }

    public int Count => _locations.Count;
}