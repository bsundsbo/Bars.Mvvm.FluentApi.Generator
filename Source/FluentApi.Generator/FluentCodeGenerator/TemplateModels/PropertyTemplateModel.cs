using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using System.Linq;

namespace Bars.Mvvm.FluentApi.Generator.Extensions.Models;

/// <summary>
/// Base model for specific property template models. All these properties are used in various templates when generating code.
/// </summary>
internal record PropertyTemplateModel : IExtensionPropertyTemplateModel
{
    public PropertyTemplateModel(INamedTypeSymbol classSymbol, IPropertySymbol propertySymbol)
    {
        PropertyName = propertySymbol.Name;
        PropertyType = propertySymbol.Type.ToString();
        ParameterName = ToParameterName(PropertyName);
        ClassName = classSymbol.Name;
        NamespaceName = classSymbol.ContainingNamespace.ToDisplayString();
        var obsoleteAttribute = propertySymbol.GetAttributes()
            .FirstOrDefault(a => a.AttributeClass?.ToDisplayString() == "System.ObsoleteAttribute");
        IsObsolete = obsoleteAttribute != null;
    }

    /// <inheritdoc />
    public bool IsObsolete { get; }

    /// <summary>
    /// Namespace name of the class that contains the class where the property is declared.
    /// </summary>
    public string NamespaceName { get; }

    /// <summary>
    /// Class declaring the property.
    /// </summary>
    public string ClassName { get; }

    /// <summary>
    /// Formatted parameter name for the property, which is <see cref="PropertyName"/> in camel case.
    /// </summary>
    public string ParameterName { get; }

    /// <summary>
    /// Type of the property.
    /// </summary>
    public string PropertyType { get; }

    /// <summary>
    /// Name of the property generating extension method for.
    /// </summary>
    public string PropertyName { get; }

    /// <inheritdoc />
    public virtual string Render() => $$"""
            /// <inheritdoc cref="{{ClassName}}.{{PropertyName}}"/>
            /// <param name="target">The instance to manipulate</param>
            /// <param name="{{ParameterName.TrimStart('@')}}">The value to assign to the property.</param>
            /// <returns>The incoming <paramref name="target" /> to chain calls.</returns>
            public static {{ClassName}} With{{PropertyName}}(this {{ClassName}} target, {{PropertyType}} {{ParameterName}})
            {
                target.{{PropertyName}} = {{ParameterName}};
                return target;
            }
        """;

    /// <summary>
    /// Name of the extension method receiver in every template, which a parameter name must not repeat.
    /// </summary>
    private const string _targetParameterName = "target";

    /// <summary>
    /// Get <paramref name="name"/> in camel case as a valid parameter name, escaping C# keywords such as <c>class</c>,
    /// and renaming names used by the templates themselves, such as <c>target</c>.
    /// </summary>
    /// <param name="name">The name to convert, typically a property name.</param>
    /// <returns>The parameter name.</returns>
    internal static string ToParameterName(string name)
    {
        var parameterName = char.ToLowerInvariant(name[0]) + name.Substring(1);
        if (parameterName == _targetParameterName)
        {
            return parameterName + "Value";
        }

        return SyntaxFacts.GetKeywordKind(parameterName) == SyntaxKind.None
            ? parameterName
            : "@" + parameterName;
    }

    public override string ToString()
    {
        return $"{nameof(NamespaceName)}: {NamespaceName}, {nameof(ClassName)}: {ClassName}, {nameof(ParameterName)}: {ParameterName}, {nameof(PropertyType)}: {PropertyType}, {nameof(PropertyName)}: {PropertyName}, {nameof(IsObsolete)}: {IsObsolete}";
    }
}