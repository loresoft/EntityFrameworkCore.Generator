using System;
using System.Data;
using System.IO;

using EntityFrameworkCore.Generator.Extensions;
using EntityFrameworkCore.Generator.Metadata.Generation;
using EntityFrameworkCore.Generator.Options;
using EntityFrameworkCore.Generator.Parsing;
using EntityFrameworkCore.Generator.Scripts;
using EntityFrameworkCore.Generator.Templates;

using Microsoft.Extensions.Logging.Abstractions;

using SchemaSaurus.Metadata;
using SchemaSaurus.Metadata.Builders;

using Xunit;

namespace EntityFrameworkCore.Generator.Core.Tests;

public class ModelGeneratorTests
{
    [Fact]
    public void GenerateCheckNames()
    {
        var generatorOptions = new GeneratorOptions();
        var databaseModel = CreateDatabaseModel("TestDatabase",
            table => ConfigureTable(table, "dbo", "TestTable",
                column => ConfigureColumn(column, "Id", false, "int", 1),
                column => ConfigureColumn(column, "Name", true, "varchar(50)", 2)));

        var generator = new ModelGenerator(NullLoggerFactory.Instance);

        var result = generator.Generate(generatorOptions, databaseModel);
        Assert.Equal("TestDatabaseContext", result.ContextClass);
        Assert.Equal("TestDatabase.Data", result.ContextNamespace);
        Assert.Single(result.Entities);

        var firstEntity = result.Entities[0];
        Assert.Equal("TestTable", firstEntity.TableName);
        Assert.Equal("dbo", firstEntity.TableSchema);
        Assert.Equal("TestTable", firstEntity.EntityClass);
        Assert.Equal("TestDatabase.Data.Entities", firstEntity.EntityNamespace);
        Assert.Equal("TestTableMap", firstEntity.MappingClass);
        Assert.Equal("TestDatabase.Data.Mapping", firstEntity.MappingNamespace);

        Assert.Equal(2, firstEntity.Properties.Count);

        var identifierProperty = firstEntity.Properties.ByColumn("Id");
        Assert.NotNull(identifierProperty);
        Assert.Equal("Id", identifierProperty.PropertyName);

        var nameProperty = firstEntity.Properties.ByColumn("Name");
        Assert.NotNull(nameProperty);
        Assert.Equal("Name", nameProperty.PropertyName);
    }

    [Fact]
    public void GenerateModelsCheckNames()
    {
        var generatorOptions = new GeneratorOptions();
        generatorOptions.Model.Read.Generate = true;
        generatorOptions.Model.Create.Generate = true;
        generatorOptions.Model.Update.Generate = true;
        generatorOptions.Model.Validator.Generate = true;
        generatorOptions.Model.Mapper.Generate = true;

        var databaseModel = CreateDatabaseModel("TestDatabase",
            table => ConfigureTable(table, "dbo", "TestTable",
                column => ConfigureColumn(column, "Id", false, "int", 1),
                column => ConfigureColumn(column, "Name", true, "varchar(50)", 2)));

        var generator = new ModelGenerator(NullLoggerFactory.Instance);

        var result = generator.Generate(generatorOptions, databaseModel);
        Assert.Equal("TestDatabaseContext", result.ContextClass);
        Assert.Equal("TestDatabase.Data", result.ContextNamespace);
        Assert.Single(result.Entities);

        var firstEntity = result.Entities[0];
        Assert.Equal("TestTable", firstEntity.TableName);
        Assert.Equal("dbo", firstEntity.TableSchema);
        Assert.Equal("TestTable", firstEntity.EntityClass);
        Assert.Equal("TestDatabase.Data.Entities", firstEntity.EntityNamespace);
        Assert.Equal("TestTableMap", firstEntity.MappingClass);
        Assert.Equal("TestDatabase.Data.Mapping", firstEntity.MappingNamespace);
        Assert.Equal(
            [
                "TestTableToTestTableReadModelMapper",
                "TestTableCreateModelToTestTableMapper",
                "TestTableToTestTableUpdateModelMapper",
                "TestTableUpdateModelToTestTableMapper",
                "TestTableReadModelToTestTableUpdateModelMapper",
                "TestTableReadModelToTestTableCreateModelMapper",
                "TestTableUpdateModelToTestTableCreateModelMapper"
            ],
            firstEntity.Mappers.Select(m => m.MapperClass));
        Assert.All(firstEntity.Mappers, m => Assert.Equal("TestDatabase.Domain.Mapping", m.MapperNamespace));

        Assert.Equal(2, firstEntity.Properties.Count);
        Assert.Equal(3, firstEntity.Models.Count);

        var firstModel = firstEntity.Models[0];
        Assert.StartsWith("TestTable", firstModel.ModelClass);
        Assert.EndsWith("Model", firstModel.ModelClass);
        Assert.Equal("TestDatabase.Domain.Models", firstModel.ModelNamespace);
        Assert.StartsWith("TestTable", firstModel.ValidatorClass);
        Assert.EndsWith("Validator", firstModel.ValidatorClass);
        Assert.Equal("TestDatabase.Domain.Validation", firstModel.ValidatorNamespace);

    }

    [Fact]
    public void GenerateViewModelsSkipsCreateAndUpdateModels()
    {
        var generatorOptions = new GeneratorOptions();
        generatorOptions.Model.Read.Generate = true;
        generatorOptions.Model.Create.Generate = true;
        generatorOptions.Model.Update.Generate = true;

        var databaseModel = new DatabaseModelBuilder()
            .WithProvider("SqlServer")
            .WithDatabaseName("TestDatabase")
            .WithDefaultSchemaName("dbo")
            .AddView(view => ConfigureView(view, "dbo", "TestView",
                column => ConfigureColumn(column, "Id", false, "int", 1),
                column => ConfigureColumn(column, "Name", true, "varchar(50)", 2)))
            .Build();

        var generator = new ModelGenerator(NullLoggerFactory.Instance);

        var result = generator.Generate(generatorOptions, databaseModel);
        Assert.Single(result.Entities);

        var firstEntity = result.Entities[0];
        Assert.True(firstEntity.IsView);
        Assert.Single(firstEntity.Models);
        Assert.Equal(ModelType.Read, firstEntity.Models[0].ModelType);
    }

    [Theory]
    [InlineData(new string[0], new[] { "dbo.CustomerView", "dbo.ProductView", "sales.CustomerView", "sales.OrderView" })]
    [InlineData(new[] { "OrderView" }, new[] { "sales.OrderView" })]
    [InlineData(new[] { "customerview" }, new[] { "dbo.CustomerView", "sales.CustomerView" })]
    [InlineData(new[] { "sales.CustomerView" }, new[] { "sales.CustomerView" })]
    [InlineData(new[] { "SALES.customerVIEW" }, new[] { "sales.CustomerView" })]
    [InlineData(new[] { "dbo.ProductView", "OrderView" }, new[] { "dbo.ProductView", "sales.OrderView" })]
    [InlineData(new[] { "other.CustomerView" }, new string[0])]
    [InlineData(new[] { "sales" }, new string[0])]
    [InlineData(new[] { "Missing" }, new string[0])]
    public void GenerateViewsFilteredByIncludedTables(string[] includedTables, string[] expectedViews)
    {
        var generatorOptions = new GeneratorOptions();
        generatorOptions.Database.Tables.AddRange(includedTables);

        var databaseModel = CreateViewDatabaseModel(
            ("dbo", "CustomerView"),
            ("sales", "CustomerView"),
            ("sales", "OrderView"),
            ("dbo", "ProductView"));

        var generator = new ModelGenerator(NullLoggerFactory.Instance);

        var result = generator.Generate(generatorOptions, databaseModel);

        var actualViews = result.Entities
            .Select(e => $"{e.TableSchema}.{e.TableName}")
            .Order(StringComparer.Ordinal)
            .ToArray();

        Assert.Equal(expectedViews, actualViews);
        Assert.All(result.Entities, e => Assert.True(e.IsView));
    }

    [Fact]
    public void GenerateViewsIncludedButExcludedAreSkipped()
    {
        var generatorOptions = new GeneratorOptions();
        generatorOptions.Database.Tables.Add("CustomerView");
        generatorOptions.Database.Exclude.Tables.Add(new MatchOptions(generatorOptions.Variables, "option0001") { Exact = "sales.CustomerView" });

        var databaseModel = CreateViewDatabaseModel(
            ("dbo", "CustomerView"),
            ("sales", "CustomerView"),
            ("sales", "OrderView"));

        var generator = new ModelGenerator(NullLoggerFactory.Instance);

        var result = generator.Generate(generatorOptions, databaseModel);

        var entity = Assert.Single(result.Entities);
        Assert.True(entity.IsView);
        Assert.Equal("dbo", entity.TableSchema);
        Assert.Equal("CustomerView", entity.TableName);
    }

    [Fact]
    public void GenerateViewsExcludedWithoutIncludeFilter()
    {
        var generatorOptions = new GeneratorOptions();
        generatorOptions.Database.Exclude.Tables.Add(new MatchOptions(generatorOptions.Variables, "option0001") { Expression = @"^sales\." });

        var databaseModel = CreateViewDatabaseModel(
            ("dbo", "CustomerView"),
            ("sales", "CustomerView"),
            ("sales", "OrderView"));

        var generator = new ModelGenerator(NullLoggerFactory.Instance);

        var result = generator.Generate(generatorOptions, databaseModel);

        var entity = Assert.Single(result.Entities);
        Assert.Equal("dbo", entity.TableSchema);
        Assert.Equal("CustomerView", entity.TableName);
    }

    [Fact]
    public void GenerateWithSymbolInDatabaseName()
    {
        var generatorOptions = new GeneratorOptions();
        var databaseModel = CreateDatabaseModel("Test+Symbol",
            table => ConfigureTable(table, "dbo", "Test+Error",
                column => ConfigureColumn(column, "Id", false, "int", 1)));

        var generator = new ModelGenerator(NullLoggerFactory.Instance);

        var result = generator.Generate(generatorOptions, databaseModel);
        Assert.Equal("TestSymbolContext", result.ContextClass);
        Assert.Equal("TestSymbol.Data", result.ContextNamespace);

        Assert.Single(result.Entities);
        Assert.Equal("TestError", result.Entities[0].EntityClass);
        Assert.Equal("TestSymbol.Data.Entities", result.Entities[0].EntityNamespace);
    }

    [Fact]
    public void GenerateWithAllNumberColumnName()
    {
        var generatorOptions = new GeneratorOptions();
        var databaseModel = CreateDatabaseModel("TestDatabase",
            table => ConfigureTable(table, "dbo", "TestTable",
                column => ConfigureColumn(column, "Id", false, "int", 1),
                column => ConfigureColumn(column, "404", true, "int", 2)));

        var generator = new ModelGenerator(NullLoggerFactory.Instance);

        var result = generator.Generate(generatorOptions, databaseModel);
        Assert.Equal("TestDatabaseContext", result.ContextClass);
        Assert.Equal("TestDatabase.Data", result.ContextNamespace);
        Assert.Single(result.Entities);

        var firstEntity = result.Entities[0];
        Assert.Equal("TestTable", firstEntity.EntityClass);
        Assert.Equal("TestDatabase.Data.Entities", firstEntity.EntityNamespace);
        Assert.Equal(2, firstEntity.Properties.Count);

        var identifierProperty = firstEntity.Properties.ByColumn("Id");
        Assert.NotNull(identifierProperty);
        Assert.Equal("Id", identifierProperty.PropertyName);

        var numberProperty = firstEntity.Properties.ByColumn("404");
        Assert.NotNull(numberProperty);
        Assert.Equal("Number404", numberProperty.PropertyName);
    }

