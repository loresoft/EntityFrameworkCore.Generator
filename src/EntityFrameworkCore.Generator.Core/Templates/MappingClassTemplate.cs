using System.Data;
using System.Globalization;

using EntityFrameworkCore.Generator.Extensions;
using EntityFrameworkCore.Generator.Metadata.Generation;
using EntityFrameworkCore.Generator.Options;

namespace EntityFrameworkCore.Generator.Templates;

public class MappingClassTemplate : CodeTemplateBase
{
    private readonly Entity _entity;

    public MappingClassTemplate(Entity entity, GeneratorOptions options) : base(options)
    {
        _entity = entity;
    }


    public override string WriteCode()
    {
        CodeBuilder.Clear();

        if (Options.Data.Mapping.Header.HasValue())
            CodeBuilder.AppendLine(Options.Data.Mapping.Header).AppendLine();

        GenerateUsings(
            _entity.MappingNamespace,
            [
                "Microsoft.EntityFrameworkCore",
                "Microsoft.EntityFrameworkCore.Metadata.Builders"
            ]);

        CodeBuilder.Append($"namespace {_entity.MappingNamespace}");

        if (Options.Project.FileScopedNamespace)
        {
            CodeBuilder.AppendLine(";");
            CodeBuilder.AppendLine();
            GenerateClass();
        }
        else
        {
            CodeBuilder.AppendLine();
            CodeBuilder.AppendLine("{");

            using (CodeBuilder.Indent())
            {
                GenerateClass();
            }

            CodeBuilder.AppendLine("}");
        }

        return CodeBuilder.ToString();
    }


    private void GenerateClass()
    {
        var mappingClass = _entity.MappingClass.ToSafeName();
        var entityClass = _entity.EntityClass.ToSafeName();
        var safeName = $"{_entity.EntityNamespace}.{entityClass}";

        if (Options.Data.Mapping.Document)
        {
            GenerateClassDocumentation(safeName);
        }

        CodeBuilder.AppendLine($"public class {mappingClass}");

        using (CodeBuilder.Indent())
            CodeBuilder.AppendLine($": IEntityTypeConfiguration<{safeName}>");

        CodeBuilder.AppendLine("{");

        using (CodeBuilder.Indent())
        {
            GenerateConfigure();
            GenerateConstants();
        }

        CodeBuilder.AppendLine("}");

    }

    private void GenerateConstants()
    {
        var entityClass = _entity.EntityClass.ToSafeName();
        var safeName = $"{_entity.EntityNamespace}.{entityClass}";

        CodeBuilder.AppendLine("#region Generated Constants");

        if (Options.Data.Mapping.Document)
            GenerateTableConstantsDocumentation(safeName);

        CodeBuilder.AppendLine("public readonly struct Table");
        CodeBuilder.AppendLine("{");

        using (CodeBuilder.Indent())
        {

            if (_entity.TableSchema.HasValue())
            {
                if (Options.Data.Mapping.Document)
                    GenerateTableSchemaDocumentation(safeName);

                CodeBuilder.AppendLine($"public const string Schema = {_entity.TableSchema.ToLiteral()};");
            }

            if (Options.Data.Mapping.Document)
                GenerateTableNameDocumentation(safeName);

            var tableName = _entity.TableName.HasValue() ? _entity.TableName.ToLiteral() : "\"\"";
            CodeBuilder.AppendLine($"public const string Name = {tableName};");

            if (_entity.TemporalTableName.HasValue())
            {
                if (_entity.TemporalTableSchema.HasValue())
                {
                    if (Options.Data.Mapping.Document)
                        GenerateHistorySchemaDocumentation(safeName);

                    CodeBuilder.AppendLine($"public const string HistorySchema = {_entity.TemporalTableSchema.ToLiteral()};");
                }

                if (Options.Data.Mapping.Document)
                    GenerateHistoryTableDocumentation(safeName);

                CodeBuilder.AppendLine($"public const string HistoryTable = {_entity.TemporalTableName.ToLiteral()};");
            }
        }

        CodeBuilder.AppendLine("}");

        CodeBuilder.AppendLine();

        if (Options.Data.Mapping.Document)
            GenerateColumnConstantsDocumentation(safeName);

        CodeBuilder.AppendLine("public readonly struct Columns");
        CodeBuilder.AppendLine("{");

        using (CodeBuilder.Indent())
        {
            foreach (var property in _entity.Properties)
            {
                if (Options.Data.Mapping.Document)
                    GenerateColumnNameDocumentation(safeName, property);

                CodeBuilder.AppendLine($"public const string {property.PropertyName.ToSafeName()} = {property.ColumnName.ToLiteral()};");
            }
        }

        CodeBuilder.AppendLine("}");
        CodeBuilder.AppendLine("#endregion");
    }

