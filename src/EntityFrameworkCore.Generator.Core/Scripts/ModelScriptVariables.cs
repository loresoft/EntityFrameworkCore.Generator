using EntityFrameworkCore.Generator.Metadata.Generation;
using EntityFrameworkCore.Generator.Options;

namespace EntityFrameworkCore.Generator.Scripts;

public class ModelScriptVariables : ScriptVariablesBase
{
    public ModelScriptVariables(Model model, GeneratorOptions generatorOptions, TemplateOptions templateOptions)
        : base(generatorOptions, templateOptions)
    {
        Model = model ?? throw new ArgumentNullException(nameof(model));
    }

    public Model Model { get; }

    /// <summary>
    /// Gets the read, create or update model options for the current <see cref="Model"/>.
    /// </summary>
    public ModelOptionsBase ModelOptions => GeneratorOptions.Model.GetOptions(Model.ModelType);
}
