using FluentValidation;
using FluentValidation.Results;
using AnatomyExplorer.Metamodel.Source;
using AnatomyExplorer.Validation.Diagnostics;

namespace AnatomyExplorer.Validation.Validators
{
    public sealed class BodySystemValidator : AbstractValidator<BodySystem>
    {
        public BodySystemValidator()
        {
            RuleFor(s => s.Id)
                .NotEmpty()
                .WithErrorCode("VAL-SYS-001")
                .WithMessage(s => $"Le système doit définir un identifiant non vide (nom : '{s.Name}').")
                .WithState(s => new ElementRef(ElementKinds.System, s.Id));

            // 2. Validation du nom du système.
            RuleFor(s => s.Name)
                .NotEmpty()
                .WithErrorCode("VAL-SYS-002")
                .WithState(s => new ElementRef(ElementKinds.System, s.Id));

            // 3. Vérifier que chaque structure n'est pas nulle.
            RuleForEach(s => s.Structures)
                .NotNull()
                .WithErrorCode("VAL-SYS-003");

            // 4. Valider chaque structure avec son propre validateur.
            RuleForEach(s => s.Structures)
                .SetValidator(new AnatomicalStructureValidator());

            // 5. Vérifier que le système parent possède un identifiant.
            RuleForEach(s => s.Structures)
                .Custom((st, ctx) =>
                {
                    if (string.IsNullOrWhiteSpace(ctx.InstanceToValidate.Id))
                    {
                        if (st == null)
                            return;

                        ctx.AddFailure(new ValidationFailure(
                            ctx.PropertyPath,
                            "La structure appartient à un système sans identifiant.")
                        {
                            ErrorCode = "VAL-STR-004",
                            CustomState = new ElementRef(
                                ElementKinds.Structure,
                                st.Id)
                        });
                    }
                });
        }

    }
}