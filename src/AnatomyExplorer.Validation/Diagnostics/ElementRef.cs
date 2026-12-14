using AnatomyExplorer.Metamodel.Source;

namespace AnatomyExplorer.Validation.Diagnostics
{
  public sealed record ElementRef
  {
    public string Kind { get; }
    public string? Id { get; }

    public ElementRef(string kind, string? id)
    {
        if (string.IsNullOrWhiteSpace(kind) || !ElementKinds.All.Contains(kind))
        {
            throw new ArgumentException(
                $"La valeur '{kind}' n'est pas une constante valide du System.",
                nameof(kind));
        }

        Kind = kind;
        Id = id;
    }
  }
}