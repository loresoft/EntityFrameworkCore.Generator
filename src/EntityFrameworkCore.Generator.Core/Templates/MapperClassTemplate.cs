using EntityFrameworkCore.Generator.Extensions;
using EntityFrameworkCore.Generator.Metadata.Generation;
using EntityFrameworkCore.Generator.Options;

namespace EntityFrameworkCore.Generator.Templates;

public class MapperClassTemplate : CodeTemplateBase
{
    private readonly Mapper _mapper;

    public MapperClassTemplate(Mapper mapper, GeneratorOptions options) : base(options)
    {
        _mapper = mapper;
    }

    public override string WriteCode()
    {
        CodeBuilder.Clear();

        if (Options.Model.Mapper.Header.HasValue())
            CodeBuilder.AppendLine(Options.Model.Mapper.Header).AppendLine();

        var sourceType = GetSourceType();
        var destinationType = GetDestinationType();

        GenerateUsings(
            _mapper.MapperNamespace,
            [
                "System",
                "System.Diagnostics.CodeAnalysis",
                "System.Linq",
                "System.Linq.Expressions",
                Options.Model.Mapper.InterfaceNamespace,
                sourceType.Import,
                destinationType.Import,
                .. Options.Model.Mapper.Attributes.GetDefaultNamespaces()
            ]);

        // the IMapper contract uses nullable annotations
        if (!Options.Project.Nullable)
        {
            CodeBuilder.AppendLine("#nullable enable");
            CodeBuilder.AppendLine();
        }

        CodeBuilder.Append($"namespace {_mapper.MapperNamespace}");

        if (Options.Project.FileScopedNamespace)
        {
            CodeBuilder.AppendLine(";");
            CodeBuilder.AppendLine();
            GenerateClass(sourceType.Name, destinationType.Name);
        }
        else
        {
            CodeBuilder.AppendLine();
            CodeBuilder.AppendLine("{");

            using (CodeBuilder.Indent())
                GenerateClass(sourceType.Name, destinationType.Name);

            CodeBuilder.AppendLine("}");
        }

        return CodeBuilder.ToString();
    }

    private void GenerateClass(string sourceType, string destinationType)
    {
        var mapperClass = _mapper.MapperClass.ToSafeName();

        if (Options.Model.Mapper.Document)
            GenerateClassDocumentation();

        if (Options.Model.Mapper.Attributes.HasValue())
            CodeBuilder.AppendLine(Options.Model.Mapper.Attributes);

        CodeBuilder.AppendLine($"internal sealed class {mapperClass}");

        using (CodeBuilder.Indent())
            CodeBuilder.AppendLine($": {MapperInterfaceTemplate.InterfaceName}<{sourceType}, {destinationType}>");

        CodeBuilder.AppendLine("{");

        using (CodeBuilder.Indent())
        {
            GenerateProjection(sourceType, destinationType);
            CodeBuilder.AppendLine();

            GenerateMapNew(sourceType, destinationType);
            CodeBuilder.AppendLine();

            GenerateMapExisting(sourceType, destinationType);
            CodeBuilder.AppendLine();

            GenerateProjectTo(sourceType, destinationType);
        }

        CodeBuilder.AppendLine("}");
    }

    private void GenerateMapNew(string sourceType, string destinationType)
    {
        if (Options.Model.Mapper.Document)
            CodeBuilder.AppendLine("/// <inheritdoc />");

        CodeBuilder.AppendLine("[return: NotNullIfNotNull(nameof(source))]");
        CodeBuilder.AppendLine($"public {destinationType}? Map({sourceType}? source)");
        CodeBuilder.AppendLine("{");

        using (CodeBuilder.Indent())
        {
            CodeBuilder.AppendLine("if (source is null)");
            using (CodeBuilder.Indent())
                CodeBuilder.AppendLine("return default;");

            CodeBuilder.AppendLine();
            CodeBuilder.AppendLine($"var destination = new {destinationType}();");
            CodeBuilder.AppendLine("Map(source, destination);");
            CodeBuilder.AppendLine();
            CodeBuilder.AppendLine("return destination;");
        }

        CodeBuilder.AppendLine("}");
    }

    private void GenerateMapExisting(string sourceType, string destinationType)
    {
        if (Options.Model.Mapper.Document)
            CodeBuilder.AppendLine("/// <inheritdoc />");

        CodeBuilder.AppendLine($"public void Map({sourceType} source, {destinationType} destination)");
        CodeBuilder.AppendLine("{");

        using (CodeBuilder.Indent())
        {
            CodeBuilder.AppendLine("ArgumentNullException.ThrowIfNull(source);");
            CodeBuilder.AppendLine("ArgumentNullException.ThrowIfNull(destination);");
            CodeBuilder.AppendLine();

            CodeBuilder.AppendLine("#region Generated Mappings");
            foreach (var (source, destination) in _mapper.GetPropertyMaps())
                CodeBuilder.AppendLine($"destination.{destination.PropertyName.ToSafeName()} = source.{source.PropertyName.ToSafeName()};");
            CodeBuilder.AppendLine("#endregion");
            CodeBuilder.AppendLine();
            CodeBuilder.AppendLine("// add custom mappings below, outside the generated region, so they are kept on regeneration");

            if (IsSourceEntity())
            {
                CodeBuilder.AppendLine("// e.g. denormalize a related entity, the navigation property must be loaded with Include");
                CodeBuilder.AppendLine("// destination.PriorityName = source.Priority?.Name;");
            }
            else
            {
                CodeBuilder.AppendLine("// e.g. destination.Id = source.Id;");
            }
        }

        CodeBuilder.AppendLine("}");
    }

