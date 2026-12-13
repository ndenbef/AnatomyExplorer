using AnatomyExplorer.Metamodel.Source;

namespace AnatomyExplorer.Metamodel.Source
{
    public class BodySystem
    {
        public string Id {get; set;} = string.Empty;
        public string Name {get; set;} = string.Empty;
        public string? Description {get; set;} = null;
        public List<AnatomicalStructure> Structures {get; set;} = new();
    }
}