    [Fact]
    public void GenerateWithComplexDefaultValue()
    {
        var generatorOptions = new GeneratorOptions();
        var databaseModel = CreateDatabaseModel("TestDatabase",
            table => ConfigureTable(table, "dbo", "TestTable",
                column => ConfigureColumn(column, "Id", false, "int", 1),
                column => ConfigureColumn(column, "Name", true, "varchar(50)", 2)
                    .WithDefaultValueSql(
                """
                /****** Object:  Default dbo.abc0    Script Date: 4/11/99 12:35:41 PM ******/
                create default abc0 as 0
                """)));

        var generator = new ModelGenerator(NullLoggerFactory.Instance);

        var result = generator.Generate(generatorOptions, databaseModel);
        Assert.Equal("TestDatabaseContext", result.ContextClass);
        Assert.Equal("TestDatabase.Data", result.ContextNamespace);
        Assert.Single(result.Entities);

        var firstEntity = result.Entities[0];
        Assert.Equal("TestTable", firstEntity.TableName);
        Assert.Equal("dbo", firstEntity.TableSchema);
        Assert.Equal("TestTable", firstEntity.EntityClass);
        Assert.Equal("TestDatabase.Data.Entities", firstEntity.EntityNamespace);
        Assert.Equal("TestTableMap", firstEntity.MappingClass);
        Assert.Equal("TestDatabase.Data.Mapping", firstEntity.MappingNamespace);

        Assert.Equal(2, firstEntity.Properties.Count);

        var identifierProperty = firstEntity.Properties.ByColumn("Id");
        Assert.NotNull(identifierProperty);
        Assert.Equal("Id", identifierProperty.PropertyName);

        var nameProperty = firstEntity.Properties.ByColumn("Name");
        Assert.NotNull(nameProperty);
        Assert.Equal("Name", nameProperty.PropertyName);
    }

    [Fact]
    public void GenerateWithLongRowVersionMappingUsesLongType()
    {
        var generatorOptions = new GeneratorOptions();
        generatorOptions.Data.Mapping.RowVersion = RowVersionMapping.Long;

        var databaseModel = CreateDatabaseModel("TestDatabase",
            table => ConfigureTable(table, "dbo", "TestTable",
                column => ConfigureColumn(column, "Id", false, "int", 1),
                column => ConfigureColumn(column, "RowVersion", false, "rowversion", 2)
                    .WithIsRowVersion(true)));

        var generator = new ModelGenerator(NullLoggerFactory.Instance);

        var result = generator.Generate(generatorOptions, databaseModel);
        var firstEntity = Assert.Single(result.Entities);

        var rowVersionProperty = firstEntity.Properties.ByColumn("RowVersion");
        Assert.NotNull(rowVersionProperty);
        Assert.Equal(typeof(long), rowVersionProperty.SystemType);
        Assert.Equal(typeof(long).ToType(), rowVersionProperty.SystemTypeName);
    }

    [Fact]
    public void EntityScriptTemplateRunsWithoutEntityFrameworkCoreReference()
    {
        var outputDirectory = Path.Combine(Path.GetTempPath(), $"efg-script-{Guid.NewGuid():N}");
        var templatePath = Path.Combine(outputDirectory, "entity.csx");
        var outputPath = Path.Combine(outputDirectory, "entity.txt");
        Directory.CreateDirectory(outputDirectory);
        File.WriteAllText(templatePath, "return Entity.EntityClass;");

        var generatorOptions = new GeneratorOptions();
        var templateOptions = new TemplateOptions(generatorOptions.Variables, null)
        {
            TemplatePath = templatePath,
            Directory = outputDirectory,
            FileName = Path.GetFileName(outputPath),
            Overwrite = true
        };

        var entity = new Entity { EntityClass = "TestEntity" };
        var scriptTemplate = new EntityScriptTemplate(NullLoggerFactory.Instance, generatorOptions, templateOptions);

        scriptTemplate.RunScript(entity);

        Assert.Equal("TestEntity", File.ReadAllText(outputPath));
    }

    [Fact]
    public void ModelScriptTemplateExposesModelOptions()
    {
        var outputDirectory = Path.Combine(Path.GetTempPath(), $"efg-script-{Guid.NewGuid():N}");
        var templatePath = Path.Combine(outputDirectory, "model.csx");
        var outputPath = Path.Combine(outputDirectory, "model.txt");
        Directory.CreateDirectory(outputDirectory);
        File.WriteAllText(templatePath, "return ModelOptions.BaseClass;");

        var generatorOptions = new GeneratorOptions();
        generatorOptions.Model.Read.BaseClass = "ReadModel<{Model.Name}>";
        generatorOptions.Model.Update.BaseClass = "UpdateModel<{Model.Name}>";

        var templateOptions = new TemplateOptions(generatorOptions.Variables, null)
        {
            TemplatePath = templatePath,
            Directory = outputDirectory,
            FileName = Path.GetFileName(outputPath),
            Overwrite = true
        };

        var model = new Model { ModelClass = "TestUpdateModel", ModelType = ModelType.Update };
        var scriptTemplate = new ModelScriptTemplate(NullLoggerFactory.Instance, generatorOptions, templateOptions);

        generatorOptions.Variables.Set(model);
        scriptTemplate.RunScript(model);
        generatorOptions.Variables.Remove(model);

        try
        {
            Assert.Equal("UpdateModel<TestUpdateModel>", File.ReadAllText(outputPath));
        }
        finally
        {
            Directory.Delete(outputDirectory, true);
        }
    }

    [Fact]
    public void GenerateCheckNameCase()
    {
        var generatorOptions = new GeneratorOptions();
        var databaseModel = CreateDatabaseModel("TestDatabase",
            table => ConfigureTable(table, "dbo", "aammstest",
                column => ConfigureColumn(column, "Id", false, "int", 1),
                column => ConfigureColumn(column, "Name", true, "varchar(50)", 2)));

        var generator = new ModelGenerator(NullLoggerFactory.Instance);

        var result = generator.Generate(generatorOptions, databaseModel);
        Assert.Equal("TestDatabaseContext", result.ContextClass);
        Assert.Equal("TestDatabase.Data", result.ContextNamespace);
        Assert.Single(result.Entities);

        var firstEntity = result.Entities[0];
        Assert.Equal("aammstest", firstEntity.TableName);
        Assert.Equal("dbo", firstEntity.TableSchema);
        Assert.Equal("Aammstest", firstEntity.EntityClass);
        Assert.Equal("TestDatabase.Data.Entities", firstEntity.EntityNamespace);
        Assert.Equal("AammstestMap", firstEntity.MappingClass);
        Assert.Equal("TestDatabase.Data.Mapping", firstEntity.MappingNamespace);

        Assert.Equal(2, firstEntity.Properties.Count);

        var identifierProperty = firstEntity.Properties.ByColumn("Id");
        Assert.NotNull(identifierProperty);
        Assert.Equal("Id", identifierProperty.PropertyName);

        var nameProperty = firstEntity.Properties.ByColumn("Name");
        Assert.NotNull(nameProperty);
        Assert.Equal("Name", nameProperty.PropertyName);
    }

    [Fact]
    public void GenerateWithPrefixedSchemaName()
    {

        var generatorOptions = new GeneratorOptions();
        generatorOptions.Data.Entity.PrefixWithSchemaName = true;
        var databaseModel = CreateDatabaseModel("TestDatabase",
            table => ConfigureTable(table, "dbo", "TestTable",
                column => ConfigureColumn(column, "Id", false, "int", 1),
                column => ConfigureColumn(column, "Name", true, "varchar(50)", 2)),
            table => ConfigureTable(table, "tst", "TestTable",
                column => ConfigureColumn(column, "Id", false, "int", 1),
                column => ConfigureColumn(column, "Name", true, "varchar(50)", 2)));

        var generator = new ModelGenerator(NullLoggerFactory.Instance);

        var result = generator.Generate(generatorOptions, databaseModel);

        Assert.Equal("TestDatabaseContext", result.ContextClass);
        Assert.Equal("TestDatabase.Data", result.ContextNamespace);
        Assert.Equal(2, result.Entities.Count);

        var firstEntity = result.Entities[0];
        Assert.Equal("TestTable", firstEntity.TableName);
        Assert.Equal("dbo", firstEntity.TableSchema);
        Assert.Equal("DboTestTable", firstEntity.EntityClass);
        Assert.Equal("TestDatabase.Data.Entities", firstEntity.EntityNamespace);
        Assert.Equal("DboTestTableMap", firstEntity.MappingClass);
        Assert.Equal("TestDatabase.Data.Mapping", firstEntity.MappingNamespace);

        var secondEntity = result.Entities[1];
        Assert.Equal("TestTable", secondEntity.TableName);
        Assert.Equal("tst", secondEntity.TableSchema);
        Assert.Equal("TstTestTable", secondEntity.EntityClass);
        Assert.Equal("TestDatabase.Data.Entities", secondEntity.EntityNamespace);
        Assert.Equal("TstTestTableMap", secondEntity.MappingClass);
        Assert.Equal("TestDatabase.Data.Mapping", secondEntity.MappingNamespace);

    }

    [Fact]
    public void GenerateIgnoreTable()
    {
        var generatorOptions = new GeneratorOptions();
        generatorOptions.Database.Exclude.Tables.Add(new MatchOptions(generatorOptions.Variables, "option0001") { Expression = @"dbo\.ExpressionTable$" });
        generatorOptions.Database.Exclude.Tables.Add(new MatchOptions(generatorOptions.Variables, "option0002") { Exact = @"dbo.DirectTable" });
        generatorOptions.Model.Read.Generate = true;
        generatorOptions.Model.Create.Generate = true;
        generatorOptions.Model.Update.Generate = true;
        generatorOptions.Model.Validator.Generate = true;
        generatorOptions.Model.Mapper.Generate = true;

        var databaseModel = CreateDatabaseModel("TestDatabase",
            table => ConfigureTable(table, "dbo", "TestTable",
                column => ConfigureColumn(column, "Id", false, "int", 1),
                column => ConfigureColumn(column, "Name", true, "varchar(50)", 2)),
            table => ConfigureTable(table, "dbo", "ExpressionTable",
                column => ConfigureColumn(column, "Id", false, "int", 1)),
            table => ConfigureTable(table, "dbo", "DirectTable",
                column => ConfigureColumn(column, "Id", false, "int", 1)));

        var generator = new ModelGenerator(NullLoggerFactory.Instance);

        var result = generator.Generate(generatorOptions, databaseModel);
        Assert.Equal("TestDatabaseContext", result.ContextClass);
        Assert.Equal("TestDatabase.Data", result.ContextNamespace);
        Assert.Single(result.Entities);

        var firstEntity = result.Entities[0];
        Assert.Equal("TestTable", firstEntity.TableName);
        Assert.Equal("dbo", firstEntity.TableSchema);
        Assert.Equal("TestTable", firstEntity.EntityClass);
        Assert.Equal("TestDatabase.Data.Entities", firstEntity.EntityNamespace);
        Assert.Equal("TestTableMap", firstEntity.MappingClass);
        Assert.Equal("TestDatabase.Data.Mapping", firstEntity.MappingNamespace);
        Assert.Equal(
            [
                "TestTableToTestTableReadModelMapper",
                "TestTableCreateModelToTestTableMapper",
                "TestTableToTestTableUpdateModelMapper",
                "TestTableUpdateModelToTestTableMapper",
                "TestTableReadModelToTestTableUpdateModelMapper",
                "TestTableReadModelToTestTableCreateModelMapper",
                "TestTableUpdateModelToTestTableCreateModelMapper"
            ],
            firstEntity.Mappers.Select(m => m.MapperClass));
        Assert.All(firstEntity.Mappers, m => Assert.Equal("TestDatabase.Domain.Mapping", m.MapperNamespace));

        Assert.Equal(2, firstEntity.Properties.Count);
        Assert.Equal(3, firstEntity.Models.Count);

        var firstModel = firstEntity.Models[0];
        Assert.StartsWith("TestTable", firstModel.ModelClass);
        Assert.EndsWith("Model", firstModel.ModelClass);
        Assert.Equal("TestDatabase.Domain.Models", firstModel.ModelNamespace);
        Assert.StartsWith("TestTable", firstModel.ValidatorClass);
        Assert.EndsWith("Validator", firstModel.ValidatorClass);
        Assert.Equal("TestDatabase.Domain.Validation", firstModel.ValidatorNamespace);

    }

