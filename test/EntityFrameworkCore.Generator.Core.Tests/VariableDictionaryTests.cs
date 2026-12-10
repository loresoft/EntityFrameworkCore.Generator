using System;

using EntityFrameworkCore.Generator.Extensions;
using EntityFrameworkCore.Generator.Metadata.Generation;

using Xunit;

namespace EntityFrameworkCore.Generator.Core.Tests;

public class VariableDictionaryTests
{
    [Fact]
    public void Evaluation()
    {
        var dictionary = new VariableDictionary();

        dictionary.Set("Database.Name", "Tester");
        dictionary.Set("Project.Namespace", "{Database.Name}.Core");

        var result = dictionary.Get("Project.Namespace");
        Assert.Equal("Tester.Core", result);
    }

    [Fact]
    public void NestedEvaluation()
    {
        var dictionary = new VariableDictionary();

        dictionary.Set("Database.Name", "Tester");
        dictionary.Set("Project.Name", "{Database.Name}");
        dictionary.Set("Project.Namespace", "{Database.Name}.Core");
        dictionary.Set("Entity.Namespace", "{Project.Namespace}.Data");

        var result = dictionary.Get("Entity.Namespace");
        Assert.Equal("Tester.Core.Data", result);
    }

    [Fact]
    public void MissingVariable()
    {
        var dictionary = new VariableDictionary();

        dictionary.Set("Project.Namespace", "{Database.Name}.Core");

        var result = dictionary.Get("Project.Namespace");
        Assert.Equal(".Core", result);
    }

    [Fact]
    public void FormatExceptionWithNoEndFormatBrace()
    {
        var dictionary = new VariableDictionary();

        dictionary.Set("Database.Name", "Tester");
        dictionary.Set("Project.Namespace", "{Database.Name.Core");

        Action action = () => dictionary.Get("Project.Namespace");
        Assert.Throws<FormatException>(action);
    }


    [Fact]
    public void FormatExceptionWithEscapedEndFormatBrace()
    {
        var dictionary = new VariableDictionary();

        dictionary.Set("Database.Name", "Tester");
        dictionary.Set("Project.Namespace", "{Database.Name}}.Core");

        Action action = () => dictionary.Get("Project.Namespace");
        Assert.Throws<FormatException>(action);
    }


    [Fact]
    public void EvaluationWithEscapedBrace()
    {
        var dictionary = new VariableDictionary();

        dictionary.Set("Database.Name", "Tester");
        dictionary.Set("Project.Namespace", "{{{Database.Name}.Core}}");

        var result = dictionary.Get("Project.Namespace");
        Assert.Equal("{Tester.Core}", result);
    }

    [Fact]
    public void InfiniteLoop()
    {
        var dictionary = new VariableDictionary();

        dictionary.Set("Database.Name", "{Project.Name}");
        dictionary.Set("Project.Name", "{Database.Name}");
        dictionary.Set("Project.Namespace", "{Database.Name}.Core");

        var result = dictionary.Get("Project.Namespace");
        Assert.Equal(".Core", result);
    }

    [Fact]
    public void EntityPluralName()
    {
        var dictionary = new VariableDictionary();
        dictionary.Set("Project.Directory", @"c:\projects\tester");

        var entity = new Entity
        {
            TableName = "Person",
            TableSchema = "dbo",
            EntityClass = "Person",
            EntityPlural = "People"
        };

        dictionary.Set(entity);

        Assert.Equal("Person", dictionary.Get(VariableConstants.EntityName));
        Assert.Equal("People", dictionary.Get(VariableConstants.EntityPlural));
        Assert.Equal(@"c:\projects\tester\Domain\People\Models", dictionary.Evaluate(@"{Project.Directory}\Domain\{Entity.Plural}\Models"));

        dictionary.Remove(entity);

        Assert.Null(dictionary.Get(VariableConstants.EntityName));
        Assert.Null(dictionary.Get(VariableConstants.EntityPlural));
    }

    [Fact]
    public void EntityKeyTypeSingleKey()
    {
        var dictionary = new VariableDictionary();

        var entity = new Entity { EntityClass = "Person" };
        entity.Properties.Add(new Property { PropertyName = "Id", SystemType = typeof(int), SystemTypeName = "int", IsPrimaryKey = true });
        entity.Properties.Add(new Property { PropertyName = "Name", SystemType = typeof(string), SystemTypeName = "string", IsPrimaryKey = false });

        dictionary.Set(entity);

        Assert.Equal("int", dictionary.Get(VariableConstants.EntityKeyType));
        Assert.Equal("EntityReadModel<int>", dictionary.Evaluate("EntityReadModel<{Entity.KeyType}>"));

        dictionary.Remove(entity);

        Assert.Null(dictionary.Get(VariableConstants.EntityKeyType));
    }

    [Fact]
    public void EntityKeyTypeFallsBackToSystemType()
    {
        var dictionary = new VariableDictionary();

        var entity = new Entity { EntityClass = "Person" };
        entity.Properties.Add(new Property { PropertyName = "Id", SystemType = typeof(Guid), IsPrimaryKey = true });

        dictionary.Set(entity);

        Assert.Equal(typeof(Guid).ToType(), dictionary.Get(VariableConstants.EntityKeyType));
    }

    [Fact]
    public void EntityKeyTypeCompositeKey()
    {
        var dictionary = new VariableDictionary();

        var entity = new Entity { EntityClass = "UserRole" };
        entity.Properties.Add(new Property { PropertyName = "UserId", SystemType = typeof(int), SystemTypeName = "int", IsPrimaryKey = true });
        entity.Properties.Add(new Property { PropertyName = "RoleName", SystemType = typeof(string), SystemTypeName = "string", IsPrimaryKey = true });

        dictionary.Set(entity);

        Assert.Equal("(int, string)", dictionary.Get(VariableConstants.EntityKeyType));
    }

    [Fact]
    public void EntityKeyTypeNoKey()
    {
        var dictionary = new VariableDictionary();

        var entity = new Entity { EntityClass = "PersonView" };
        entity.Properties.Add(new Property { PropertyName = "Name", SystemType = typeof(string), SystemTypeName = "string" });

        dictionary.Set(entity);

        Assert.Null(dictionary.Get(VariableConstants.EntityKeyType));
        Assert.Equal("Base<>", dictionary.Evaluate("Base<{Entity.KeyType}>"));
    }
}
