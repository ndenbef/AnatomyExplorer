using AnatomyExplorer.Metamodel.Source;
using AnatomyExplorer.Validation.Validators;
using AnatomyExplorer.Validation.Diagnostics;

namespace AnatomyExplorer.Validation.Services
{
    public interface IAnatomyModelValidator
    {
        public ValidationReport Validate(AnatomyPlatform platform);
    }
}