    private void GenerateConfigure()
    {
        var entityClass = _entity.EntityClass.ToSafeName();
        var entityFullName = $"{_entity.EntityNamespace}.{entityClass}";

        if (Options.Data.Mapping.Document)
        {
            GenerateConfigureDocumentation(entityFullName);
        }

        CodeBuilder.AppendLine($"public void Configure(EntityTypeBuilder<{entityFullName}> builder)");
        CodeBuilder.AppendLine("{");

        using (CodeBuilder.Indent())
        {
            CodeBuilder.AppendLine("#region Generated Configure");

            GenerateTableMapping();
            GenerateKeyMapping();
            GeneratePropertyMapping();
            GenerateRelationshipMapping();

            CodeBuilder.AppendLine("#endregion");
        }

        CodeBuilder.AppendLine("}");
        CodeBuilder.AppendLine();
    }

    private void GenerateClassDocumentation(string entityFullName)
    {
        var sourceName = ToXmlText(GetQualifiedTableName());
        var sourceType = _entity.IsView ? "view" : "table";

        CodeBuilder.AppendLine("/// <summary>");

        if (sourceName.HasValue())
            CodeBuilder.AppendLine($"/// Configures Entity Framework Core mapping for the <see cref=\"{entityFullName}\" /> entity mapped to the <c>{sourceName}</c> {sourceType}.");
        else
            CodeBuilder.AppendLine($"/// Configures Entity Framework Core mapping for the <see cref=\"{entityFullName}\" /> entity.");

        CodeBuilder.AppendLine("/// </summary>");
    }

    private void GenerateConfigureDocumentation(string entityFullName)
    {
        CodeBuilder.AppendLine("/// <summary>");
        CodeBuilder.AppendLine($"/// Configures the table, key, property, and relationship mappings for <see cref=\"{entityFullName}\" />.");
        CodeBuilder.AppendLine("/// </summary>");
        CodeBuilder.AppendLine($"/// <param name=\"builder\">The builder used to configure <see cref=\"{entityFullName}\" />.</param>");
    }

    private void GenerateTableConstantsDocumentation(string entityFullName)
    {
        CodeBuilder.AppendLine("/// <summary>");
        CodeBuilder.AppendLine($"/// Contains table mapping constants for <see cref=\"{entityFullName}\" />.");
        CodeBuilder.AppendLine("/// </summary>");
    }

    private void GenerateTableSchemaDocumentation(string entityFullName)
    {
        CodeBuilder.AppendLine("/// <summary>");
        CodeBuilder.AppendLine($"/// The database schema name for <see cref=\"{entityFullName}\" />.");
        CodeBuilder.AppendLine("/// </summary>");
    }

    private void GenerateTableNameDocumentation(string entityFullName)
    {
        var sourceType = _entity.IsView ? "view" : "table";

        CodeBuilder.AppendLine("/// <summary>");
        CodeBuilder.AppendLine($"/// The database {sourceType} name for <see cref=\"{entityFullName}\" />.");
        CodeBuilder.AppendLine("/// </summary>");
    }

    private void GenerateHistorySchemaDocumentation(string entityFullName)
    {
        CodeBuilder.AppendLine("/// <summary>");
        CodeBuilder.AppendLine($"/// The temporal history table schema name for <see cref=\"{entityFullName}\" />.");
        CodeBuilder.AppendLine("/// </summary>");
    }

    private void GenerateHistoryTableDocumentation(string entityFullName)
    {
        CodeBuilder.AppendLine("/// <summary>");
        CodeBuilder.AppendLine($"/// The temporal history table name for <see cref=\"{entityFullName}\" />.");
        CodeBuilder.AppendLine("/// </summary>");
    }