    [Fact]
    public void GenerateWithTypeMapping()
    {
        var generatorOptions = new GeneratorOptions();
        generatorOptions.Project.Nullable = true;
        generatorOptions.Model.Read.Generate = true;
        generatorOptions.Data.Entity.TypeMapping.Add(new TypeMappingOptions
        {
            NativeType = "geometry",
            SystemType = "NetTopologySuite.Geometries.Geometry"
        });
        generatorOptions.Data.Entity.TypeMapping.Add(new TypeMappingOptions
        {
            NativeType = "dbo.StringList",
            SystemType = "List<string?>"
        });

        var databaseModel = CreateDatabaseModel("TestDatabase",
            table => ConfigureTable(table, "dbo", "TestTable",
                column => ConfigureColumn(column, "Id", false, "int", 1),
                column => ConfigureColumn(column, "Geometry", false, "geometry", 2),
                column => ConfigureColumn(column, "Tags", true, "dbo.StringList", 3)));

        var generator = new ModelGenerator(NullLoggerFactory.Instance);

        var result = generator.Generate(generatorOptions, databaseModel);
        var entity = Assert.Single(result.Entities);

        var geometryProperty = entity.Properties.ByColumn("Geometry");
        Assert.NotNull(geometryProperty);
        Assert.Equal("NetTopologySuite.Geometries.Geometry", geometryProperty.SystemTypeName);

        var tagsProperty = entity.Properties.ByColumn("Tags");
        Assert.NotNull(tagsProperty);
        Assert.Equal("List<string?>", tagsProperty.SystemTypeName);

        var entityCode = new EntityClassTemplate(entity, generatorOptions).WriteCode();
        Assert.Contains("public NetTopologySuite.Geometries.Geometry Geometry { get; set; } = null!;", entityCode);
        Assert.Contains("public List<string?>? Tags { get; set; }", entityCode);

        var model = Assert.Single(entity.Models);
        var modelCode = new ModelClassTemplate(model, generatorOptions).WriteCode();
        Assert.Contains("public NetTopologySuite.Geometries.Geometry Geometry { get; set; } = null!;", modelCode);
        Assert.Contains("public List<string?>? Tags { get; set; }", modelCode);
        Assert.DoesNotContain("partial", modelCode);
    }

    [Fact]
    public void GenerateWithDefaultSystemTypeAnnotation()
    {
        var generatorOptions = new GeneratorOptions();
        generatorOptions.Project.Nullable = true;
        generatorOptions.Model.Read.Generate = true;

        var databaseModel = CreateDatabaseModel("TestDatabase",
            table => ConfigureTable(table, "dbo", "TestTable",
                column => ConfigureColumn(column, "Id", false, "int", 1),
                column => ConfigureColumn(column, "Geometry", false, "geometry", 2)
                    .WithAnnotation("Generator:SystemType", "NetTopologySuite.Geometries.Geometry")));

        var generator = new ModelGenerator(NullLoggerFactory.Instance);

        var result = generator.Generate(generatorOptions, databaseModel);
        var entity = Assert.Single(result.Entities);

        var geometryProperty = entity.Properties.ByColumn("Geometry");
        Assert.NotNull(geometryProperty);
        Assert.Equal("NetTopologySuite.Geometries.Geometry", geometryProperty.SystemTypeName);

        var entityCode = new EntityClassTemplate(entity, generatorOptions).WriteCode();
        Assert.Contains("public NetTopologySuite.Geometries.Geometry Geometry { get; set; } = null!;", entityCode);

        var model = Assert.Single(entity.Models);
        var modelCode = new ModelClassTemplate(model, generatorOptions).WriteCode();
        Assert.Contains("public NetTopologySuite.Geometries.Geometry Geometry { get; set; } = null!;", modelCode);
    }

    [Fact]
    public void GenerateWithCustomSystemTypeAnnotation()
    {
        var generatorOptions = new GeneratorOptions();
        generatorOptions.Data.Entity.SystemTypeAnnotation = "Custom:SystemType";

        var databaseModel = CreateDatabaseModel("TestDatabase",
            table => ConfigureTable(table, "dbo", "TestTable",
                column => ConfigureColumn(column, "Tags", true, "dbo.StringList", 1)
                    .WithAnnotation("Custom:SystemType", "List<string?>")));

        var generator = new ModelGenerator(NullLoggerFactory.Instance);

        var result = generator.Generate(generatorOptions, databaseModel);
        var entity = Assert.Single(result.Entities);

        var tagsProperty = entity.Properties.ByColumn("Tags");
        Assert.NotNull(tagsProperty);
        Assert.Equal("List<string?>", tagsProperty.SystemTypeName);
    }

    [Fact]
    public void GenerateWithTypeMappingWhenSystemTypeAnnotationNotPresent()
    {
        var generatorOptions = new GeneratorOptions();
        generatorOptions.Data.Entity.TypeMapping.Add(new TypeMappingOptions
        {
            NativeType = "geometry",
            SystemType = "NetTopologySuite.Geometries.Geometry"
        });

        var databaseModel = CreateDatabaseModel("TestDatabase",
            table => ConfigureTable(table, "dbo", "TestTable",
                column => ConfigureColumn(column, "Geometry", false, "geometry", 1)));

        var generator = new ModelGenerator(NullLoggerFactory.Instance);

        var result = generator.Generate(generatorOptions, databaseModel);
        var entity = Assert.Single(result.Entities);

        var geometryProperty = entity.Properties.ByColumn("Geometry");
        Assert.NotNull(geometryProperty);
        Assert.Equal("NetTopologySuite.Geometries.Geometry", geometryProperty.SystemTypeName);
    }

    [Fact]
    public void GenerateWithTypeMappingDefaultsToPropertyMapping()
    {
        var generatorOptions = new GeneratorOptions();
        generatorOptions.Data.Entity.TypeMapping.Add(new TypeMappingOptions
        {
            NativeType = "geometry",
            SystemType = "NetTopologySuite.Geometries.Geometry"
        });

        var databaseModel = CreateDatabaseModel("TestDatabase",
            table => ConfigureTable(table, "dbo", "TestTable",
                column => ConfigureColumn(column, "Id", false, "int", 1),
                column => ConfigureColumn(column, "Geometry", false, "geometry", 2)));

        var generator = new ModelGenerator(NullLoggerFactory.Instance);

        var result = generator.Generate(generatorOptions, databaseModel);
        var entity = Assert.Single(result.Entities);

        Assert.All(entity.Properties, p => Assert.Equal(PropertyMapping.Property, p.PropertyMapping));

        var mappingCode = new MappingClassTemplate(entity, generatorOptions).WriteCode();
        Assert.Contains("builder.Property(t => t.Geometry)", mappingCode);
        Assert.DoesNotContain("PrimitiveCollection", mappingCode);
        Assert.DoesNotContain("ToJson", mappingCode);
    }

    [Fact]
    public void GenerateWithPrimitiveCollectionTypeMapping()
    {
        var generatorOptions = new GeneratorOptions();
        generatorOptions.Project.Nullable = true;
        generatorOptions.Data.Entity.TypeMapping.Add(new TypeMappingOptions
        {
            NativeType = "json",
            SystemType = "List<string>",
            PropertyMapping = PropertyMapping.PrimitiveCollection
        });

        var databaseModel = CreateDatabaseModel("TestDatabase",
            table => ConfigureTable(table, "dbo", "TestTable",
                column => ConfigureColumn(column, "Id", false, "int", 1),
                column => ConfigureColumn(column, "Tags", false, "json", 2)));

        var generator = new ModelGenerator(NullLoggerFactory.Instance);

        var result = generator.Generate(generatorOptions, databaseModel);
        var entity = Assert.Single(result.Entities);

        var tagsProperty = entity.Properties.ByColumn("Tags");
        Assert.NotNull(tagsProperty);
        Assert.Equal("List<string>", tagsProperty.SystemTypeName);
        Assert.Equal(PropertyMapping.PrimitiveCollection, tagsProperty.PropertyMapping);

        var mappingCode = new MappingClassTemplate(entity, generatorOptions).WriteCode();
        Assert.Contains(
            "builder.PrimitiveCollection(t => t.Tags) .IsRequired() .HasColumnName(Columns.Tags) .HasColumnType(\"json\");",
            NormalizeWhitespace(mappingCode));
        Assert.Contains("builder.Property(t => t.Id)", mappingCode);

        var entityCode = new EntityClassTemplate(entity, generatorOptions).WriteCode();
        Assert.Contains("public List<string> Tags { get; set; } = null!;", entityCode);
    }

    [Fact]
    public void GenerateWithComplexJsonPropertyMappingAnnotations()
    {
        var generatorOptions = new GeneratorOptions();
        generatorOptions.Project.Nullable = true;
        generatorOptions.Data.Entity.MappingAttributes = true;

        var databaseModel = CreateDatabaseModel("TestDatabase",
            table => ConfigureTable(table, "dbo", "TestTable",
                column => ConfigureColumn(column, "Id", false, "int", 1),
                column => ConfigureColumn(column, "Address", false, "json", 2)
                    .WithAnnotation("Generator:SystemType", "Address")
                    .WithAnnotation("Generator:PropertyMapping", "ComplexProperty"),
                column => ConfigureColumn(column, "Lines", true, "json", 3)
                    .WithAnnotation("Generator:SystemType", "List<OrderLine>")
                    .WithAnnotation("Generator:PropertyMapping", "complexcollection")));

        var generator = new ModelGenerator(NullLoggerFactory.Instance);

        var result = generator.Generate(generatorOptions, databaseModel);
        var entity = Assert.Single(result.Entities);

        var addressProperty = entity.Properties.ByColumn("Address");
        Assert.NotNull(addressProperty);
        Assert.Equal(PropertyMapping.ComplexProperty, addressProperty.PropertyMapping);

        var linesProperty = entity.Properties.ByColumn("Lines");
        Assert.NotNull(linesProperty);
        Assert.Equal(PropertyMapping.ComplexCollection, linesProperty.PropertyMapping);

        var mappingCode = NormalizeWhitespace(new MappingClassTemplate(entity, generatorOptions).WriteCode());
        Assert.Contains(
            "builder.ComplexProperty(t => t.Address, b => b .IsRequired() .ToJson(Columns.Address) .HasColumnType(\"json\"));",
            mappingCode);
        Assert.Contains(
            "builder.ComplexCollection(t => t.Lines, b => b .ToJson(Columns.Lines) .HasColumnType(\"json\"));",
            mappingCode);
        Assert.DoesNotContain("builder.Property(t => t.Address)", mappingCode);
        Assert.DoesNotContain("builder.Property(t => t.Lines)", mappingCode);

        var entityCode = new EntityClassTemplate(entity, generatorOptions).WriteCode();
        Assert.Contains("public Address Address { get; set; } = null!;", entityCode);
        Assert.Contains("public List<OrderLine>? Lines { get; set; }", entityCode);
        Assert.Contains("[Column(\"Id\", TypeName = \"int\")]", entityCode);
        Assert.DoesNotContain("[Column(\"Address\"", entityCode);
        Assert.DoesNotContain("[Column(\"Lines\"", entityCode);
    }

