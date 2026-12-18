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
        PropertyNameSingular = ToSingular(PropertyName);

        // Without a known plural suffix the singular method is an overload of the plural method, and the
        // parameter gets a generic name rather than the plural name.
        ParameterNameSingular = PropertyNameSingular == PropertyName
            ? "item"
            : ToParameterName(PropertyNameSingular);
    }

    /// <summary>
    /// Get the singular form of an English plural <paramref name="name"/>, such as Items, Categories and Boxes.
    /// </summary>
    /// <param name="name">The plural name.</param>
    /// <returns>The singular name, or <paramref name="name"/> if it has no known plural suffix.</returns>
    internal static string ToSingular(string name)
    {
        if (name.Length > 3 && name.EndsWith("ies"))
        {
            return name.Substring(0, name.Length - 3) + "y";
        }

        if (name.EndsWith("sses") || name.EndsWith("xes") || name.EndsWith("zes") || name.EndsWith("ches") || name.EndsWith("shes"))
        {
            return name.Substring(0, name.Length - 2);
        }

        if (name.Length > 1 && name.EndsWith("s") && !name.EndsWith("ss"))
        {
            return name.Substring(0, name.Length - 1);
        }

        return name;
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
            /// <param name="{{ParameterName.TrimStart('@')}}">The items to add to <see cref="{{ClassName}}.{{PropertyName}}" />.</param>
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
            /// <param name="{{ParameterNameSingular.TrimStart('@')}}">Add a single item to <see cref="{{ClassName}}.{{PropertyName}}" />.</param>
            /// <returns>The incoming <paramref name="target" /> to chain calls.</returns>
            public static {{ClassName}} With{{PropertyNameSingular}}(this {{ClassName}} target, {{TypeArgument}} {{ParameterNameSingular}})
            {
                target.{{PropertyName}}.Add({{ParameterNameSingular}});
                return target;
            }
        """;
}
