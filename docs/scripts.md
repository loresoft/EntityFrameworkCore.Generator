# Script Templates

Entity Framework Core Generator supports external C# script (`.csx`) templates.  Script templates let you generate custom files from the database model, such as API controllers, TypeScript types or documentation.

A script is compiled with the [Roslyn scripting API](https://github.com/dotnet/roslyn/blob/main/docs/wiki/Scripting-API-Samples.md) and must return a `string`, which is the content written to the output file.  The last expression in the script is the return value.  The `System`, `System.Collections.Generic`, `System.Linq`, `System.Text`, `EntityFrameworkCore.Generator.Extensions`, `EntityFrameworkCore.Generator.Metadata.Generation` and `EntityFrameworkCore.Generator.Options` namespaces are imported automatically.

## Script Global Variables

The script execution context contains the following global variables

### GeneratorOptions

The generator options containing all the settings for the generator.

### TemplateOptions

Options for the current template loaded from the `script` section of the configuration file, including the custom `Parameters` dictionary.

### CodeBuilder

A string builder that supports indentation for writing code

### Variables

Settings from the configuration file, such as base classes, attributes and headers, are read from `GeneratorOptions`.  The current entity and model variables are set while a script runs, so reading a setting like `GeneratorOptions.Data.Entity.BaseClass` returns the value with variables such as `{Entity.KeyType}` already evaluated.

## Script Types

### Context Script Template

Context script templates have a global variable of `EntityContext` that contains the full database model.  Use this script type to generate something that applies to the full model.

### Entity Script Template

Entity script templates have a global variable of `Entity` that contains the current entity being generated.  Use this script type to generate something that applies to each entity.

Example Entity Template

```c#
public string WriteCode()
{
    CodeBuilder.Clear();

    CodeBuilder.Append("EntityClass: ").Append(Entity.EntityClass).AppendLine();
    CodeBuilder.Append("EntityNamespace: '").Append(Entity.EntityNamespace).AppendLine("'");
    CodeBuilder.Append("EntityBaseClass: ").Append(GeneratorOptions.Data.Entity.BaseClass).AppendLine();

    CodeBuilder.Append("ContextProperty: ").Append(Entity.ContextProperty).AppendLine();

    CodeBuilder.Append("TableSchema: '").Append(Entity.TableSchema).AppendLine("'");
    CodeBuilder.Append("TableName: '").Append(Entity.TableName).AppendLine("'");


    CodeBuilder.Append("MappingClass: ").Append(Entity.MappingClass).AppendLine();
    CodeBuilder.Append("MappingNamespace: '").Append(Entity.MappingNamespace).AppendLine("'");

    CodeBuilder.Append("Mappers:").AppendLine();
    foreach (var mapper in Entity.Mappers)
    {
        CodeBuilder.Append("- MapperClass: ").Append(mapper.MapperClass).AppendLine();
        CodeBuilder.Append("  MapperNamespace: '").Append(mapper.MapperNamespace).AppendLine("'");
        CodeBuilder.Append("  Type: ").Append(mapper.MapperType).AppendLine();
        CodeBuilder.Append("  Source: ").Append(mapper.SourceClass).AppendLine();
        CodeBuilder.Append("  Destination: ").Append(mapper.DestinationClass).AppendLine();
    }

    CodeBuilder.Append("IsView: ").Append(Entity.IsView).AppendLine();

    CodeBuilder.Append("Properties:").AppendLine();
    using (CodeBuilder.Indent())
        GenerateProperties();

    return CodeBuilder.ToString();
}

private void GenerateProperties()
{
    foreach (var property in Entity.Properties)
    {
        CodeBuilder.Append("- PropertyName: ").Append(property.PropertyName).AppendLine();
        CodeBuilder.Append("  ColumnName: '").Append(property.ColumnName).AppendLine("'");
        CodeBuilder.Append("  StoreType: ").Append(property.StoreType).AppendLine();
        CodeBuilder.Append("  NativeType: '").Append(property.NativeType).AppendLine("'");
        CodeBuilder.Append("  DataType: ").Append(property.DataType).AppendLine();
        CodeBuilder.Append("  SystemType: ").Append(property.SystemType.Name).AppendLine();

        if (property.Size != null)
            CodeBuilder.Append("  Size: ").Append(property.Size).AppendLine();

        if (property.Default != null)
            CodeBuilder.Append("  Default: '").Append(property.Default).AppendLine("'");

        if (property.ValueGenerated != null)
            CodeBuilder.Append("  ValueGenerated: ").Append(property.ValueGenerated).AppendLine();

        if (property.IsNullable != null)
            CodeBuilder.Append("  IsNullable: ").Append(property.IsNullable).AppendLine();

        if (property.IsPrimaryKey != null)
            CodeBuilder.Append("  IsPrimaryKey: ").Append(property.IsPrimaryKey).AppendLine();

        if (property.IsForeignKey != null)
            CodeBuilder.Append("  IsForeignKey: ").Append(property.IsForeignKey).AppendLine();

        if (property.IsReadOnly != null)
            CodeBuilder.Append("  IsReadOnly: ").Append(property.IsReadOnly).AppendLine();

        if (property.IsRowVersion != null)
            CodeBuilder.Append("  IsRowVersion: ").Append(property.IsRowVersion).AppendLine();

        if (property.IsUnique != null)
            CodeBuilder.Append("  IsUnique: ").Append(property.IsUnique).AppendLine();
    }
}

// run script
WriteCode()
```

### Model Script Template

Model script templates have a global variable of `Model` that contains the current model being generated, and a global variable of `ModelOptions` that contains the read, create or update model options for the current model.  Use this script type to generate something that applies to each model.  Model scripts run once for each generated read, create and update model, so at least one of the model templates must be enabled.

Example Model Template

```c#
public string WriteCode()
{
    CodeBuilder.Clear();

    CodeBuilder.Append("ModelClass: ").Append(Model.ModelClass).AppendLine();
    CodeBuilder.Append("ModelType: ").Append(Model.ModelType).AppendLine();
    CodeBuilder.Append("ModelNamespace: '").Append(Model.ModelNamespace).AppendLine("'");
    CodeBuilder.Append("ModelBaseClass: ").Append(ModelOptions.BaseClass).AppendLine();
    CodeBuilder.Append("ValidatorNamespace: '").Append(Model.ValidatorNamespace).AppendLine("'");
    CodeBuilder.Append("ValidatorClass: ").Append(Model.ValidatorClass).AppendLine();
    CodeBuilder.Append("ValidatorBaseClass: ").Append(GeneratorOptions.Model.Validator.BaseClass).AppendLine();

    CodeBuilder.Append("Properties:").AppendLine();
    using (CodeBuilder.Indent())
        GenerateProperties();

    return CodeBuilder.ToString();
}

private void GenerateProperties()
{
    foreach (var property in Model.Properties)
    {
        CodeBuilder.Append("- PropertyName: ").Append(property.PropertyName).AppendLine();
        CodeBuilder.Append("  ColumnName: '").Append(property.ColumnName).AppendLine("'");
        CodeBuilder.Append("  StoreType: ").Append(property.StoreType).AppendLine();
        CodeBuilder.Append("  NativeType: '").Append(property.NativeType).AppendLine("'");
        CodeBuilder.Append("  DataType: ").Append(property.DataType).AppendLine();
        CodeBuilder.Append("  SystemType: ").Append(property.SystemType.Name).AppendLine();

        if (property.Size != null)
            CodeBuilder.Append("  Size: ").Append(property.Size).AppendLine();

        if (property.Default != null)
            CodeBuilder.Append("  Default: '").Append(property.Default).AppendLine("'");

        if (property.ValueGenerated != null)
            CodeBuilder.Append("  ValueGenerated: ").Append(property.ValueGenerated).AppendLine();

        if (property.IsNullable != null)
            CodeBuilder.Append("  IsNullable: ").Append(property.IsNullable).AppendLine();

        if (property.IsPrimaryKey != null)
            CodeBuilder.Append("  IsPrimaryKey: ").Append(property.IsPrimaryKey).AppendLine();

        if (property.IsForeignKey != null)
            CodeBuilder.Append("  IsForeignKey: ").Append(property.IsForeignKey).AppendLine();

        if (property.IsReadOnly != null)
            CodeBuilder.Append("  IsReadOnly: ").Append(property.IsReadOnly).AppendLine();

        if (property.IsRowVersion != null)
            CodeBuilder.Append("  IsRowVersion: ").Append(property.IsRowVersion).AppendLine();

        if (property.IsUnique != null)
            CodeBuilder.Append("  IsUnique: ").Append(property.IsUnique).AppendLine();
    }
}

// run script
WriteCode()
```

## Configuration

Example configuration

```YAML
script:
  entity:
    - templatePath: '.\Templates\entity-yaml.csx'
      fileName: '{Entity.Name}.yml'
      directory: '{Project.Directory}\Yaml\Entity'
      overwrite: false
      merge: true
  model:
    - templatePath: '.\Templates\model-yaml.csx'
      fileName: '{Model.Name}.yml'
      directory: '{Project.Directory}\Yaml\Model'
      overwrite: false
      merge: true
```

### templatePath

The file path to the script template.  Relative paths are resolved from the current directory.  *Variables Supported*

### fileName

The file name to save script output.  *Variables Supported*

### directory

The directory location to write script template output.  *Variables Supported*

### namespace

A namespace value the script can read from `TemplateOptions.Namespace`.  *Variables Supported*

### baseClass

A base class value the script can read from `TemplateOptions.BaseClass`.  *Variables Supported*

### overwrite

Flag indicating whether to overwrite an existing file.  Default: `false`

### merge

Flag indicating whether to merge the generated regions into an existing file.  Default: `false`

How an existing output file is handled depends on `overwrite` and `merge`

| overwrite | merge   | Existing file                                                                                    |
| --------- | ------- | ------------------------------------------------------------------------------------------------ |
| `false`   | `false` | Skipped, the file is only created once                                                           |
| `false`   | `true`  | Only the `#region` blocks output by the script are replaced, see [Regeneration](regeneration.md) |
| `true`    | any     | Replaced with the script output                                                                  |

### parameters

A dictionary of custom values passed to the script as `TemplateOptions.Parameters`.  Use parameters to reuse one script with different settings.

```YAML
script:
  context:
    - templatePath: '.\Templates\context.csx'
      fileName: 'ContextInfo.cs'
      directory: '{Project.Directory}\Domain'
      parameters:
        ClassName: 'ContextInfo'
        Author: 'Generator'
```

```c#
var className = TemplateOptions.Parameters.TryGetValue("ClassName", out var value)
    ? value
    : "ContextInfo";
```
