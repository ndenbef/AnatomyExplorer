using System.Runtime;
using System.Collections.Generic;
using System.Linq;
using AnatomyExplorer.Metamodel.Source;

namespace AnatomyExplorer.Metamodel.Source
{
    public class AnatomyPlatform
    {
        public string Name {get; set;} = string.Empty;
        public string Version {get; set;} = string.Empty;
        public string? Description {get; set;} = null;
        public List<BodySystem> Systems {get; set;} = new();
        public List<AnatomicalRelation> Relations {get; set;} = new();

        public IEnumerable<AnatomicalStructure> AllStructures()
        {
            return Systems
            .Where(system => system != null)
            .SelectMany(system => system.Structures ?? new List<AnatomicalStructure>())
            .Where(structure => structure != null);
        }

        public AnatomicalStructure? FindStructureById(string? id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return null;
            }
            else
            {
                return AllStructures()
                .FirstOrDefault(structure => string.Equals(structure.Id, id, StringComparison.Ordinal));
            }
        }

        public void ResolveReferences()
        {
            var structuresById = new Dictionary<string, AnatomicalStructure>(StringComparer.Ordinal);

            foreach(var structure in AllStructures())
            {
                if(structure == null || string.IsNullOrEmpty(structure.Id))
                {
                    continue;
                }
                structuresById.TryAdd(structure.Id, structure);
            }
            foreach(var relation in Relations)
            {
                if(relation == null)
                {
                    continue;
                }
                relation.Source = null;

                if (!string.IsNullOrEmpty(relation.SourceId))
                {
                    structuresById.TryGetValue(
                        relation.SourceId,
                        out var source
                    );

                    relation.Source = source;
                }
                
                relation.Target = null;

                if (!string.IsNullOrEmpty(relation.TargetId))
                {
                    structuresById.TryGetValue(
                        relation.TargetId,
                        out var target
                    );

                    relation.Target = target;
                }
            }
        }
    }
}