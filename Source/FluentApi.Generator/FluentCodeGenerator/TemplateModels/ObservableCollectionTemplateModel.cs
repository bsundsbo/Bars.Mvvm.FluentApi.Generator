using Microsoft.CodeAnalysis;

namespace Bars.Mvvm.FluentApi.Generator.Extensions.Models;

/// <summary>
/// Model used for generating ObservableCollection properties.
/// </summary>
internal record ObservableCollectionTemplateModel : PropertyTemplateModel
{
    public ObservableCollectionTemplateModel(INamedTypeSymbol classSymbol,
        IPropertySymbol property,
        ITypeSymbol? typeArgument)
        : base(classSymbol, property)
    {
        TypeArgument = typeArgument;
        ParameterNameSingular = ParameterName.Substring(0, ParameterName.Length - 1);
        PropertyNameSingular = PropertyName.Substring(0, ParameterName.Length - 1);
    }

    /// <summary>
    /// Singular version of the property name.
    /// </summary>
    public string PropertyNameSingular { get; set; }

    /// <summary>
    /// Singular version of the parameter name.
    /// </summary>
    public string ParameterNameSingular { get; init; }

    /// <summary>
    /// The T of the ObservableCollection{T} collection.
    /// </summary>
    public ITypeSymbol? TypeArgument { get; set; }

    /// <inheritdoc />
    public override string Render() => $$"""
            /// <inheritdoc cref="{{ClassName}}.{{PropertyName}}"/>
            /// <param name="target">The instance to manipulate</param>
            /// <param name="{{ParameterName}}">The items to add to <see cref="{{ClassName}}.{{PropertyName}}" />.</param>
            /// <returns>The incoming <paramref name="target" /> to chain calls.</returns>
            public static {{ClassName}} With{{PropertyName}}(this {{ClassName}} target, IEnumerable<{{TypeArgument}}> {{ParameterName}})
            {
                if ({{ParameterName}} is null)
                {
                    throw new ArgumentNullException(nameof({{ParameterName}}));
                }

                foreach (var item in {{ParameterName}})
                {
                    target.{{PropertyName}}.Add(item);
                }

                return target;
            }

            /// <inheritdoc cref="{{ClassName}}.{{PropertyName}}"/>
            /// <param name="target">The instance to manipulate</param>
            /// <param name="{{ParameterNameSingular}}">Add a single item to <see cref="{{ClassName}}.{{PropertyName}}" />.</param>
            /// <returns>The incoming <paramref name="target" /> to chain calls.</returns>
            public static {{ClassName}} With{{PropertyNameSingular}}(this {{ClassName}} target, {{TypeArgument}} {{ParameterNameSingular}})
            {
                target.{{PropertyName}}.Add({{ParameterNameSingular}});
                return target;
            }
        """;
}
