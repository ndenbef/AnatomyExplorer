
using System.Text.Json.Serialization;
using AnatomyExplorer.Metamodel.Source;

namespace AnatomyExplorer.Metamodel.Source
{
    public class AnatomicalRelation
    {
        public string Id {get; set;} = string.Empty;
        public string? Description {get; set;} = null;
        public RelationType RelationType {get; set;} = 0;
        public string SourceId {get; set;} = string.Empty;
        public string TargetId {get; set;} = string.Empty;
        [JsonIgnore]
        public AnatomicalStructure? Source {get; set;} = null;
        [JsonIgnore]
        public AnatomicalStructure? Target {get; set;} = null;
    }
}