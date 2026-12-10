using EntityFrameworkCore.Generator.Extensions;
using EntityFrameworkCore.Generator.Options;

namespace EntityFrameworkCore.Generator.Templates;

/// <summary>
/// Writes the <c>IMapper&lt;TSource, TDestination&gt;</c> interface implemented by the generated mappers.
/// </summary>
public class MapperInterfaceTemplate : CodeTemplateBase
{
    /// <summary>
    /// The name of the generated mapper interface.
    /// </summary>
    public const string InterfaceName = "IMapper";

    public MapperInterfaceTemplate(GeneratorOptions options) : base(options)
    {
    }

    public override string WriteCode()
    {
        CodeBuilder.Clear();

        if (Options.Model.Mapper.Header.HasValue())
            CodeBuilder.AppendLine(Options.Model.Mapper.Header).AppendLine();

        CodeBuilder.AppendLine("using System.Diagnostics.CodeAnalysis;");
        CodeBuilder.AppendLine("using System.Linq;");
        CodeBuilder.AppendLine();

        if (!Options.Project.Nullable)
        {
            CodeBuilder.AppendLine("#nullable enable");
            CodeBuilder.AppendLine();
        }

        CodeBuilder.Append($"namespace {Options.Model.Mapper.InterfaceNamespace}");

        if (Options.Project.FileScopedNamespace)
        {
            CodeBuilder.AppendLine(";");
            CodeBuilder.AppendLine();
            GenerateInterface();
        }
        else
        {
            CodeBuilder.AppendLine();
            CodeBuilder.AppendLine("{");

            using (CodeBuilder.Indent())
                GenerateInterface();

            CodeBuilder.AppendLine("}");
        }

        return CodeBuilder.ToString();
    }

    private void GenerateInterface()
    {
        CodeBuilder.AppendLine("/// <summary>");
        CodeBuilder.AppendLine("/// Defines the mapping contract from <typeparamref name=\"TSource\"/> to <typeparamref name=\"TDestination\"/>.");
        CodeBuilder.AppendLine("/// </summary>");
        CodeBuilder.AppendLine("/// <typeparam name=\"TSource\">The source type to map from.</typeparam>");
        CodeBuilder.AppendLine("/// <typeparam name=\"TDestination\">The destination type to map to.</typeparam>");
        CodeBuilder.AppendLine($"public interface {InterfaceName}<in TSource, TDestination>");
        CodeBuilder.AppendLine("{");

        using (CodeBuilder.Indent())
        {
            CodeBuilder.AppendLine("/// <summary>");
            CodeBuilder.AppendLine("/// Execute a mapping from the source object to a new destination object.");
            CodeBuilder.AppendLine("/// </summary>");
            CodeBuilder.AppendLine("/// <param name=\"source\">The source object to map from.</param>");
            CodeBuilder.AppendLine("/// <returns>A new instance of <typeparamref name=\"TDestination\"/> mapped from <paramref name=\"source\"/>.</returns>");
            CodeBuilder.AppendLine("[return: NotNullIfNotNull(nameof(source))]");
            CodeBuilder.AppendLine("TDestination? Map(TSource? source);");
            CodeBuilder.AppendLine();

            CodeBuilder.AppendLine("/// <summary>");
            CodeBuilder.AppendLine("/// Execute a mapping from the source object to an existing destination object.");
            CodeBuilder.AppendLine("/// </summary>");
            CodeBuilder.AppendLine("/// <param name=\"source\">The source object to map from.</param>");
            CodeBuilder.AppendLine("/// <param name=\"destination\">The existing destination object to map into.</param>");
            CodeBuilder.AppendLine("void Map(TSource source, TDestination destination);");
            CodeBuilder.AppendLine();

            CodeBuilder.AppendLine("/// <summary>");
            CodeBuilder.AppendLine("/// Project from a source queryable to the destination queryable using the provided mapping.");
            CodeBuilder.AppendLine("/// </summary>");
            CodeBuilder.AppendLine("/// <param name=\"source\">The source queryable to project from.</param>");
            CodeBuilder.AppendLine("/// <returns>A queryable of <typeparamref name=\"TDestination\"/> projected from <paramref name=\"source\"/>.</returns>");
            CodeBuilder.AppendLine("IQueryable<TDestination> ProjectTo(IQueryable<TSource> source);");
        }

        CodeBuilder.AppendLine("}");
    }
}
