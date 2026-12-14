using EntityFrameworkCore.Generator.Metadata.Parsing;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace EntityFrameworkCore.Generator.Parsing;

public class MappingVisitor : CSharpSyntaxWalker
{
    private readonly Dictionary<string, string> _constants = new(StringComparer.Ordinal);

    private ParsedProperty? _currentProperty;
    private ParsedRelationship? _currentRelationship;


    public MappingVisitor()
    {
        MappingBaseType = "IEntityTypeConfiguration";
    }

    public string MappingBaseType { get; set; }

    public ParsedEntity? ParsedEntity { get; set; }


    public override void VisitClassDeclaration(ClassDeclarationSyntax node)
    {
        ParseClassNames(node);
        ParseConstants(node);
        base.VisitClassDeclaration(node);
    }

    public override void VisitInvocationExpression(InvocationExpressionSyntax node)
    {

        var methodName = ParseMethodName(node);

        switch (methodName)
        {
            case "HasConstraintName":
                ParseConstraintName(node);
                break;
            case "HasForeignKey":
                ParseForeignKey(node);
                break;
            case "WithMany":
            case "WithOne":
                ParseWithMany(node);
                break;
            case "HasMany":
            case "HasOne":
                ParseHasOne(node);
                break;
            case "HasColumnName":
                ParseColumnName(node);
                break;
            case "Property":
            case "HasPeriodStart":
            case "HasPeriodEnd":
                ParseProperty(node);
                break;
            case "ToTable":
            case "ToView":
                ParseTable(node);
                break;
        }

        base.VisitInvocationExpression(node);
    }


    private static string ParseMethodName(InvocationExpressionSyntax node)
    {
        var memberAccess = node
            .ChildNodes()
            .OfType<MemberAccessExpressionSyntax>()
            .FirstOrDefault();

        if (memberAccess == null)
            return string.Empty;

        var methodName = memberAccess
            .ChildNodes()
            .OfType<IdentifierNameSyntax>()
            .Select(s => s.Identifier.ValueText)
            .LastOrDefault();

        return methodName ?? string.Empty;
    }

    private static string? ParseLambaExpression(InvocationExpressionSyntax node)
    {
        if (node == null)
            return null;

        var lambaExpression = node
            .ArgumentList
            .DescendantNodes()
            .OfType<LambdaExpressionSyntax>()
            .FirstOrDefault();

        if (lambaExpression == null)
            return null;

        var simpleExpression = lambaExpression
            .ChildNodes()
            .OfType<MemberAccessExpressionSyntax>()
            .FirstOrDefault();

        if (simpleExpression == null)
            return null;

        var propertyName = simpleExpression
            .ChildNodes()
            .OfType<IdentifierNameSyntax>()
            .Select(s => s.Identifier.ValueText)
            .LastOrDefault();

        return propertyName;
    }

    private List<string>? ParseLambdaExpressionForAnonymousObject(InvocationExpressionSyntax node)
    {
        if (node == null)
            return null;

        var lambdaExpression = node
            .ArgumentList
            .DescendantNodes()
            .OfType<LambdaExpressionSyntax>()
            .FirstOrDefault();

        if (lambdaExpression == null)
            return null;

        var anonymousObject = lambdaExpression
            .ChildNodes()
            .OfType<AnonymousObjectCreationExpressionSyntax>()
            .FirstOrDefault();

        if (anonymousObject == null)
            return null;

        return anonymousObject
            .ChildNodes()
            .OfType<AnonymousObjectMemberDeclaratorSyntax>()
            .Select(declarator => declarator
                .ChildNodes()
                .OfType<MemberAccessExpressionSyntax>()
                .FirstOrDefault())
            .OfType<MemberAccessExpressionSyntax>()
            .Select(memberAccess => memberAccess
                .ChildNodes()
                .OfType<IdentifierNameSyntax>()
                .Select(identifier => identifier.Identifier.ValueText)
                .LastOrDefault())
            .OfType<string>()
            .ToList();
    }

    private void ParseHasOne(InvocationExpressionSyntax node)
    {
        if (node == null || ParsedEntity == null)
            return;

        _currentRelationship ??= new ParsedRelationship();

        var propertyName = ParseLambaExpression(node);
        if (!string.IsNullOrEmpty(propertyName))
            _currentRelationship.PropertyName = propertyName;

        // add and reset current relationship
        if (_currentRelationship.IsValid())
            ParsedEntity.Relationships.Add(_currentRelationship);

        _currentRelationship = null;
    }

    private void ParseWithMany(InvocationExpressionSyntax node)
    {
        if (node == null || ParsedEntity == null)
            return;

        var propertyName = ParseLambaExpression(node);
        if (string.IsNullOrEmpty(propertyName))
            return;

        _currentRelationship ??= new ParsedRelationship();
        _currentRelationship.PrimaryPropertyName = propertyName;
    }