    private void GenerateColumnConstantsDocumentation(string entityFullName)
    {
        CodeBuilder.AppendLine("/// <summary>");
        CodeBuilder.AppendLine($"/// Contains column name constants for <see cref=\"{entityFullName}\" /> properties.");
        CodeBuilder.AppendLine("/// </summary>");
    }

    private void GenerateColumnNameDocumentation(string entityFullName, Property property)
    {
        var propertyName = property.PropertyName.ToSafeName();
        var columnName = ToXmlText(property.ColumnName);

        CodeBuilder.AppendLine("/// <summary>");

        if (columnName.HasValue())
            CodeBuilder.AppendLine($"/// The <c>{columnName}</c> column name for <see cref=\"{entityFullName}.{propertyName}\" />.");
        else
            CodeBuilder.AppendLine($"/// The column name for <see cref=\"{entityFullName}.{propertyName}\" />.");

        CodeBuilder.AppendLine("/// </summary>");
    }

    private static string ColumnConstant(Property property)
        => $"Columns.{property.PropertyName.ToSafeName()}";

    private string? GetQualifiedTableName()
    {
        if (_entity.TableName.IsNullOrEmpty())
            return _entity.TableName;

        return _entity.TableSchema.HasValue()
            ? $"{_entity.TableSchema}.{_entity.TableName}"
            : _entity.TableName;
    }


    private void GenerateRelationshipMapping()
    {
        CodeBuilder.AppendLine("// relationships");
        foreach (var relationship in _entity.Relationships.Where(e => e.IsMapped))
        {
            GenerateRelationshipMapping(relationship);
            CodeBuilder.AppendLine();
        }

    }

    private void GenerateRelationshipMapping(Relationship relationship)
    {
        CodeBuilder.Append("builder.HasOne(t => t.");
        CodeBuilder.Append(relationship.PropertyName);
        CodeBuilder.Append(")");
        CodeBuilder.AppendLine();

        CodeBuilder.IncrementIndent();

        CodeBuilder.Append(relationship.PrimaryCardinality == Cardinality.Many
            ? ".WithMany(t => t."
            : ".WithOne(t => t.");

        CodeBuilder.Append(relationship.PrimaryPropertyName);
        CodeBuilder.Append(")");

        CodeBuilder.AppendLine();
        CodeBuilder.Append(".HasForeignKey");
        if (relationship.IsOneToOne)
        {
            CodeBuilder.Append("<");
            CodeBuilder.Append(_entity.EntityNamespace);
            CodeBuilder.Append(".");
            CodeBuilder.Append(_entity.EntityClass.ToSafeName());
            CodeBuilder.Append(">");
        }
        CodeBuilder.Append("(d => ");

        var keys = relationship.Properties;
        bool wroteLine = false;

        if (keys.Count == 1)
        {
            var propertyName = keys[0].PropertyName.ToSafeName();
            CodeBuilder.Append($"d.{propertyName}");
        }
        else
        {
            CodeBuilder.Append("new { ");
            foreach (var p in keys)
            {
                if (wroteLine)
                    CodeBuilder.Append(", ");

                CodeBuilder.Append($"d.{p.PropertyName}");
                wroteLine = true;
            }
            CodeBuilder.Append("}");
        }
        CodeBuilder.Append(")");

        var primaryKeys = relationship.PrimaryProperties;
        var nonPrimaryPrincipalKey = !primaryKeys
            .Select(pp => relationship.PrimaryEntity.Properties.ByProperty(pp.PropertyName))
            .All(p => p?.IsPrimaryKey ?? true);

        if (nonPrimaryPrincipalKey)
        {
            CodeBuilder.AppendLine();

            CodeBuilder.Append(".HasPrincipalKey(t => ");
            if (primaryKeys.Count > 1)
            {
                CodeBuilder.Append("new { ");
                CodeBuilder.Append(string.Join(", ", primaryKeys.Select(pp => $"t.{pp.PropertyName.ToSafeName()}")));
                CodeBuilder.Append(" }");
            }
            else
            {
                var propertyName = primaryKeys.First().PropertyName.ToSafeName();
                CodeBuilder.Append($"t.{propertyName}");
            }
            CodeBuilder.Append(")");
        }

        if (!string.IsNullOrEmpty(relationship.RelationshipName))
        {
            CodeBuilder.AppendLine();
            CodeBuilder.Append(".HasConstraintName(\"");
            CodeBuilder.Append(relationship.RelationshipName);
            CodeBuilder.Append("\")");
        }

        CodeBuilder.DecrementIndent();

        CodeBuilder.AppendLine(";");
    }


