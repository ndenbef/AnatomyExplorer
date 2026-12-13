using System.ComponentModel;
using AnatomyExplorer.Metamodel.Source;

namespace AnatomyExplorer.Metamodel.Source
{
    public class AnatomicalStructure
    {
        public string Id {get; set;} = string.Empty;
        public string Name {get; set;} = string.Empty;
        public string? Description {get; set;} = null;
        public string? ImagePath {get; set;} = null;
        public AnatomyCategory Category {get; set;} = AnatomyCategory.OTHER;
        public List<AnatomicalModel> Models {get; set;} = new();
        public Visualization? Visualization {get; set;} = null;
    }
}