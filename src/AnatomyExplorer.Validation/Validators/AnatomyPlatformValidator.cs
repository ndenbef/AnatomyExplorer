using AnatomyExplorer.Metamodel.Source;
using AnatomyExplorer.Validation.Diagnostics;
using AnatomyExplorer.Validation.Rules;
using FluentValidation;
using FluentValidation.Results;

namespace AnatomyExplorer.Validation.Validators;

public sealed class AnatomyPlatformValidator : AbstractValidator<AnatomyPlatform>
{
    public AnatomyPlatformValidator()
    {
        // 1. Propriétés obligatoires de la plateforme (VAL-PLT-001 et VAL-PLT-002)
        RuleFor(p => p.Name)
            .NotEmpty()
            .WithErrorCode("VAL-PLT-001")
            .WithMessage(p => $"La plateforme (version '{p.Version}') doit définir un nom non vide.")
            .WithState(_ => new ElementRef(ElementKinds.Platform, null));

        RuleFor(p => p.Version)
            .NotEmpty()
            .WithErrorCode("VAL-PLT-002")
            .WithMessage(p => $"La plateforme '{p.Name}' doit définir une version non vide.")
            .WithState(_ => new ElementRef(ElementKinds.Platform, null));

        // 2. Systèmes : non nuls puis délégation à BodySystemValidator
        RuleForEach(p => p.Systems)
            .NotNull()
            .WithErrorCode("VAL-SYS-003")
            .WithMessage("Un élément de la collection Systems de la plateforme est nul.")
            .WithState(_ => new ElementRef(ElementKinds.Platform, null))
            .SetValidator(new BodySystemValidator());

        // 3. Relations : non nulles puis délégation à AnatomicalRelationValidator avec la plateforme racine
        RuleForEach(p => p.Relations)
            .NotNull()
            .WithErrorCode("VAL-SYS-003")
            .WithMessage("Un élément de la collection Relations de la plateforme est nul.")
            .WithState(_ => new ElementRef(ElementKinds.Platform, null))
            .Custom((relation, context) =>
            {
                if (relation is null)
                {
                    return;
                }

                var relationValidator = new AnatomicalRelationValidator(context.InstanceToValidate);
                var result = relationValidator.Validate(relation);

                foreach (var failure in result.Errors)
                {
                    context.AddFailure(failure);
                }
            });

        // 4 & 5. Règles globales d'unicité d'ID et d'appartenance multi-systèmes
        RuleFor(p => p)
            .Custom((platform, context) =>
            {
                if (platform is null)
                {
                    return;
                }

                // 4a. Doublons d'Id sur les systèmes (VAL-ID-001)
                var systemIds = platform.Systems
                    .Where(s => s is not null && !string.IsNullOrWhiteSpace(s.Id))
                    .Select(s => s.Id!);

                foreach (var duplicateSystemId in GraphIntegrityRules.FindDuplicateIds(systemIds))
                {
                    context.AddFailure(CreateFailure(
                        propertyName: nameof(AnatomyPlatform.Systems),
                        errorCode: "VAL-ID-001",
                        message: $"Identifiant de système en double : '{duplicateSystemId}'.",
                        elementRef: new ElementRef(ElementKinds.System, duplicateSystemId)));
                }

                // 4b. Doublons d'Id sur toutes les structures via AllStructures() (VAL-ID-002)
                var structureIds = platform.AllStructures()
                    .Where(st => st is not null && !string.IsNullOrWhiteSpace(st.Id))
                    .Select(st => st.Id!);

                foreach (var duplicateStructureId in GraphIntegrityRules.FindDuplicateIds(structureIds))
                {
                    context.AddFailure(CreateFailure(
                        propertyName: nameof(AnatomyPlatform.Systems),
                        errorCode: "VAL-ID-002",
                        message: $"Identifiant de structure en double : '{duplicateStructureId}'.",
                        elementRef: new ElementRef(ElementKinds.Structure, duplicateStructureId)));
                }

                // 4c. Doublons d'Id sur les relations (VAL-ID-003)
                var relationIds = platform.Relations
                    .Where(r => r is not null && !string.IsNullOrWhiteSpace(r.Id))
                    .Select(r => r.Id!);

                foreach (var duplicateRelationId in GraphIntegrityRules.FindDuplicateIds(relationIds))
                {
                    context.AddFailure(CreateFailure(
                        propertyName: nameof(AnatomyPlatform.Relations),
                        errorCode: "VAL-ID-003",
                        message: $"Identifiant de relation en double : '{duplicateRelationId}'.",
                        elementRef: new ElementRef(ElementKinds.Relation, duplicateRelationId)));
                }

                // 5. Structures présentes dans plusieurs systèmes (VAL-STR-005)
                foreach (var conflict in GraphIntegrityRules.FindStructuresInSeveralSystems(platform))
                {
                    context.AddFailure(CreateFailure(
                        propertyName: nameof(AnatomyPlatform.Systems),
                        errorCode: "VAL-STR-005",
                        message: $"La structure '{conflict.StructureId}' appartient à plusieurs systèmes.",
                        elementRef: new ElementRef(ElementKinds.Structure, conflict.StructureId)));
                }
            });
    }

    private static ValidationFailure CreateFailure(
        string propertyName,
        string errorCode,
        string message,
        ElementRef elementRef) =>
        new(propertyName, message)
        {
            ErrorCode = errorCode,
            CustomState = elementRef
        };
}