using FluentValidation;
using AnatomyExplorer.Metamodel.Source;

namespace AnatomyExplorer.Validation.Validators
{
    public sealed class AnatomicalStructureValidator
        : AbstractValidator<AnatomicalStructure>
    {
        public AnatomicalStructureValidator()
        {
            // 1. Identifiant obligatoire.
            RuleFor(s => s.Id)
                .Must(id => !string.IsNullOrWhiteSpace(id))
                .WithMessage("L'identifiant de la structure est obligatoire.")
                .WithErrorCode("VAL-STR-001");

            // 2. Nom obligatoire.
            RuleFor(s => s.Name)
                .Must(name => !string.IsNullOrWhiteSpace(name))
                .WithMessage("Le nom de la structure est obligatoire.")
                .WithErrorCode("VAL-STR-002");

            // 3. Catégorie obligatoirement définie dans l'énumération.
            RuleFor(s => s.Category)
                .IsInEnum()
                .WithMessage("La catégorie de la structure est invalide.")
                .WithErrorCode("VAL-STR-003");

            // 4. Vérification des informations de visualisation.
            When(s => s.Visualization != null, () =>
            {
                // La couleur est facultative.
                // Si elle est renseignée, elle doit respecter #RRGGBB.
                RuleFor(s => s.Visualization!.Color)
                    .Must(color =>
                        string.IsNullOrWhiteSpace(color)
                        || System.Text.RegularExpressions.Regex
                            .IsMatch(color, "^#[0-9A-Fa-f]{6}$"))
                    .WithMessage("La couleur doit respecter le format #RRGGBB.")
                    .WithErrorCode("VAL-VIS-001")
                    .WithSeverity(Severity.Warning);

                // L'échelle doit être strictement positive.
                RuleFor(s => s.Visualization!.Scale)
                    .GreaterThan(0)
                    .WithMessage("L'échelle de visualisation doit être supérieure à zéro.")
                    .WithErrorCode("VAL-VIS-002")
                    .WithSeverity(Severity.Warning);
            });

            // 5. Vérification du chemin des fichiers des modèles 3D.
            RuleForEach(s => s.Models)
                .ChildRules(model =>
                {
                    model.RuleFor(m => m.FilePath)
                        .Must(path => !string.IsNullOrWhiteSpace(path))
                        .WithMessage("Le chemin du fichier du modèle est obligatoire.")
                        .WithErrorCode("VAL-MOD-001")
                        .WithSeverity(Severity.Warning);
                });
        }
    }
}