    [Fact]
    public void GenerateWithPropertyMappingAnnotationOverridesTypeMapping()
    {
        var generatorOptions = new GeneratorOptions();
        generatorOptions.Data.Entity.PropertyMappingAnnotation = "Custom:PropertyMapping";
        generatorOptions.Data.Entity.TypeMapping.Add(new TypeMappingOptions
        {
            NativeType = "json",
            SystemType = "List<string>",
            PropertyMapping = PropertyMapping.PrimitiveCollection
        });

        var databaseModel = CreateDatabaseModel("TestDatabase",
            table => ConfigureTable(table, "dbo", "TestTable",
                column => ConfigureColumn(column, "Tags", true, "json", 1),
                column => ConfigureColumn(column, "Settings", true, "json", 2)
                    .WithAnnotation("Custom:PropertyMapping", "ComplexProperty"),
                column => ConfigureColumn(column, "Invalid", true, "json", 3)
                    .WithAnnotation("Custom:PropertyMapping", "NotAMapping")));

        var generator = new ModelGenerator(NullLoggerFactory.Instance);

        var result = generator.Generate(generatorOptions, databaseModel);
        var entity = Assert.Single(result.Entities);

        Assert.Equal(PropertyMapping.PrimitiveCollection, entity.Properties.ByColumn("Tags")?.PropertyMapping);
        Assert.Equal(PropertyMapping.ComplexProperty, entity.Properties.ByColumn("Settings")?.PropertyMapping);

        // invalid annotation values fall back to the configured type mapping
        Assert.Equal(PropertyMapping.PrimitiveCollection, entity.Properties.ByColumn("Invalid")?.PropertyMapping);
    }

    [Fact]
    public void GenerateValidatorSkipsStringRulesForJsonMappings()
    {
        var generatorOptions = new GeneratorOptions();
        generatorOptions.Model.Create.Generate = true;
        generatorOptions.Model.Validator.Generate = true;
        generatorOptions.Data.Entity.TypeMapping.Add(new TypeMappingOptions
        {
            NativeType = "nvarchar(4000)",
            SystemType = "List<string>",
            PropertyMapping = PropertyMapping.PrimitiveCollection
        });

        var databaseModel = CreateDatabaseModel("TestDatabase",
            table => ConfigureTable(table, "dbo", "TestTable",
                column => ConfigureColumn(column, "Id", false, "int", 1),
                column => ConfigureColumn(column, "Tags", false, "nvarchar(4000)", 2).WithMaxLength(4000)));

        var generator = new ModelGenerator(NullLoggerFactory.Instance);

        var result = generator.Generate(generatorOptions, databaseModel);
        var entity = Assert.Single(result.Entities);
        var model = Assert.Single(entity.Models, m => m.ModelType == ModelType.Create);

        var validatorCode = new ValidatorClassTemplate(model, generatorOptions).WriteCode();
        Assert.Contains("RuleFor(p => p.Tags).NotNull();", validatorCode);
        Assert.DoesNotContain("RuleFor(p => p.Tags).NotEmpty();", validatorCode);
        Assert.DoesNotContain("RuleFor(p => p.Tags).MaximumLength", validatorCode);
    }

    [Fact]
    public void GenerateEntityBaseClassWithEntityVariables()
    {
        var generatorOptions = new GeneratorOptions();
        generatorOptions.Data.Entity.BaseClass = "IHaveIdentifier<{Entity.KeyType}>, INamed<{Entity.Name}>, ITable<{Table.Name}>";

        var databaseModel = CreateDatabaseModel("TestDatabase",
            table => ConfigureTable(table, "dbo", "Person",
                    column => ConfigureColumn(column, "Id", false, "int", 1),
                    column => ConfigureColumn(column, "Name", false, "varchar(50)", 2))
                .WithPrimaryKey("PK_Person", true, new ColumnReference { ColumnName = "Id" }),
            table => ConfigureTable(table, "dbo", "UserRole",
                    column => ConfigureColumn(column, "UserId", false, "int", 1),
                    column => ConfigureColumn(column, "RoleName", false, "varchar(50)", 2))
                .WithPrimaryKey("PK_UserRole", true,
                    new ColumnReference { ColumnName = "UserId" },
                    new ColumnReference { ColumnName = "RoleName" }));

        var generator = new ModelGenerator(NullLoggerFactory.Instance);

        var result = generator.Generate(generatorOptions, databaseModel);

        // variables are evaluated when the class is written
        var person = Assert.Single(result.Entities, e => e.EntityClass == "Person");

        generatorOptions.Variables.Set(person);
        var personCode = new EntityClassTemplate(person, generatorOptions).WriteCode();
        generatorOptions.Variables.Remove(person);

        Assert.Contains(": IHaveIdentifier<int>, INamed<Person>, ITable<Person>", personCode);

        var userRole = Assert.Single(result.Entities, e => e.EntityClass == "UserRole");

        generatorOptions.Variables.Set(userRole);
        var userRoleCode = new EntityClassTemplate(userRole, generatorOptions).WriteCode();
        generatorOptions.Variables.Remove(userRole);

        Assert.Contains(": IHaveIdentifier<(int, string)>, INamed<UserRole>, ITable<UserRole>", userRoleCode);
    }

    [Fact]
    public void GenerateModelBaseClassAndAttributesWithModelVariables()
    {
        var generatorOptions = new GeneratorOptions();
        generatorOptions.Model.Read.Generate = true;
        generatorOptions.Model.Read.BaseClass = "EntityReadModel<{Entity.KeyType}>, IModel<{Model.Name}>";
        generatorOptions.Model.Read.Attributes = "[Register<{Model.Name}>]";
        generatorOptions.Model.Read.Header = "// {Model.Name} for {Entity.Name}";
        generatorOptions.Model.Create.Generate = true;
        generatorOptions.Model.Mapper.Name = "{Entity.Name}{Mapper.Source}To{Mapper.Destination}";
        generatorOptions.Model.Mapper.Attributes = "[Register<IMapper<{Mapper.Source}, {Mapper.Destination}>>]";
        generatorOptions.Model.Validator.BaseClass = "AbstractValidator<{Model.Name}>";

        var databaseModel = CreateDatabaseModel("TestDatabase",
            table => ConfigureTable(table, "dbo", "Person",
                    column => ConfigureColumn(column, "Id", false, "int", 1),
                    column => ConfigureColumn(column, "Name", false, "varchar(50)", 2))
                .WithPrimaryKey("PK_Person", true, new ColumnReference { ColumnName = "Id" }));

        var generator = new ModelGenerator(NullLoggerFactory.Instance);

        var result = generator.Generate(generatorOptions, databaseModel);
        var entity = Assert.Single(result.Entities);
        var readModel = Assert.Single(entity.Models, m => m.ModelType == ModelType.Read);
        var createModel = Assert.Single(entity.Models, m => m.ModelType == ModelType.Create);

        generatorOptions.Variables.Set(entity);

        generatorOptions.Variables.Set(readModel);
        var modelCode = new ModelClassTemplate(readModel, generatorOptions).WriteCode();
        generatorOptions.Variables.Remove(readModel);

        generatorOptions.Variables.Set(createModel);
        var validatorCode = new ValidatorClassTemplate(createModel, generatorOptions).WriteCode();
        generatorOptions.Variables.Remove(createModel);

        var createMapper = Assert.Single(entity.Mappers, m => m.SourceClass == "PersonCreateModel" && m.DestinationClass == "Person");

        generatorOptions.Variables.Set(createMapper);
        var mapperCode = new MapperClassTemplate(createMapper, generatorOptions).WriteCode();
        generatorOptions.Variables.Remove(createMapper);

        generatorOptions.Variables.Remove(entity);

        Assert.StartsWith("// PersonReadModel for Person", modelCode);
        Assert.Contains("[Register<PersonReadModel>]", modelCode);
        Assert.Contains(": EntityReadModel<int>, IModel<PersonReadModel>", modelCode);
        Assert.Contains(": AbstractValidator<PersonCreateModel>", validatorCode);
        Assert.Equal("PersonPersonCreateModelToPerson", createMapper.MapperClass);
        Assert.Contains("[Register<IMapper<PersonCreateModel, Person>>]", mapperCode);
    }

    [Fact]
    public void GenerateMappersSeparatesModelMappers()
    {
        var generatorOptions = new GeneratorOptions();
        generatorOptions.Project.Namespace = "Tracker.Core";
        generatorOptions.Model.Shared.Namespace = "Tracker.Shared.Models";
        generatorOptions.Model.Read.Generate = true;
        generatorOptions.Model.Create.Generate = true;
        generatorOptions.Model.Update.Generate = true;
        generatorOptions.Model.Mapper.Generate = true;
        generatorOptions.Model.Mapper.ModelNamespace = "Tracker.Shared.Mapping";
        generatorOptions.Model.Mapper.InterfaceNamespace = "Tracker.Shared.Mapping";

        var databaseModel = CreateDatabaseModel("TestDatabase",
            table => ConfigureTable(table, "dbo", "TestTable",
                column => ConfigureColumn(column, "Id", false, "int", 1),
                column => ConfigureColumn(column, "Name", true, "varchar(50)", 2)));

        var generator = new ModelGenerator(NullLoggerFactory.Instance);
        var result = generator.Generate(generatorOptions, databaseModel);

        var entity = Assert.Single(result.Entities);

        var entityMappers = entity.Mappers.Where(m => m.MapperType == MapperType.Entity).ToList();
        var modelMappers = entity.Mappers.Where(m => m.MapperType == MapperType.Model).ToList();

        Assert.Equal(4, entityMappers.Count);
        Assert.All(entityMappers, m => Assert.Equal("Tracker.Core.Domain.Mapping", m.MapperNamespace));
        Assert.All(entityMappers, m => Assert.True(m.SourceClass == "TestTable" || m.DestinationClass == "TestTable"));

        Assert.Equal(
            [
                "TestTableReadModelToTestTableUpdateModelMapper",
                "TestTableReadModelToTestTableCreateModelMapper",
                "TestTableUpdateModelToTestTableCreateModelMapper"
            ],
            modelMappers.Select(m => m.MapperClass));
        Assert.All(modelMappers, m => Assert.Equal("Tracker.Shared.Mapping", m.MapperNamespace));

        // model to model mappers must not reference the entity namespace, for clients such as Blazor WebAssembly
        foreach (var mapper in modelMappers)
        {
            var mapperCode = new MapperClassTemplate(mapper, generatorOptions).WriteCode();

            Assert.DoesNotContain("Tracker.Core", mapperCode);
            Assert.Contains("using Tracker.Shared.Models;", mapperCode);
        }

        var readMapper = Assert.Single(entityMappers, m => m.DestinationClass == "TestTableReadModel");
        var readMapperCode = new MapperClassTemplate(readMapper, generatorOptions).WriteCode();

        // entities use the full name, the interface and model namespaces are imported
        Assert.DoesNotContain("using Tracker.Core.Data.Entities;", readMapperCode);
        Assert.Contains(": IMapper<Tracker.Core.Data.Entities.TestTable, TestTableReadModel>", readMapperCode);
        Assert.Contains("using Tracker.Shared.Mapping;", readMapperCode);
        Assert.Contains("using Tracker.Shared.Models;", readMapperCode);
    }

