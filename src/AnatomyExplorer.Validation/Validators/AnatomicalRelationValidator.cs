using System;
using System.Collections.Generic;
using FluentValidation;
using FluentValidation.Results;
using AnatomyExplorer.Metamodel.Source;

namespace AnatomyExplorer.Validation.Validators
{
    public sealed class AnatomicalRelationValidator
        : AbstractValidator<AnatomicalRelation>
    {
        private readonly Dictionary<string, AnatomicalStructure> _structuresById;

        public AnatomicalRelationValidator(AnatomyPlatform platform)
        {
            ArgumentNullException.ThrowIfNull(platform);

            // 1. Construire l'index des structures.
            _structuresById =
                new Dictionary<string, AnatomicalStructure>(
                    StringComparer.Ordinal);

            foreach (var structure in platform.AllStructures())
            {
                if (structure == null ||
                    string.IsNullOrWhiteSpace(structure.Id))
                {
                    continue;
                }

                // TryAdd conserve la première occurrence.
                _structuresById.TryAdd(structure.Id, structure);
            }

            // 2. Identifiant obligatoire.
            RuleFor(r => r.Id)
                .Must(id => !string.IsNullOrWhiteSpace(id))
                .WithMessage("L'identifiant de la relation est obligatoire.")
                .WithErrorCode("VAL-REL-001");

            // 3. Type de relation valide.
            RuleFor(r => r.RelationType)
                .IsInEnum()
                .WithMessage("Le type de relation est invalide.")
                .WithErrorCode("VAL-REL-002");

            // 4. Validation de la source.
            RuleFor(r => r.SourceId)
                .Custom((sourceId, ctx) =>
                {
                    var relation = ctx.InstanceToValidate;

                    if (string.IsNullOrWhiteSpace(sourceId))
                    {
                        AddReferenceFailure(
                            ctx,
                            "SourceId non renseigné.",
                            "VAL-REL-003");

                        return;
                    }

                    if (!_structuresById.TryGetValue(
                            sourceId, out var indexedSource))
                    {
                        AddReferenceFailure(
                            ctx,
                            "SourceId ne désigne aucune structure.",
                            "VAL-REL-003");

                        return;
                    }

                    if (relation.Source == null ||
                        !ReferenceEquals(relation.Source, indexedSource))
                    {
                        AddReferenceFailure(
                            ctx,
                            "Référence source non résolue ou incorrecte : ResolveReferences non appelé.",
                            "VAL-REL-003");
                    }
                });

            // 5. Validation de la cible.
            RuleFor(r => r.TargetId)
                .Custom((targetId, ctx) =>
                {
                    var relation = ctx.InstanceToValidate;

                    if (string.IsNullOrWhiteSpace(targetId))
                    {
                        AddReferenceFailure(
                            ctx,
                            "TargetId non renseigné.",
                            "VAL-REL-004");

                        return;
                    }

                    if (!_structuresById.TryGetValue(
                            targetId, out var indexedTarget))
                    {
                        AddReferenceFailure(
                            ctx,
                            "TargetId ne désigne aucune structure.",
                            "VAL-REL-004");

                        return;
                    }

                    if (relation.Target == null ||
                        !ReferenceEquals(relation.Target, indexedTarget))
                    {
                        AddReferenceFailure(
                            ctx,
                            "Référence cible non résolue ou incorrecte : ResolveReferences non appelé.",
                            "VAL-REL-004");
                    }
                });

            // 6. Interdire les relations réflexives.
            RuleFor(r => r)
                .Custom((relation, ctx) =>
                {
                    if (!string.IsNullOrWhiteSpace(relation.SourceId) &&
                        !string.IsNullOrWhiteSpace(relation.TargetId) &&
                        string.Equals(
                            relation.SourceId,
                            relation.TargetId,
                            StringComparison.Ordinal))
                    {
                        ctx.AddFailure(new ValidationFailure(
                            nameof(AnatomicalRelation.TargetId),
                            "Une relation ne peut pas relier une structure à elle-même.")
                        {
                            ErrorCode = "VAL-REL-005"
                        });
                    }
                });
        }

        private static void AddReferenceFailure(
            ValidationContext<AnatomicalRelation> ctx,
            string message,
            string errorCode)
        {
            ctx.AddFailure(new ValidationFailure(
                ctx.PropertyPath,
                message)
            {
                ErrorCode = errorCode
            });
        }
    }
}