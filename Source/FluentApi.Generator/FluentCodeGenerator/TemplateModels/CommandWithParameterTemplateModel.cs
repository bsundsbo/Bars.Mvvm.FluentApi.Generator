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

        // Nullable or oblivious reference types and Nullable<T> accept null, while non-nullable reference
        // types in an annotated library and other value types don't.
        var parameterType = commandParameterProperty.Type;
        ParameterAcceptsNull = parameterType.IsReferenceType
            ? parameterType.NullableAnnotation != NullableAnnotation.NotAnnotated
            : parameterType.OriginalDefinition.SpecialType == SpecialType.System_Nullable_T;
    }

    /// <summary>
    /// Whether the command parameter accepts <c>null</c>, so it can be an optional parameter defaulting to <c>null</c>.
    /// </summary>
    public bool ParameterAcceptsNull { get; init; }

    /// <summary>
    /// Property name of the command parameter that will be assigned in the extension method.
    /// </summary>
    public string? ParameterPropertyName { get; init; }

    /// <summary>
    /// Type of the command parameter property, including nullable annotation when available.
    /// </summary>
    public string ParameterPropertyType { get; init; }

    /// <inheritdoc />
    public override string Render() => ParameterAcceptsNull
        ? RenderWithOptionalParameter()
        : base.Render() + "\n\n" + RenderWithRequiredParameter();

    private string RenderWithOptionalParameter() => $$"""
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

    // The method without a command parameter is the base property template
    private string RenderWithRequiredParameter() => $$"""
            /// <inheritdoc cref="{{ClassName}}.{{PropertyName}}"/>
            /// <param name="target">The instance to manipulate</param>
            /// <param name="{{ParameterName.TrimStart('@')}}">The value to assign to the property.</param>
            /// <param name="commandParameter">The command parameter for the ICommand.</param>
            /// <returns>The incoming <paramref name="target" /> to chain calls.</returns>
            public static {{ClassName}} With{{PropertyName}}(this {{ClassName}} target, {{PropertyType}} {{ParameterName}}, {{ParameterPropertyType}} commandParameter)
            {
                target.{{PropertyName}} = {{ParameterName}};
                target.{{ParameterPropertyName}} = commandParameter;
                return target;
            }
        """;
}