    [Fact]
    public void MapperOptionsUseNamespaceWhenModelNamespaceNotSet()
    {
        var generatorOptions = new GeneratorOptions();
        generatorOptions.Project.Namespace = "Tracker.Core";
        generatorOptions.Project.Directory = @"C:\Tracker.Core";

        var mapperOptions = generatorOptions.Model.Mapper;

        Assert.Equal("Tracker.Core.Domain.Mapping", mapperOptions.GetNamespace(MapperType.Model));
        Assert.Equal(@"C:\Tracker.Core\Domain\Mapping", mapperOptions.GetDirectory(MapperType.Model));

        mapperOptions.ModelNamespace = "Tracker.Shared.Mapping";
        mapperOptions.ModelDirectory = @"{Project.Directory}\..\Tracker.Shared\Mapping";

        Assert.Equal("Tracker.Core.Domain.Mapping", mapperOptions.GetNamespace(MapperType.Entity));
        Assert.Equal("Tracker.Shared.Mapping", mapperOptions.GetNamespace(MapperType.Model));
        Assert.Equal(@"C:\Tracker.Core\Domain\Mapping", mapperOptions.GetDirectory(MapperType.Entity));
        Assert.Equal(@"C:\Tracker.Core\..\Tracker.Shared\Mapping", mapperOptions.GetDirectory(MapperType.Model));
    }

    [Fact]
    public void GenerateMapperClass()
    {
        var generatorOptions = new GeneratorOptions();
        generatorOptions.Project.FileScopedNamespace = true;
        generatorOptions.Project.Nullable = true;

        var mapper = CreateStatusMapper();

        var mapperCode = new MapperClassTemplate(mapper, generatorOptions).WriteCode();

        // entities use the full name so an entity named Task doesn't conflict with System.Threading.Tasks.Task
        Assert.DoesNotContain("using Tracker.Data.Entities;", mapperCode);
        Assert.Contains("using Tracker.Domain.Models;", mapperCode);
        Assert.Contains("namespace Tracker.Domain.Mapping;", mapperCode);
        Assert.Contains("internal sealed class StatusToStatusReadModelMapper", mapperCode);
        Assert.DoesNotContain("partial", mapperCode);
        Assert.Contains(": IMapper<Tracker.Data.Entities.Status, StatusReadModel>", mapperCode);
        Assert.Contains("public StatusReadModel? Map(Tracker.Data.Entities.Status? source)", mapperCode);
        Assert.Contains("public void Map(Tracker.Data.Entities.Status source, StatusReadModel destination)", mapperCode);
        Assert.Contains("public IQueryable<StatusReadModel> ProjectTo(IQueryable<Tracker.Data.Entities.Status> source)", mapperCode);
        Assert.Contains("private static readonly Expression<Func<Tracker.Data.Entities.Status, StatusReadModel>> Projection = src => new StatusReadModel", mapperCode);

        // all using directives come before the namespace declaration
        var namespaceIndex = mapperCode.IndexOf("namespace ", StringComparison.Ordinal);
        Assert.True(mapperCode.LastIndexOf("using ", StringComparison.Ordinal) < namespaceIndex);
        Assert.Contains("return source.Select(Projection);", mapperCode);

        // only properties on both classes are mapped
        Assert.Contains("destination.Name = source.Name;", mapperCode);
        Assert.Contains("destination.@class = source.@class;", mapperCode);
        Assert.DoesNotContain("\n        destination.Id = source.Id;", mapperCode);
        Assert.Contains("// destination.PriorityName = source.Priority?.Name;", mapperCode);
        Assert.Contains("// PriorityName = src.Priority.Name,", mapperCode);
        Assert.Contains("Name = src.Name,", mapperCode);
        Assert.DoesNotContain("\n        Id = src.Id,", mapperCode);

        Assert.Contains("#region Generated Mappings", mapperCode);
        Assert.Contains("#region Generated Projections", mapperCode);

        Assert.DoesNotContain("Arbiter", mapperCode);
        Assert.DoesNotContain("AutoMapper", mapperCode);
        Assert.DoesNotContain("#nullable enable", mapperCode);
    }

    [Fact]
    public void GenerateMapperClassImportsInterfaceNamespace()
    {
        var generatorOptions = new GeneratorOptions();
        generatorOptions.Model.Mapper.InterfaceNamespace = "Tracker.Mapping";

        var mapper = CreateStatusMapper();

        var mapperCode = new MapperClassTemplate(mapper, generatorOptions).WriteCode();

        Assert.Contains("using Tracker.Mapping;", mapperCode);
        Assert.True(mapperCode.IndexOf("using Tracker.Mapping;", StringComparison.Ordinal) < mapperCode.IndexOf("namespace ", StringComparison.Ordinal));

        // the interface namespace isn't imported when it's the mapper namespace
        generatorOptions.Model.Mapper.InterfaceNamespace = mapper.MapperNamespace;
        mapperCode = new MapperClassTemplate(mapper, generatorOptions).WriteCode();

        Assert.DoesNotContain($"using {mapper.MapperNamespace};", mapperCode);
    }

    [Fact]
    public void GenerateMapperClassEnablesNullableWhenProjectDoesNot()
    {
        var generatorOptions = new GeneratorOptions();
        generatorOptions.Project.Nullable = false;

        var mapperCode = new MapperClassTemplate(CreateStatusMapper(), generatorOptions).WriteCode();
        var interfaceCode = new MapperInterfaceTemplate(generatorOptions).WriteCode();

        Assert.Contains("#nullable enable", mapperCode);
        Assert.Contains("#nullable enable", interfaceCode);
    }

    [Fact]
    public void GenerateMapperClassUsesFullNamesWhenClassNamesMatch()
    {
        var generatorOptions = new GeneratorOptions();

        var mapper = new Mapper
        {
            Entity = new Entity { EntityClass = "Status" },
            SourceNamespace = "Tracker.Data.Entities",
            SourceClass = "Status",
            DestinationNamespace = "Tracker.Domain.Models",
            DestinationClass = "Status",
            MapperNamespace = "Tracker.Domain.Mapping",
            MapperClass = "StatusMapper"
        };

        var mapperCode = new MapperClassTemplate(mapper, generatorOptions).WriteCode();

        Assert.Contains(": IMapper<global::Tracker.Data.Entities.Status, global::Tracker.Domain.Models.Status>", mapperCode);
        Assert.Contains("var destination = new global::Tracker.Domain.Models.Status();", mapperCode);
        Assert.DoesNotContain("using Tracker.Data.Entities;", mapperCode);
    }

    [Fact]
    public void GenerateMapperClassRegenerationKeepsCustomMappings()
    {
        var generatorOptions = new GeneratorOptions();
        generatorOptions.Project.FileScopedNamespace = true;

        var mapper = CreateStatusMapper();
        var originalCode = new MapperClassTemplate(mapper, generatorOptions).WriteCode().ReplaceLineEndings("\n");

        // custom mappings written outside the generated regions, below the example comments
        var customCode = originalCode
            .Replace(
                "        // add custom mappings below, outside the generated region, so they are kept on regeneration\n",
                "        // add custom mappings below, outside the generated region, so they are kept on regeneration\n        destination.Id = source.Id;\n")
            .Replace(
                "        // keep them in sync with Map, and use only expressions the database provider can translate\n",
                "        // keep them in sync with Map, and use only expressions the database provider can translate\n        Id = src.Id,\n");

        Assert.Contains("\n        destination.Id = source.Id;", customCode);
        Assert.Contains("\n        Id = src.Id,", customCode);

        // a column is added to the table
        var property = new Property { PropertyName = "DisplayOrder", SystemType = typeof(int) };
        mapper.SourceProperties.Add(property);
        mapper.DestinationProperties.Add(property);

        var outputCode = new MapperClassTemplate(mapper, generatorOptions).WriteCode().ReplaceLineEndings("\n");
        var mergedCode = new RegionReplace().MergeContent(customCode, outputCode);

        Assert.Contains("destination.DisplayOrder = source.DisplayOrder;", mergedCode);
        Assert.Contains("DisplayOrder = src.DisplayOrder,", mergedCode);
        Assert.Contains("\n        destination.Id = source.Id;", mergedCode);
        Assert.Contains("\n        Id = src.Id,", mergedCode);
        Assert.Contains("// add custom mappings below", mergedCode);
        Assert.Contains("// add custom projections below", mergedCode);
    }

    [Fact]
    public void GenerateMapperInterface()
    {
        var generatorOptions = new GeneratorOptions();
        generatorOptions.Project.FileScopedNamespace = true;
        generatorOptions.Model.Mapper.InterfaceNamespace = "Tracker.Domain.Mapping";

        var interfaceCode = new MapperInterfaceTemplate(generatorOptions).WriteCode();

        Assert.Contains("namespace Tracker.Domain.Mapping;", interfaceCode);
        Assert.Contains("public interface IMapper<in TSource, TDestination>", interfaceCode);
        Assert.Contains("[return: NotNullIfNotNull(nameof(source))]", interfaceCode);
        Assert.Contains("TDestination? Map(TSource? source);", interfaceCode);
        Assert.Contains("void Map(TSource source, TDestination destination);", interfaceCode);
        Assert.Contains("IQueryable<TDestination> ProjectTo(IQueryable<TSource> source);", interfaceCode);
    }

    [Fact]
    public void GenerateMapperClassCustomizeCommentMatchesSource()
    {
        var generatorOptions = new GeneratorOptions();

        var entity = new Entity { EntityNamespace = "Tracker.Data.Entities", EntityClass = "Status" };

        var createMapper = new Mapper
        {
            Entity = entity,
            MapperType = MapperType.Entity,
            SourceNamespace = "Tracker.Domain.Models",
            SourceClass = "StatusCreateModel",
            DestinationNamespace = "Tracker.Data.Entities",
            DestinationClass = "Status",
            MapperNamespace = "Tracker.Domain.Mapping",
            MapperClass = "StatusCreateModelToStatusMapper"
        };

        var modelMapper = new Mapper
        {
            Entity = entity,
            MapperType = MapperType.Model,
            SourceNamespace = "Tracker.Domain.Models",
            SourceClass = "StatusReadModel",
            DestinationNamespace = "Tracker.Domain.Models",
            DestinationClass = "StatusUpdateModel",
            MapperNamespace = "Tracker.Domain.Mapping",
            MapperClass = "StatusReadModelToStatusUpdateModelMapper"
        };

        // a model source has no navigation properties to denormalize from
        foreach (var mapper in new[] { createMapper, modelMapper })
        {
            var mapperCode = new MapperClassTemplate(mapper, generatorOptions).WriteCode();

            Assert.Contains("// e.g. destination.Id = source.Id;", mapperCode);
            Assert.Contains("// e.g. Id = src.Id,", mapperCode);
            Assert.DoesNotContain("PriorityName", mapperCode);
        }
    }

