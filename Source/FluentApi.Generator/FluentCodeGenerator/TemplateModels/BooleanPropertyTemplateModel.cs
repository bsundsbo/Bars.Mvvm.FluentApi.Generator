using Microsoft.CodeAnalysis;

namespace Bars.Mvvm.FluentApi.Generator.Extensions.Models;

/// <summary>
/// This class represents the backing properties for rendering proper values to
/// the template for boolean properties where the value defaults to true.
/// </summary>
internal record BooleanPropertyTemplateModel : PropertyTemplateModel
{
    public BooleanPropertyTemplateModel(INamedTypeSymbol classSymbol,
        IPropertySymbol propertySymbol)
        : base(classSymbol, propertySymbol)
    {
    }

    /// <inheritdoc />
    public override string Render() => $$"""
            /// <inheritdoc cref="{{ClassName}}.{{PropertyName}}"/>
            /// <param name="target">The instance to manipulate</param>
            /// <param name="{{ParameterName.TrimStart('@')}}">The value to assign to the property.</param>
            /// <returns>The incoming <paramref name="target" /> to chain calls.</returns>
            public static {{ClassName}} With{{PropertyName}}(this {{ClassName}} target, bool {{ParameterName}} = true)
            {
                target.{{PropertyName}} = {{ParameterName}};
                return target;
            }
        """;
}