    private void ParseForeignKey(InvocationExpressionSyntax node)
    {
        if (node == null || ParsedEntity == null)
            return;

        List<string>? propertyNames = null;
        if (ParseLambaExpression(node) is string propertyName && !string.IsNullOrEmpty(propertyName))
            propertyNames = [propertyName];
        else
            propertyNames = ParseLambdaExpressionForAnonymousObject(node);

        if (propertyNames == null)
            return;

        _currentRelationship ??= new ParsedRelationship();
        _currentRelationship.Properties.AddRange(propertyNames);
    }

    private void ParseConstraintName(InvocationExpressionSyntax node)
    {
        if (node == null || ParsedEntity == null)
            return;

        var constraitName = node
            .ArgumentList
            .DescendantNodes()
            .OfType<LiteralExpressionSyntax>()
            .Select(t => t.Token.ValueText)
            .FirstOrDefault();

        _currentRelationship ??= new ParsedRelationship();
        _currentRelationship.RelationshipName = constraitName;
    }


    private void ParseProperty(InvocationExpressionSyntax node)
    {
        if (node == null || _currentProperty == null || ParsedEntity == null)
            return;

        var propertyName = ParseLambaExpression(node);
        if (!string.IsNullOrEmpty(propertyName))
            _currentProperty.PropertyName = propertyName;

        // add and reset current property
        if (_currentProperty.IsValid())
            ParsedEntity.Properties.Add(_currentProperty);

        _currentProperty = null;
    }

    private void ParseColumnName(InvocationExpressionSyntax node)
    {
        if (node == null || ParsedEntity == null)
            return;

        var columnName = node.ArgumentList.Arguments.Count > 0
            ? ResolveString(node.ArgumentList.Arguments[0].Expression)
            : null;

        if (string.IsNullOrEmpty(columnName))
            return;

        _currentProperty = new ParsedProperty { ColumnName = columnName };
    }

    private void ParseTable(InvocationExpressionSyntax node)
    {
        if (node == null || ParsedEntity == null)
            return;

        // only direct arguments; nested builder lambdas (e.g. IsTemporal with UseHistoryTable) are not the table name
        var arguments = node
            .ArgumentList
            .Arguments
            .Select(a => ResolveString(a.Expression))
            .ToList();

        if (arguments.Count == 0 || arguments[0] is not { Length: > 0 } tableName)
            return;

        ParsedEntity.TableName = tableName;

        if (arguments.Count >= 2 && !string.IsNullOrEmpty(arguments[1]))
            ParsedEntity.TableSchema = arguments[1];
    }

    private void ParseConstants(ClassDeclarationSyntax node)
    {
        // collect string constants from nested types, e.g. Table.Name and Columns.Id in the Generated Constants region
        foreach (var nestedType in node.Members.OfType<TypeDeclarationSyntax>())
        {
            var typeName = nestedType.Identifier.ValueText;

            var fields = nestedType.Members
                .OfType<FieldDeclarationSyntax>()
                .Where(f => f.Modifiers.Any(SyntaxKind.ConstKeyword));

            foreach (var field in fields)
            {
                foreach (var variable in field.Declaration.Variables)
                {
                    if (variable.Initializer?.Value is LiteralExpressionSyntax literal
                        && literal.IsKind(SyntaxKind.StringLiteralExpression))
                    {
                        _constants[$"{typeName}.{variable.Identifier.ValueText}"] = literal.Token.ValueText;
                    }
                }
            }
        }
    }

    private string? ResolveString(ExpressionSyntax expression)
    {
        switch (expression)
        {
            case LiteralExpressionSyntax literal when literal.IsKind(SyntaxKind.StringLiteralExpression):
                return literal.Token.ValueText;

            case MemberAccessExpressionSyntax memberAccess:
                // supports Columns.Id as well as qualified TaskMap.Columns.Id
                var typeName = memberAccess.Expression switch
                {
                    MemberAccessExpressionSyntax parent => parent.Name.Identifier.ValueText,
                    SimpleNameSyntax simpleName => simpleName.Identifier.ValueText,
                    _ => null
                };

                if (typeName == null)
                    return null;

                return _constants.TryGetValue($"{typeName}.{memberAccess.Name.Identifier.ValueText}", out var value)
                    ? value
                    : null;

            default:
                return null;
        }
    }

    private void ParseClassNames(ClassDeclarationSyntax node)
    {
        if (node == null)
            return;

        var baseType = node.BaseList
            ?.DescendantNodes()
            .OfType<GenericNameSyntax>()
            .FirstOrDefault(t => t.Identifier.ValueText == MappingBaseType);

        if (baseType == null)
            return;

        var firstArgument = baseType
            .TypeArgumentList
            .Arguments
            .FirstOrDefault();

        if (firstArgument == null)
            return;

        // last identifier is class name
        var entityClass = firstArgument
            .DescendantNodesAndSelf()
            .OfType<IdentifierNameSyntax>()
            .Select(s => s.Identifier.ValueText)
            .LastOrDefault();

        var mappingClass = node.Identifier.Text;

        if (string.IsNullOrEmpty(entityClass) || string.IsNullOrEmpty(mappingClass))
            return;

        if (ParsedEntity == null)
            ParsedEntity = new ParsedEntity();

        ParsedEntity.MappingClass = mappingClass;
        ParsedEntity.EntityClass = entityClass;
    }
}