    [Theory]
    [InlineData("EntityBase<Guid>", "System")]
    [InlineData("IdentityDbContext<User, Role, Guid>", "System")]
    [InlineData("[Serializable]", "System")]
    [InlineData("List<string?>", "System.Collections.Generic")]
    [InlineData("System.Guid", null)]
    [InlineData("AbstractValidator<StatusModel>", null)]
    [InlineData("[RegisterSingleton]", null)]
    [InlineData(null, null)]
    public void GetDefaultNamespaces(string? code, string? expected)
    {
        var namespaces = code.GetDefaultNamespaces().ToList();

        if (expected == null)
            Assert.Empty(namespaces);
        else
            Assert.Equal([expected], namespaces);
    }

    [Fact]
    public void GenerateTemplatesOnlyImportUsedNamespaces()
    {
        var generatorOptions = new GeneratorOptions();
        generatorOptions.Project.Namespace = "Tracker.Core";
        generatorOptions.Data.Query.Generate = true;
        generatorOptions.Model.Read.Generate = true;
        generatorOptions.Model.Validator.Generate = true;
        generatorOptions.Model.Mapper.Generate = true;
        generatorOptions.Model.Mapper.InterfaceNamespace = "Tracker.Core.Domain";

        var databaseModel = CreateDatabaseModel("TestDatabase",
            table => ConfigureTable(table, "dbo", "TestTable",
                column => ConfigureColumn(column, "Id", false, "int", 1),
                column => ConfigureColumn(column, "Name", true, "varchar(50)", 2)));

        var generator = new ModelGenerator(NullLoggerFactory.Instance);
        var result = generator.Generate(generatorOptions, databaseModel);
        var entity = Assert.Single(result.Entities);
        var readModel = Assert.Single(entity.Models);
        var readMapper = Assert.Single(entity.Mappers);

        generatorOptions.Variables.Set(entity);

        var contextCode = new DataContextTemplate(result, generatorOptions).WriteCode();
        var mappingCode = new MappingClassTemplate(entity, generatorOptions).WriteCode();
        var queryCode = new QueryExtensionTemplate(entity, generatorOptions).WriteCode();

        generatorOptions.Variables.Set(readModel);
        var validatorCode = new ValidatorClassTemplate(readModel, generatorOptions).WriteCode();
        generatorOptions.Variables.Remove(readModel);

        generatorOptions.Variables.Set(readMapper);
        var mapperCode = new MapperClassTemplate(readMapper, generatorOptions).WriteCode();
        generatorOptions.Variables.Remove(readMapper);

        generatorOptions.Variables.Remove(entity);

        Assert.DoesNotContain("using System;", contextCode);
        Assert.DoesNotContain("using Microsoft.EntityFrameworkCore.Metadata;", contextCode);
        Assert.Contains("using Microsoft.EntityFrameworkCore;", contextCode);

        Assert.DoesNotContain("using System;", mappingCode);
        Assert.DoesNotContain("using System.Collections.Generic;", mappingCode);
        Assert.Contains("using Microsoft.EntityFrameworkCore.Metadata.Builders;", mappingCode);

        Assert.DoesNotContain("using System.Collections.Generic;", queryCode);
        Assert.DoesNotContain("using System.Threading.Tasks;", queryCode);
        Assert.Contains("using System.Threading;", queryCode);

        Assert.DoesNotContain("using System;", validatorCode);
        Assert.Contains("using FluentValidation;", validatorCode);
        Assert.Contains("using Tracker.Core.Domain.Models;", validatorCode);

        // the interface is in a parent namespace of the mapper, so it's already in scope
        Assert.DoesNotContain("using Tracker.Core.Domain;", mapperCode);
        Assert.Contains("using Tracker.Core.Domain.Models;", mapperCode);
    }

    [Fact]
    public void GenerateTemplatesImportNamespacesUsedByOptions()
    {
        var generatorOptions = new GeneratorOptions();
        generatorOptions.Data.Context.BaseClass = "IdentityDbContext<User, Role, Guid>";
        generatorOptions.Model.Read.Generate = true;
        generatorOptions.Model.Validator.Generate = true;
        generatorOptions.Model.Validator.BaseClass = "EntityValidator<{Model.Name}, Guid>";

        var databaseModel = CreateDatabaseModel("TestDatabase",
            table => ConfigureTable(table, "dbo", "TestTable",
                column => ConfigureColumn(column, "Id", false, "int", 1)));

        var generator = new ModelGenerator(NullLoggerFactory.Instance);
        var result = generator.Generate(generatorOptions, databaseModel);
        var entity = Assert.Single(result.Entities);
        var readModel = Assert.Single(entity.Models);

        var contextCode = new DataContextTemplate(result, generatorOptions).WriteCode();

        generatorOptions.Variables.Set(entity);
        generatorOptions.Variables.Set(readModel);
        var validatorCode = new ValidatorClassTemplate(readModel, generatorOptions).WriteCode();
        generatorOptions.Variables.Remove(readModel);
        generatorOptions.Variables.Remove(entity);

        Assert.Contains("using System;", contextCode);
        Assert.Contains("using System;", validatorCode);
    }

    [Fact]
    public void GenerateEntityInitializesCollectionNavigationsWithList()
    {
        var generatorOptions = new GeneratorOptions();

        var status = new Entity { EntityNamespace = "Tracker.Data.Entities", EntityClass = "Status", TableName = "Status" };
        var task = new Entity { EntityNamespace = "Tracker.Data.Entities", EntityClass = "Task", TableName = "Task" };

        status.Relationships.Add(new Relationship
        {
            Entity = status,
            PropertyName = "Tasks",
            Cardinality = Cardinality.Many,
            PrimaryEntity = task,
            PrimaryPropertyName = "Status",
            PrimaryCardinality = Cardinality.One
        });

        var entityCode = new EntityClassTemplate(status, generatorOptions).WriteCode();

        // HashSet<T> would use the entity's own equality, EF Core requires reference equality for navigations
        Assert.Contains("Tasks = new List<Task>();", entityCode);
        Assert.Contains("public virtual ICollection<Task> Tasks { get; set; }", entityCode);
        Assert.DoesNotContain("HashSet", entityCode);
    }

    [Fact]
    public void GenerateTemplatesDoNotWritePartialClasses()
    {
        var generatorOptions = new GeneratorOptions();
        generatorOptions.Data.Query.Generate = true;
        generatorOptions.Model.Read.Generate = true;
        generatorOptions.Model.Validator.Generate = true;
        generatorOptions.Model.Mapper.Generate = true;

        var databaseModel = CreateDatabaseModel("TestDatabase",
            table => ConfigureTable(table, "dbo", "TestTable",
                column => ConfigureColumn(column, "Id", false, "int", 1),
                column => ConfigureColumn(column, "Name", true, "varchar(50)", 2)));

        var generator = new ModelGenerator(NullLoggerFactory.Instance);
        var result = generator.Generate(generatorOptions, databaseModel);
        var entity = Assert.Single(result.Entities);
        var readModel = Assert.Single(entity.Models);
        var readMapper = Assert.Single(entity.Mappers);

        generatorOptions.Variables.Set(entity);
        generatorOptions.Variables.Set(readModel);
        generatorOptions.Variables.Set(readMapper);

        string[] code =
        [
            new DataContextTemplate(result, generatorOptions).WriteCode(),
            new EntityClassTemplate(entity, generatorOptions).WriteCode(),
            new MappingClassTemplate(entity, generatorOptions).WriteCode(),
            new QueryExtensionTemplate(entity, generatorOptions).WriteCode(),
            new ModelClassTemplate(readModel, generatorOptions).WriteCode(),
            new ValidatorClassTemplate(readModel, generatorOptions).WriteCode(),
            new MapperClassTemplate(readMapper, generatorOptions).WriteCode(),
            new MapperInterfaceTemplate(generatorOptions).WriteCode()
        ];

        Assert.All(code, c => Assert.DoesNotContain("partial", c));
    }

    private static Mapper CreateStatusMapper()
    {
        var id = new Property { PropertyName = "Id", SystemType = typeof(int) };
        var name = new Property { PropertyName = "Name", SystemType = typeof(string) };
        var keyword = new Property { PropertyName = "class", SystemType = typeof(string) };

        return new Mapper
        {
            Entity = new Entity { EntityNamespace = "Tracker.Data.Entities", EntityClass = "Status" },
            MapperType = MapperType.Entity,
            SourceNamespace = "Tracker.Data.Entities",
            SourceClass = "Status",
            SourceProperties = [id, name, keyword],
            DestinationNamespace = "Tracker.Domain.Models",
            DestinationClass = "StatusReadModel",
            DestinationProperties = [name, keyword],
            MapperNamespace = "Tracker.Domain.Mapping",
            MapperClass = "StatusToStatusReadModelMapper"
        };
    }

    [Fact]
    public void GenerateValidatorUsesNotNullForRequiredStrings()
    {
        var generatorOptions = new GeneratorOptions();
        generatorOptions.Model.Create.Generate = true;
        generatorOptions.Model.Validator.Generate = true;

        var databaseModel = CreateDatabaseModel("TestDatabase",
            table => ConfigureTable(table, "dbo", "TestTable",
                column => ConfigureColumn(column, "Id", false, "int", 1),
                column => ConfigureColumn(column, "Name", false, "varchar(50)", 2).WithMaxLength(50),
                column => ConfigureColumn(column, "Description", true, "varchar(50)", 3).WithMaxLength(50)));

        var generator = new ModelGenerator(NullLoggerFactory.Instance);

        var result = generator.Generate(generatorOptions, databaseModel);
        var entity = Assert.Single(result.Entities);
        var model = Assert.Single(entity.Models, m => m.ModelType == ModelType.Create);

        var validatorCode = new ValidatorClassTemplate(model, generatorOptions).WriteCode();
        Assert.Contains("RuleFor(p => p.Name).NotNull();", validatorCode);
        Assert.Contains("RuleFor(p => p.Name).MaximumLength(50);", validatorCode);
        Assert.DoesNotContain("NotEmpty()", validatorCode);
        Assert.DoesNotContain("RuleFor(p => p.Description).NotNull();", validatorCode);
    }

    [Fact]
    public void GenerateModelXmlDocumentation()
    {
        var generatorOptions = new GeneratorOptions();
        generatorOptions.Model.Read.Document = true;

        var entity = new Entity
        {
            EntityClass = "Order&Item",
            TableName = "Order<Items>",
            IsView = true
        };
        var model = new Model
        {
            Entity = entity,
            ModelType = ModelType.Read,
            ModelNamespace = "TestDatabase.Domain.Models",
            ModelClass = "OrderItemReadModel"
        };
        model.Properties.Add(new Property
        {
            PropertyName = "Title",
            ColumnName = "Title & Subtitle",
            SystemType = typeof(string),
            SystemTypeName = string.Empty,
            IsNullable = false
        });

        var modelCode = new ModelClassTemplate(model, generatorOptions).WriteCode();

        Assert.Contains("/// Represents a read model for the <c>Order&amp;Item</c> entity mapped to the <c>Order&lt;Items&gt;</c> view.", modelCode);
        Assert.Contains("/// Gets or sets the <c>Title</c> value mapped from the <c>Title &amp; Subtitle</c> column.", modelCode);
        Assert.Contains("/// The <c>Title</c> model value.", modelCode);
    }

