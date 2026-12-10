using System.Text;

using EntityFrameworkCore.Generator.Extensions;
using EntityFrameworkCore.Generator.Options;
using EntityFrameworkCore.Generator.Parsing;

namespace EntityFrameworkCore.Generator.Templates;

public abstract class CodeTemplateBase
{

    protected CodeTemplateBase(GeneratorOptions options)
    {
        Options = options;
        CodeBuilder = new IndentedStringBuilder();
        RegionReplace = new RegionReplace();
    }

    public GeneratorOptions Options { get; }

    protected RegionReplace RegionReplace { get; }

    protected IndentedStringBuilder CodeBuilder { get; }

    public virtual void WriteCode(string path)
    {
        var fullPath = Path.GetFullPath(path);
        var directory = Path.GetDirectoryName(fullPath);

        if (directory.HasValue() && !Directory.Exists(directory))
            Directory.CreateDirectory(directory);

        var output = WriteCode();

        if (File.Exists(fullPath))
            RegionReplace.MergeFile(fullPath, output);
        else
            File.WriteAllText(fullPath, output);
    }

    public abstract string WriteCode();

    /// <summary>
    /// Writes the using directives, <c>System</c> namespaces first, then the others, each group sorted.
    /// Namespaces already in scope of <paramref name="currentNamespace"/>, the namespace itself or one of its parents, are skipped.
    /// </summary>
    /// <param name="currentNamespace">The namespace of the generated class.</param>
    /// <param name="namespaces">The namespaces to import.</param>
    protected void GenerateUsings(string? currentNamespace, IEnumerable<string?> namespaces)
    {
        var imports = namespaces
            .Where(n => n.HasValue() && !IsNamespaceInScope(currentNamespace, n))
            .Select(n => n!)
            .Distinct(StringComparer.Ordinal)
            .ToList();

        var systemImports = imports
            .Where(n => n == "System" || n.StartsWith("System.", StringComparison.Ordinal))
            .Order(StringComparer.Ordinal)
            .ToList();

        var otherImports = imports
            .Except(systemImports, StringComparer.Ordinal)
            .Order(StringComparer.Ordinal)
            .ToList();

        foreach (var group in new[] { systemImports, otherImports })
        {
            if (group.Count == 0)
                continue;

            foreach (var import in group)
                CodeBuilder.AppendLine($"using {import};");

            CodeBuilder.AppendLine();
        }
    }

    /// <summary>
    /// Determines whether types in <paramref name="import"/> are visible in <paramref name="currentNamespace"/> without a using directive.
    /// </summary>
    protected static bool IsNamespaceInScope(string? currentNamespace, string? import)
    {
        if (currentNamespace.IsNullOrEmpty() || import.IsNullOrEmpty())
            return false;

        return string.Equals(currentNamespace, import, StringComparison.Ordinal)
            || currentNamespace.StartsWith(import + ".", StringComparison.Ordinal);
    }

    protected static string? ToXmlText(string? value)
    {
        if (value.IsNullOrEmpty())
            return value;

        return value
            .Replace("&", "&amp;")
            .Replace("<", "&lt;")
            .Replace(">", "&gt;");
    }
}