    // built once and reused, an inline lambda would rebuild the expression tree on every ProjectTo call
    private void GenerateProjection(string sourceType, string destinationType)
    {
        if (Options.Model.Mapper.Document)
        {
            CodeBuilder.AppendLine("/// <summary>");
            CodeBuilder.AppendLine("/// The projection expression used by <see cref=\"ProjectTo\"/>.");
            CodeBuilder.AppendLine("/// </summary>");
        }

        CodeBuilder.AppendLine($"private static readonly Expression<Func<{sourceType}, {destinationType}>> Projection = src => new {destinationType}");
        CodeBuilder.AppendLine("{");

        using (CodeBuilder.Indent())
        {
            CodeBuilder.AppendLine("#region Generated Projections");
            foreach (var (source, destination) in _mapper.GetPropertyMaps())
                CodeBuilder.AppendLine($"{destination.PropertyName.ToSafeName()} = src.{source.PropertyName.ToSafeName()},");
            CodeBuilder.AppendLine("#endregion");
            CodeBuilder.AppendLine();
            CodeBuilder.AppendLine("// add custom projections below, outside the generated region, so they are kept on regeneration");
            CodeBuilder.AppendLine("// keep them in sync with Map, and use only expressions the database provider can translate");

            if (IsSourceEntity())
            {
                CodeBuilder.AppendLine("// e.g. denormalize a related entity, translated to a join so no Include is needed");
                CodeBuilder.AppendLine("// PriorityName = src.Priority.Name,");
            }
            else
            {
                CodeBuilder.AppendLine("// e.g. Id = src.Id,");
            }
        }

        CodeBuilder.AppendLine("};");
    }

    private void GenerateProjectTo(string sourceType, string destinationType)
    {
        if (Options.Model.Mapper.Document)
            CodeBuilder.AppendLine("/// <inheritdoc />");

        CodeBuilder.AppendLine($"public IQueryable<{destinationType}> ProjectTo(IQueryable<{sourceType}> source)");
        CodeBuilder.AppendLine("{");

        using (CodeBuilder.Indent())
        {
            CodeBuilder.AppendLine("ArgumentNullException.ThrowIfNull(source);");
            CodeBuilder.AppendLine();
            CodeBuilder.AppendLine("return source.Select(Projection);");
        }

        CodeBuilder.AppendLine("}");
    }

    // only an entity source has navigation properties to denormalize from
    private bool IsSourceEntity()
    {
        return _mapper.MapperType == MapperType.Entity
            && IsEntity(_mapper.SourceNamespace, _mapper.SourceClass);
    }

    private void GenerateClassDocumentation()
    {
        var sourceFullName = $"{_mapper.SourceNamespace}.{_mapper.SourceClass.ToSafeName()}";
        var destinationFullName = $"{_mapper.DestinationNamespace}.{_mapper.DestinationClass.ToSafeName()}";

        CodeBuilder.AppendLine("/// <summary>");
        CodeBuilder.AppendLine($"/// Maps <see cref=\"{sourceFullName}\" /> instances to <see cref=\"{destinationFullName}\" /> instances.");
        CodeBuilder.AppendLine("/// </summary>");
    }

    private MapperTypeName GetSourceType()
        => GetTypeName(_mapper.SourceNamespace, _mapper.SourceClass);

    private MapperTypeName GetDestinationType()
        => GetTypeName(_mapper.DestinationNamespace, _mapper.DestinationClass);

    private MapperTypeName GetTypeName(string @namespace, string className)
    {
        var safeName = className.ToSafeName();

        if (@namespace.IsNullOrEmpty())
            return new MapperTypeName(safeName, null);

        // the source and destination classes can share a name when they are in different namespaces
        if (string.Equals(_mapper.SourceClass.ToSafeName(), _mapper.DestinationClass.ToSafeName(), StringComparison.Ordinal))
            return new MapperTypeName($"global::{@namespace}.{safeName}", null);

        // entities use the full name, like the DbContext, so an entity named Task doesn't conflict with System.Threading.Tasks.Task
        if (IsEntity(@namespace, className))
            return new MapperTypeName($"{@namespace}.{safeName}", null);

        return new MapperTypeName(safeName, @namespace);
    }

    private bool IsEntity(string @namespace, string className)
    {
        return string.Equals(className, _mapper.Entity?.EntityClass, StringComparison.Ordinal)
            && string.Equals(@namespace, _mapper.Entity?.EntityNamespace, StringComparison.Ordinal);
    }

    // the type name to write, and the namespace to import for it, if any
    private readonly record struct MapperTypeName(string Name, string? Import);
}