    [Fact]
    public void GenerateModelPropertyAttributes()
    {
        var generatorOptions = new GeneratorOptions();

        var entity = new Entity
        {
            EntityClass = "OrderItem",
            TableName = "OrderItems"
        };
        var model = new Model
        {
            Entity = entity,
            ModelType = ModelType.Read,
            ModelNamespace = "TestDatabase.Domain.Models",
            ModelClass = "OrderItemReadModel"
        };
        model.Properties.Add(new Property
        {
            PropertyName = "Title",
            ColumnName = "Title",
            SystemType = typeof(string),
            SystemTypeName = string.Empty,
            IsNullable = false
        });
        model.Properties.Add(new Property
        {
            PropertyName = "Quantity",
            ColumnName = "Quantity",
            SystemType = typeof(int),
            SystemTypeName = string.Empty,
            IsNullable = false
        });
        model.PropertyAttributes["Title"] = ["[Required]"];

        var modelCode = new ModelClassTemplate(model, generatorOptions).WriteCode();

        var attributeIndex = modelCode.IndexOf("[Required]", StringComparison.Ordinal);
        var titleIndex = modelCode.IndexOf("public string Title { get; set; }", StringComparison.Ordinal);
        var quantityIndex = modelCode.IndexOf("public int Quantity { get; set; }", StringComparison.Ordinal);

        Assert.True(attributeIndex >= 0);
        Assert.True(titleIndex > attributeIndex);
        Assert.True(quantityIndex > titleIndex);
        Assert.DoesNotContain("[Required]\r\n        public int Quantity", modelCode);
    }

    [Fact]
    public void GenerateEntityXmlDocumentation()
    {
        var generatorOptions = new GeneratorOptions();
        generatorOptions.Data.Entity.Document = true;

        var entity = new Entity
        {
            EntityNamespace = "TestDatabase.Data.Entities",
            EntityClass = "OrderItem",
            TableSchema = "Sales&Archive",
            TableName = "Order<Items>"
        };
        var userIdProperty = new Property
        {
            PropertyName = "UserId",
            ColumnName = "User & Owner Id",
            SystemType = typeof(Guid),
            SystemTypeName = string.Empty,
            IsNullable = false
        };
        entity.Properties.Add(userIdProperty);
        entity.Relationships.Add(new Relationship
        {
            Entity = entity,
            PropertyName = "User",
            Cardinality = Cardinality.One,
            PrimaryEntity = new Entity
            {
                EntityNamespace = entity.EntityNamespace,
                EntityClass = "User"
            },
            Properties = new global::EntityFrameworkCore.Generator.Metadata.Generation.PropertyCollection([userIdProperty])
        });
        entity.Relationships.Add(new Relationship
        {
            Entity = entity,
            PropertyName = "OrderLines",
            Cardinality = Cardinality.Many,
            PrimaryEntity = new Entity
            {
                EntityNamespace = entity.EntityNamespace,
                EntityClass = "OrderLine"
            }
        });

        var entityCode = new EntityClassTemplate(entity, generatorOptions).WriteCode();

        Assert.Contains("/// Represents the <c>OrderItem</c> entity mapped to the <c>Sales&amp;Archive.Order&lt;Items&gt;</c> table.", entityCode);
        Assert.Contains("/// Initializes a new instance of the <see cref=\"OrderItem\"/> class and its collection navigation properties.", entityCode);
        Assert.Contains("/// Gets or sets the <c>UserId</c> value mapped to the <c>User &amp; Owner Id</c> column.", entityCode);
        Assert.Contains("/// The <c>UserId</c> entity value.", entityCode);
        Assert.Contains("/// Gets or sets the related <see cref=\"User\" /> entity.", entityCode);
        Assert.Contains("/// <seealso cref=\"UserId\" />", entityCode);
        Assert.Contains("/// Gets or sets the related <see cref=\"OrderLine\" /> entity collection.", entityCode);
    }

    [Fact]
    public void GenerateDataContextXmlDocumentation()
    {
        var generatorOptions = new GeneratorOptions();
        generatorOptions.Data.Context.Document = true;

        var entityContext = new EntityContext
        {
            ContextNamespace = "TestDatabase.Data",
            ContextClass = "TestDatabaseContext",
            DatabaseName = "Test & Reporting"
        };
        entityContext.Entities.Add(new Entity
        {
            ContextProperty = "OrderItems",
            EntityNamespace = "TestDatabase.Data.Entities",
            EntityClass = "OrderItem",
            MappingNamespace = "TestDatabase.Data.Mapping",
            MappingClass = "OrderItemMap",
            TableSchema = "Sales&Archive",
            TableName = "Order<Items>"
        });

        var contextCode = new DataContextTemplate(entityContext, generatorOptions).WriteCode();

        Assert.Contains("/// Represents a session with the <c>Test &amp; Reporting</c> database and provides access to generated entity sets.", contextCode);
        Assert.Contains("/// <param name=\"options\">The options used to configure this <see cref=\"DbContext\" /> instance.</param>", contextCode);
        Assert.Contains("/// Gets or sets the <see cref=\"DbSet{TEntity}\" /> for <see cref=\"TestDatabase.Data.Entities.OrderItem\" /> entities mapped to the <c>Sales&amp;Archive.Order&lt;Items&gt;</c> table.", contextCode);
        Assert.Contains("/// The <c>OrderItems</c> entity set.", contextCode);
        Assert.Contains("/// Configures entity mappings for the generated model.", contextCode);
        Assert.Contains("/// <param name=\"modelBuilder\">The builder used to configure the generated entity model.</param>", contextCode);
    }

    [Fact]
    public void GenerateMapperXmlDocumentation()
    {
        var generatorOptions = new GeneratorOptions();
        generatorOptions.Model.Mapper.Document = true;

        var mapper = new Mapper
        {
            Entity = new Entity { EntityClass = "OrderItem" },
            SourceNamespace = "TestDatabase.Data.Entities",
            SourceClass = "OrderItem",
            DestinationNamespace = "TestDatabase.Domain.Models",
            DestinationClass = "OrderItemReadModel",
            MapperNamespace = "TestDatabase.Domain.Mapping",
            MapperClass = "OrderItemToOrderItemReadModelMapper"
        };

        var mapperCode = new MapperClassTemplate(mapper, generatorOptions).WriteCode();

        Assert.Contains("/// Maps <see cref=\"TestDatabase.Data.Entities.OrderItem\" /> instances to <see cref=\"TestDatabase.Domain.Models.OrderItemReadModel\" /> instances.", mapperCode);
        Assert.Contains("/// <inheritdoc />", mapperCode);
    }

    [Fact]
    public void GenerateMappingXmlDocumentation()
    {
        var generatorOptions = new GeneratorOptions();
        generatorOptions.Data.Mapping.Document = true;

        var entity = new Entity
        {
            EntityNamespace = "TestDatabase.Data.Entities",
            EntityClass = "OrderItem",
            MappingNamespace = "TestDatabase.Data.Mapping",
            MappingClass = "OrderItemMap",
            TableSchema = "Sales&Archive",
            TableName = "Order<Items>"
        };
        entity.Properties.Add(new Property
        {
            PropertyName = "UserId",
            ColumnName = "User & Owner Id",
            SystemType = typeof(Guid),
            SystemTypeName = string.Empty,
            IsNullable = false,
            IsPrimaryKey = true
        });

        var mappingCode = new MappingClassTemplate(entity, generatorOptions).WriteCode();

        Assert.Contains("/// Configures Entity Framework Core mapping for the <see cref=\"TestDatabase.Data.Entities.OrderItem\" /> entity mapped to the <c>Sales&amp;Archive.Order&lt;Items&gt;</c> table.", mappingCode);
        Assert.Contains("/// Configures the table, key, property, and relationship mappings for <see cref=\"TestDatabase.Data.Entities.OrderItem\" />.", mappingCode);
        Assert.Contains("/// <param name=\"builder\">The builder used to configure <see cref=\"TestDatabase.Data.Entities.OrderItem\" />.</param>", mappingCode);
        Assert.Contains("/// Contains table mapping constants for <see cref=\"TestDatabase.Data.Entities.OrderItem\" />.", mappingCode);
        Assert.Contains("/// The database schema name for <see cref=\"TestDatabase.Data.Entities.OrderItem\" />.", mappingCode);
        Assert.Contains("/// The database table name for <see cref=\"TestDatabase.Data.Entities.OrderItem\" />.", mappingCode);
        Assert.Contains("/// Contains column name constants for <see cref=\"TestDatabase.Data.Entities.OrderItem\" /> properties.", mappingCode);
        Assert.Contains("/// The <c>User &amp; Owner Id</c> column name for <see cref=\"TestDatabase.Data.Entities.OrderItem.UserId\" />.", mappingCode);
    }

    [Fact]
    public void GenerateMappingUsesGeneratedConstants()
    {
        var generatorOptions = new GeneratorOptions();
        var entity = CreateTemporalEntity();

        var mappingCode = NormalizeWhitespace(new MappingClassTemplate(entity, generatorOptions).WriteCode());

        Assert.Contains("builder.ToTable(Table.Name, Table.Schema);", mappingCode);
        Assert.Contains("builder.Property(t => t.Id) .IsRequired() .HasColumnName(Columns.Id) .HasColumnType(\"int\");", mappingCode);
        Assert.Contains("public const string Schema = \"dbo\";", mappingCode);
        Assert.Contains("public const string Name = \"Task\";", mappingCode);
        Assert.Contains("public const string Id = \"Id\";", mappingCode);
        Assert.DoesNotContain("HasColumnName(\"", mappingCode);
        Assert.DoesNotContain("ToTable(\"", mappingCode);
    }

    [Fact]
    public void GenerateMappingTemporalUsesHistoryConstants()
    {
        var generatorOptions = new GeneratorOptions();
        generatorOptions.Data.Mapping.Document = true;

        var entity = CreateTemporalEntity();

        var mappingCode = NormalizeWhitespace(new MappingClassTemplate(entity, generatorOptions).WriteCode());

        Assert.Contains("temporalBuilder .UseHistoryTable(Table.HistoryTable, Table.HistorySchema);", mappingCode);
        Assert.Contains("temporalBuilder .HasPeriodStart(t => t.ValidFrom) .HasColumnName(Columns.ValidFrom);", mappingCode);
        Assert.Contains("temporalBuilder .HasPeriodEnd(t => t.ValidTo) .HasColumnName(Columns.ValidTo);", mappingCode);
        Assert.Contains("public const string HistorySchema = \"History\";", mappingCode);
        Assert.Contains("public const string HistoryTable = \"TaskHistory\";", mappingCode);
        Assert.Contains("/// The temporal history table schema name for <see cref=\"TestDatabase.Data.Entities.Task\" />.", mappingCode);
        Assert.Contains("/// The temporal history table name for <see cref=\"TestDatabase.Data.Entities.Task\" />.", mappingCode);
    }

    [Fact]
    public void GenerateMappingTemporalWithoutHistorySchema()
    {
        var generatorOptions = new GeneratorOptions();

        var entity = CreateTemporalEntity();
        entity.TemporalTableSchema = null;

        var mappingCode = NormalizeWhitespace(new MappingClassTemplate(entity, generatorOptions).WriteCode());

        Assert.Contains("temporalBuilder .UseHistoryTable(Table.HistoryTable);", mappingCode);
        Assert.Contains("public const string HistoryTable = \"TaskHistory\";", mappingCode);
        Assert.DoesNotContain("HistorySchema", mappingCode);
    }

    [Fact]
    public void GenerateMappingNonTemporalOmitsHistoryConstants()
    {
        var generatorOptions = new GeneratorOptions();

        var entity = CreateTemporalEntity();
        entity.TemporalTableName = null;

        var mappingCode = new MappingClassTemplate(entity, generatorOptions).WriteCode();

        Assert.DoesNotContain("IsTemporal", mappingCode);
        Assert.DoesNotContain("HistoryTable", mappingCode);
        Assert.DoesNotContain("HistorySchema", mappingCode);
    }

