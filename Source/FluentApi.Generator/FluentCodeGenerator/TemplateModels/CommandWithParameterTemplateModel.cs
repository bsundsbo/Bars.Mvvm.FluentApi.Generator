using Microsoft.CodeAnalysis;

namespace Bars.Mvvm.FluentApi.Generator.Extensions.Models;

/// <summary>
/// This class represents a template model for a command with a parameter
/// to assign the command parameter with the command.
/// </summary>
internal record CommandWithParameterTemplateModel : PropertyTemplateModel
{
    public CommandWithParameterTemplateModel(INamedTypeSymbol classSymbol,
        IPropertySymbol property,
        IPropertySymbol commandParameterProperty)
        : base(classSymbol, property)
    {
        ParameterPropertyName = commandParameterProperty.Name;
        ParameterPropertyType = commandParameterProperty.Type.ToString();
    }

    /// <summary>
    /// Property name of the command parameter that will be assigned in the extension method.
    /// </summary>
    public string? ParameterPropertyName { get; init; }

    /// <summary>
    /// Type of the command parameter property, including nullable annotation when available.
    /// </summary>
    public string ParameterPropertyType { get; init; }

    /// <inheritdoc />
    public override string Render() => $$"""
            /// <inheritdoc cref="{{ClassName}}.{{PropertyName}}"/>
            /// <param name="target">The instance to manipulate</param>
            /// <param name="{{ParameterName.TrimStart('@')}}">The value to assign to the property.</param>
            /// <param name="commandParameter">The optional command parameter for the ICommand.</param>
            /// <returns>The incoming <paramref name="target" /> to chain calls.</returns>
            public static {{ClassName}} With{{PropertyName}}(this {{ClassName}} target, {{PropertyType}} {{ParameterName}}, {{ParameterPropertyType}} commandParameter = null)
            {
                target.{{PropertyName}} = {{ParameterName}};
                target.{{ParameterPropertyName}} = commandParameter;
                return target;
            }
        """;
}
