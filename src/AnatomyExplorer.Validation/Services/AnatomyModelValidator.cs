using System;
using System.Linq;
using FluentValidation.Results;
using AnatomyExplorer.Metamodel.Source;
using AnatomyExplorer.Validation.Diagnostics;
using AnatomyExplorer.Validation.Validators;

namespace AnatomyExplorer.Validation.Services
{
    public sealed class AnatomyModelValidator : IAnatomyModelValidator
    {
        public ValidationReport Validate(AnatomyPlatform platform)
        {
            ArgumentNullException.ThrowIfNull(platform);

            // 1. Instancier le validateur global.
            var validator = new AnatomyPlatformValidator();

            // 2. Exécuter la validation.
            var result = validator.Validate(platform);

            // 3. Convertir les échecs en diagnostics.
            var diagnostics = result.Errors
                .Select(ToDiagnostic)

                // 4. Trier les diagnostics de manière déterministe.
                .OrderBy(d => d.Severity == Severity.Error ? 0 :
                              d.Severity == Severity.Warning ? 1 : 2)
                .ThenBy(d => d.Code, StringComparer.Ordinal)
                .ThenBy(d => d.ElementId, StringComparer.Ordinal)
                .ToList();

            // 5. Construire le rapport final.
            return new ValidationReport(diagnostics);
        }

        private static ValidationDiagnostic ToDiagnostic(
            ValidationFailure failure)
        {
            var elementRef = failure.CustomState as ElementRef;

            return new ValidationDiagnostic(
                Code: failure.ErrorCode,
                Severity: failure.Severity switch
                {
                    FluentValidation.Severity.Error => Severity.Error,
                    FluentValidation.Severity.Warning => Severity.Warning,
                    _ => Severity.Warning
                },
                Message: failure.ErrorMessage,
                ElementKind: elementRef?.Kind ?? ElementKinds.Platform,
                ElementId: elementRef?.Id
            );
        }
    }
}