    [Fact]
    public void GenerateMappingTemporalResolvesRenamedPeriodProperties()
    {
        var generatorOptions = new GeneratorOptions();

        var entity = CreateTemporalEntity();

        // simulate a property rename synchronized from existing source
        entity.Properties.ByColumn("ValidFrom")!.PropertyName = "PeriodStart";
        entity.Properties.ByColumn("ValidTo")!.PropertyName = "PeriodEnd";

        var mappingCode = NormalizeWhitespace(new MappingClassTemplate(entity, generatorOptions).WriteCode());

        Assert.Contains("temporalBuilder .HasPeriodStart(t => t.PeriodStart) .HasColumnName(Columns.PeriodStart);", mappingCode);
        Assert.Contains("temporalBuilder .HasPeriodEnd(t => t.PeriodEnd) .HasColumnName(Columns.PeriodEnd);", mappingCode);
        Assert.Contains("public const string PeriodStart = \"ValidFrom\";", mappingCode);
        Assert.Contains("public const string PeriodEnd = \"ValidTo\";", mappingCode);
    }

    [Fact]
    public void GenerateMappingRoundTripsThroughMappingParser()
    {
        var generatorOptions = new GeneratorOptions();

        var entity = CreateTemporalEntity();
        entity.Properties.ByColumn("ValidFrom")!.PropertyName = "PeriodStart";

        var mappingCode = new MappingClassTemplate(entity, generatorOptions).WriteCode();

        var parser = new MappingParser(NullLoggerFactory.Instance);
        var parsed = parser.ParseCode(mappingCode);

        Assert.NotNull(parsed);
        Assert.Equal("TaskMap", parsed.MappingClass);
        Assert.Equal("Task", parsed.EntityClass);
        Assert.Equal("Task", parsed.TableName);
        Assert.Equal("dbo", parsed.TableSchema);

        Assert.Contains(parsed.Properties, p => p.ColumnName == "Id" && p.PropertyName == "Id");
        Assert.Contains(parsed.Properties, p => p.ColumnName == "ValidFrom" && p.PropertyName == "PeriodStart");
        Assert.Contains(parsed.Properties, p => p.ColumnName == "ValidTo" && p.PropertyName == "ValidTo");
    }

    private static Entity CreateTemporalEntity()
    {
        var entity = new Entity
        {
            EntityNamespace = "TestDatabase.Data.Entities",
            EntityClass = "Task",
            MappingNamespace = "TestDatabase.Data.Mapping",
            MappingClass = "TaskMap",
            TableSchema = "dbo",
            TableName = "Task",
            TemporalTableSchema = "History",
            TemporalTableName = "TaskHistory",
            TemporalStartColumn = "ValidFrom",
            TemporalStartProperty = "ValidFrom",
            TemporalEndColumn = "ValidTo",
            TemporalEndProperty = "ValidTo"
        };

        entity.Properties.Add(new Property
        {
            Entity = entity,
            PropertyName = "Id",
            ColumnName = "Id",
            NativeType = "int",
            SystemType = typeof(int),
            SystemTypeName = "int",
            IsNullable = false,
            IsPrimaryKey = true
        });

        foreach (var column in new[] { "ValidFrom", "ValidTo" })
        {
            entity.Properties.Add(new Property
            {
                Entity = entity,
                PropertyName = column,
                ColumnName = column,
                NativeType = "datetime2",
                SystemType = typeof(DateTime),
                SystemTypeName = "DateTime",
                IsNullable = false,
                IsComputed = true
            });
        }

        return entity;
    }

    [Fact]
    public void GenerateValidatorXmlDocumentation()
    {
        var generatorOptions = new GeneratorOptions();
        generatorOptions.Model.Validator.Document = true;

        var entity = new Entity
        {
            EntityNamespace = "TestDatabase.Data.Entities",
            EntityClass = "OrderItem",
            TableSchema = "Sales&Archive",
            TableName = "Order<Items>"
        };
        var model = new Model
        {
            Entity = entity,
            ModelType = ModelType.Create,
            ModelNamespace = "TestDatabase.Domain.Models",
            ModelClass = "OrderItemCreateModel",
            ValidatorNamespace = "TestDatabase.Domain.Validation",
            ValidatorClass = "OrderItemCreateModelValidator"
        };

        var validatorCode = new ValidatorClassTemplate(model, generatorOptions).WriteCode();

        Assert.Contains("/// Defines FluentValidation rules for the <see cref=\"TestDatabase.Domain.Models.OrderItemCreateModel\" /> create model for the <c>OrderItem</c> entity mapped to the <c>Sales&amp;Archive.Order&lt;Items&gt;</c> table.", validatorCode);
        Assert.Contains("/// Initializes a new instance of the <see cref=\"TestDatabase.Domain.Validation.OrderItemCreateModelValidator\"/> class and configures validation rules for <see cref=\"TestDatabase.Domain.Models.OrderItemCreateModel\" />.", validatorCode);
    }

    [Fact]
    public void GenerateQueryExtensionXmlDocumentation()
    {
        var generatorOptions = new GeneratorOptions();
        generatorOptions.Data.Query.Document = true;
        generatorOptions.Data.Query.Namespace = "TestDatabase.Data.Queries";

        var entity = new Entity
        {
            EntityNamespace = "TestDatabase.Data.Entities",
            EntityClass = "OrderItem",
            TableSchema = "Sales&Archive",
            TableName = "Order<Items>"
        };
        var userIdProperty = new Property
        {
            PropertyName = "UserId",
            ColumnName = "User & Owner Id",
            SystemType = typeof(Guid),
            SystemTypeName = string.Empty,
            IsNullable = false
        };
        entity.Properties.Add(userIdProperty);
        entity.Methods.Add(new Method
        {
            Entity = entity,
            NameSuffix = "ByUserId",
            SourceName = "IX_Order<UserId>",
            IsIndex = true,
            Properties = new global::EntityFrameworkCore.Generator.Metadata.Generation.PropertyCollection([userIdProperty])
        });
        entity.Methods.Add(new Method
        {
            Entity = entity,
            NameSuffix = "ByUserIdUnique",
            SourceName = "UX_Order<UserId>",
            IsUnique = true,
            Properties = new global::EntityFrameworkCore.Generator.Metadata.Generation.PropertyCollection([userIdProperty])
        });

        var queryCode = new QueryExtensionTemplate(entity, generatorOptions).WriteCode();

        Assert.Contains("/// Provides query extension methods for <see cref=\"TestDatabase.Data.Entities.OrderItem\" /> entities mapped to the <c>Sales&amp;Archive.Order&lt;Items&gt;</c> table.", queryCode);
        Assert.Contains("/// Filters <see cref=\"TestDatabase.Data.Entities.OrderItem\" /> entities by <c>UserId</c>.", queryCode);
        Assert.Contains("/// <param name=\"queryable\">The source query for <see cref=\"TestDatabase.Data.Entities.OrderItem\" /> entities.</param>", queryCode);
        Assert.Contains("/// <param name=\"userId\">The value to match against <see cref=\"TestDatabase.Data.Entities.OrderItem.UserId\" /> mapped to the <c>User &amp; Owner Id</c> column.</param>", queryCode);
        Assert.Contains("/// <returns>An <see cref=\"IQueryable{T}\" /> of <see cref=\"TestDatabase.Data.Entities.OrderItem\" /> entities matching the specified values.</returns>", queryCode);
        Assert.Contains("/// Gets the <see cref=\"TestDatabase.Data.Entities.OrderItem\" /> entity matching the unique index <c>UX_Order&lt;UserId&gt;</c>.", queryCode);
        Assert.Contains("/// <param name=\"cancellationToken\">A <see cref=\"CancellationToken\" /> to observe while waiting for the operation to complete.</param>", queryCode);
        Assert.Contains("/// <returns>A task that represents the asynchronous operation. The task result contains the matching <see cref=\"TestDatabase.Data.Entities.OrderItem\" /> entity, or <see langword=\"null\" /> if no match is found.</returns>", queryCode);
    }

    private static DatabaseModel CreateDatabaseModel(
        string databaseName,
        params Action<TableBuilder>[] configureTables)
    {
        return CreateDatabaseModel(databaseName, "SqlServer", "dbo", configureTables);
    }

    private static DatabaseModel CreateDatabaseModel(
        string databaseName,
        string provider,
        string defaultSchema,
        params Action<TableBuilder>[] configureTables)
    {
        var builder = new DatabaseModelBuilder()
            .WithProvider(provider)
            .WithDatabaseName(databaseName)
            .WithDefaultSchemaName(defaultSchema);

        foreach (var configureTable in configureTables)
            builder.AddTable(configureTable);

        return builder.Build();
    }

    private static DatabaseModel CreateViewDatabaseModel(params (string Schema, string Name)[] views)
    {
        var builder = new DatabaseModelBuilder()
            .WithProvider("SqlServer")
            .WithDatabaseName("TestDatabase")
            .WithDefaultSchemaName("dbo");

        foreach (var (schema, name) in views)
        {
            builder.AddView(view => ConfigureView(view, schema, name,
                column => ConfigureColumn(column, "Id", false, "int", 1),
                column => ConfigureColumn(column, "Name", true, "varchar(50)", 2)));
        }

        return builder.Build();
    }

    private static TableBuilder ConfigureTable(
        TableBuilder builder,
        string schema,
        string tableName,
        params Func<ColumnBuilder, ColumnBuilder>[] configureColumns)
    {
        builder.WithQualifiedName(schema, tableName);

        foreach (var configureColumn in configureColumns)
            builder.AddColumn(column => configureColumn(column));

        return builder;
    }

    private static ViewBuilder ConfigureView(
        ViewBuilder builder,
        string schema,
        string viewName,
        params Func<ColumnBuilder, ColumnBuilder>[] configureColumns)
    {
        builder.WithQualifiedName(schema, viewName);

        foreach (var configureColumn in configureColumns)
            builder.AddColumn(column => configureColumn(column));

        return builder;
    }

    private static ColumnBuilder ConfigureColumn(
        ColumnBuilder builder,
        string name,
        bool isNullable,
        string nativeTypeName,
        int ordinalPosition)
    {
        var (dbType, systemType) = GetTypeMapping(nativeTypeName);

        return builder
            .WithName(name)
            .WithOrdinalPosition(ordinalPosition)
            .WithIsNullable(isNullable)
            .WithDbType(dbType)
            .WithNativeTypeName(nativeTypeName)
            .WithSystemType(systemType);
    }

    private static (DbType DbType, Type SystemType) GetTypeMapping(string nativeTypeName)
    {
        return nativeTypeName switch
        {
            "int" => (DbType.Int32, typeof(int)),
            "varchar(50)" => (DbType.String, typeof(string)),
            "rowversion" => (DbType.Binary, typeof(byte[])),
            "geometry" => (DbType.Object, typeof(object)),
            "dbo.StringList" => (DbType.Object, typeof(object)),
            "text[]" => (DbType.Object, typeof(string[])),
            "json" => (DbType.String, typeof(string)),
            "nvarchar(4000)" => (DbType.String, typeof(string)),
            _ => throw new ArgumentOutOfRangeException(nameof(nativeTypeName), nativeTypeName, "Unsupported test column type.")
        };
    }

    private static string NormalizeWhitespace(string value)
        => System.Text.RegularExpressions.Regex.Replace(value, @"\s+", " ");

}