    private void GeneratePropertyMapping()
    {
        CodeBuilder.AppendLine("// properties");
        foreach (var property in _entity.Properties)
        {
            GeneratePropertyMapping(property);
            CodeBuilder.AppendLine();
        }
    }

    private void GeneratePropertyMapping(Property property)
    {
        switch (property.PropertyMapping)
        {
            case PropertyMapping.ComplexProperty:
                GenerateComplexJsonMapping(property, "ComplexProperty", includeRequired: true);
                return;
            case PropertyMapping.ComplexCollection:
                GenerateComplexJsonMapping(property, "ComplexCollection", includeRequired: false);
                return;
        }

        bool isPrimitiveCollection = property.PropertyMapping == PropertyMapping.PrimitiveCollection;
        bool isString = property.SystemType == typeof(string);
        bool isByteArray = property.SystemType == typeof(byte[]);

        var method = isPrimitiveCollection ? "PrimitiveCollection" : "Property";
        CodeBuilder.Append($"builder.{method}(t => t.{property.PropertyName})");

        CodeBuilder.IncrementIndent();
        if (property.IsRequired)
        {
            CodeBuilder.AppendLine();
            CodeBuilder.Append(".IsRequired()");
        }

        if (property.IsRowVersion == true && !isPrimitiveCollection)
        {
            if (property.DataType == DbType.Binary && property.SystemType != typeof(byte[]))
            {
                CodeBuilder.AppendLine();
                CodeBuilder.Append(".HasConversion<byte[]>()");
            }
            CodeBuilder.AppendLine();
            CodeBuilder.Append(".IsRowVersion()");
        }

        if (property.IsConcurrencyToken == true)
        {
            CodeBuilder.AppendLine();
            CodeBuilder.Append(".IsConcurrencyToken()");
        }

        CodeBuilder.AppendLine();
        CodeBuilder.Append($".HasColumnName({ColumnConstant(property)})");

        if (!string.IsNullOrEmpty(property.NativeType))
        {
            CodeBuilder.AppendLine();
            CodeBuilder.Append($".HasColumnType({property.NativeType.ToLiteral()})");
        }

        if ((isString || isByteArray) && property.Size > 0)
        {
            CodeBuilder.AppendLine();
            CodeBuilder.Append($".HasMaxLength({property.Size.Value.ToString(CultureInfo.InvariantCulture)})");
        }

        // only use for simple types
        if (property.DefaultValue is bool or int or long or byte or double or float or short)
        {
            CodeBuilder.AppendLine();
            CodeBuilder.Append($".HasDefaultValue({property.DefaultValue?.ToString()?.ToLowerInvariant()})");
        }
        else if (!string.IsNullOrEmpty(property.Default))
        {
            CodeBuilder.AppendLine();
            CodeBuilder.Append($".HasDefaultValueSql({property.Default.ToLiteral()})");
        }

        if (property.IsIdentity == true)
        {
            CodeBuilder.AppendLine();
            CodeBuilder.Append(".ValueGeneratedOnAdd()");
        }
        else if (property.IsComputed == true || property.IsRowVersion == true)
        {
            CodeBuilder.AppendLine();
            CodeBuilder.Append(".ValueGeneratedOnAddOrUpdate()");
        }

        CodeBuilder.DecrementIndent();

        CodeBuilder.AppendLine(";");
    }

    private void GenerateComplexJsonMapping(Property property, string method, bool includeRequired)
    {
        CodeBuilder.Append($"builder.{method}(t => t.{property.PropertyName}, b => b");

        CodeBuilder.IncrementIndent();

        if (includeRequired && property.IsRequired)
        {
            CodeBuilder.AppendLine();
            CodeBuilder.Append(".IsRequired()");
        }

        CodeBuilder.AppendLine();
        CodeBuilder.Append($".ToJson({ColumnConstant(property)})");

        if (!string.IsNullOrEmpty(property.NativeType))
        {
            CodeBuilder.AppendLine();
            CodeBuilder.Append($".HasColumnType({property.NativeType.ToLiteral()})");
        }

        CodeBuilder.DecrementIndent();

        CodeBuilder.AppendLine(");");
    }


