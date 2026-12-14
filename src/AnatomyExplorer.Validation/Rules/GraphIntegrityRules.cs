using System;
using System.Collections.Generic;
using System.Linq;
using AnatomyExplorer.Metamodel.Source;

namespace AnatomyExplorer.Validation.Rules
{
    public static class GraphIntegrityRules
    {
        /// <summary>
        /// Recherche les identifiants présents au moins deux fois.
        /// Ignore les valeurs nulles, vides ou composées d'espaces.
        /// </summary>
        public static IEnumerable<string> FindDuplicateIds(
            IEnumerable<string?> ids)
        {
            ArgumentNullException.ThrowIfNull(ids);

            return ids
                .Where(id => !string.IsNullOrWhiteSpace(id))
                .GroupBy(id => id!, StringComparer.Ordinal)
                .Where(group => group.Count() >= 2)
                .Select(group => group.Key);
        }

        /// <summary>
        /// Recherche les structures appartenant à plusieurs systèmes distincts.
        /// </summary>
        public static IEnumerable<(string StructureId,
            IReadOnlyList<string> SystemIds)>
            FindStructuresInSeveralSystems(AnatomyPlatform platform)
        {
            ArgumentNullException.ThrowIfNull(platform);

            return platform.Systems
                .Where(system => system != null)
                .SelectMany(system =>
                    (system.Structures ?? new List<AnatomicalStructure>())
                    .Where(structure =>
                        structure != null &&
                        !string.IsNullOrWhiteSpace(structure.Id))
                    .Select(structure => new
                    {
                        StructureId = structure.Id!,
                        SystemId = system.Id
                    }))
                .GroupBy(
                    item => item.StructureId,
                    StringComparer.Ordinal)
                .Select(group => new
                {
                    StructureId = group.Key,

                    SystemIds = group
                        .Select(item => item.SystemId)
                        .Distinct(StringComparer.Ordinal)
                        .ToList()
                })
                .Where(item => item.SystemIds.Count >= 2)
                .Select(item => (
                    StructureId: item.StructureId,
                    SystemIds: (IReadOnlyList<string>)item.SystemIds));
        }
    }
}