    private void GenerateKeyMapping()
    {
        CodeBuilder.AppendLine("// key");

        var keys = _entity.Properties.Where(p => p.IsPrimaryKey == true).ToList();
        if (keys.Count == 0)
        {
            CodeBuilder.AppendLine("builder.HasNoKey();");
            CodeBuilder.AppendLine();

            return;
        }

        CodeBuilder.Append("builder.HasKey(t => ");

        if (keys.Count == 1)
        {
            var propertyName = keys[0].PropertyName.ToSafeName();
            CodeBuilder.AppendLine($"t.{propertyName});");
            CodeBuilder.AppendLine();

            return;
        }

        bool wroteLine = false;

        CodeBuilder.Append("new { ");
        foreach (var p in keys)
        {
            if (wroteLine)
                CodeBuilder.Append(", ");

            CodeBuilder.Append("t.");
            CodeBuilder.Append(p.PropertyName);
            wroteLine = true;
        }

        CodeBuilder.AppendLine(" });");
        CodeBuilder.AppendLine();
    }

    private void GenerateTableMapping()
    {
        CodeBuilder.AppendLine("// table");

        var method = _entity.IsView ? "ToView" : "ToTable";

        CodeBuilder.AppendLine(_entity.TableSchema.HasValue()
            ? $"builder.{method}(Table.Name, Table.Schema);"
            : $"builder.{method}(Table.Name);");

        CodeBuilder.AppendLine();

        if (_entity.TemporalTableName.IsNullOrEmpty())
            return;

        // resolve period properties by column so renamed properties stay in sync with the Columns constants
        var periodStart = _entity.Properties.ByColumn(_entity.TemporalStartColumn);
        var periodEnd = _entity.Properties.ByColumn(_entity.TemporalEndColumn);

        var periodStartProperty = (periodStart?.PropertyName ?? _entity.TemporalStartProperty).ToSafeName();
        var periodEndProperty = (periodEnd?.PropertyName ?? _entity.TemporalEndProperty).ToSafeName();

        var periodStartColumn = periodStart != null ? ColumnConstant(periodStart) : $"\"{_entity.TemporalStartColumn}\"";
        var periodEndColumn = periodEnd != null ? ColumnConstant(periodEnd) : $"\"{_entity.TemporalEndColumn}\"";

        CodeBuilder.AppendLine("builder");
        CodeBuilder.IncrementIndent();
        CodeBuilder.AppendLine(".ToTable(tableBuilder => tableBuilder");
        CodeBuilder.IncrementIndent();
        CodeBuilder.AppendLine(".IsTemporal(temporalBuilder =>");
        CodeBuilder.AppendLine("{");
        CodeBuilder.IncrementIndent();
        CodeBuilder.AppendLine("temporalBuilder");
        CodeBuilder.IncrementIndent();

        CodeBuilder.AppendLine(_entity.TemporalTableSchema.HasValue()
            ? ".UseHistoryTable(Table.HistoryTable, Table.HistorySchema);"
            : ".UseHistoryTable(Table.HistoryTable);");

        CodeBuilder.DecrementIndent();
        CodeBuilder.AppendLine("temporalBuilder");
        CodeBuilder.IncrementIndent();
        CodeBuilder.AppendLine($".HasPeriodStart(t => t.{periodStartProperty})");
        CodeBuilder.AppendLine($".HasColumnName({periodStartColumn});");

        CodeBuilder.DecrementIndent();
        CodeBuilder.AppendLine("temporalBuilder");
        CodeBuilder.IncrementIndent();
        CodeBuilder.AppendLine($".HasPeriodEnd(t => t.{periodEndProperty})");
        CodeBuilder.AppendLine($".HasColumnName({periodEndColumn});");

        CodeBuilder.DecrementIndent();
        CodeBuilder.DecrementIndent();
        CodeBuilder.AppendLine("})");

        CodeBuilder.DecrementIndent();
        CodeBuilder.AppendLine(");");

        CodeBuilder.DecrementIndent();

        CodeBuilder.AppendLine();
    }
}
