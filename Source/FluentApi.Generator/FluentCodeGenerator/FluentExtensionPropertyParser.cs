using Bars.Mvvm.FluentApi.Generator.Extensions.Models;
using Bars.Mvvm.FluentApi.Generator.Models;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;

namespace Bars.Mvvm.FluentApi.Generator.Extensions;

/// <summary>
/// Helper class for processing properties to generate code for.
/// </summary>
internal class FluentExtensionPropertyParser
{
    private const string _commandParameterSuffix = "CommandParameter";
    private const string _commandSuffix = "Command";
    private const string _observableCollectionTypeName = "ObservableCollection";
    private const string _objectModelNamespaceName = "System.Collections.ObjectModel";

    /// <summary>
    /// Get template models for all public properties of a class.
    /// </summary>
    /// <param name="classSymbol"></param>
    /// <returns></returns>
    public List<IExtensionTemplateModel> GetPropertyTemplateModels(INamedTypeSymbol? classSymbol)
    {
        if (classSymbol == null)
        {
            return [];
        }

        var properties = GetPublicProperties(classSymbol);

        List<IPropertySymbol> commandParameterProperties = [];
        commandParameterProperties.AddRange(properties.FindAll(p => p.Name.EndsWith(_commandParameterSuffix)));

        var propertyModels = new List<IExtensionTemplateModel>();
        foreach (var property in properties)
        {
            var propertyModel = GetPropertyModel(classSymbol, property, commandParameterProperties);
            if (propertyModel != null)
            {
                propertyModels.Add(propertyModel);
            }
        }

        // A property with the singular name of a collection already gets a With{Singular} method,
        // so the collection's method adding a single item would clash with it.
        var assignedPropertyNames = new HashSet<string>(propertyModels
            .OfType<PropertyTemplateModel>()
            .Where(m => m is not ObservableCollectionTemplateModel)
            .Select(m => m.PropertyName));
        for (var i = 0; i < propertyModels.Count; i++)
        {
            if (propertyModels[i] is ObservableCollectionTemplateModel collectionModel
                && assignedPropertyNames.Contains(collectionModel.PropertyNameSingular))
            {
                propertyModels[i] = collectionModel with { IncludeSingular = false };
            }
        }

        if (classSymbol.AllInterfaces.Any(i => i.Name == "IHasVariantImages"))
        {
            var model = new HasVariantImageTemplateModel(classSymbol.Name);
            propertyModels.Add(model);
        }

        return propertyModels.Distinct().ToList();
    }

    private static EquatableList<IPropertySymbol> GetPublicProperties(INamedTypeSymbol classSymbol)
    {
        var properties = new EquatableList<IPropertySymbol>();

        // Types are walked from most derived to base, so a property that is overridden or hidden
        // by a derived class is represented only by the most derived declaration.
        var propertyNames = new HashSet<string>();
        var currentType = classSymbol;
        while (currentType != null)
        {
            properties.AddRange(currentType.GetMembers()
                .OfType<IPropertySymbol>()
                .Where(p => p is {DeclaredAccessibility: Accessibility.Public, IsStatic: false, IsIndexer: false}
                            && propertyNames.Add(p.Name)));

            currentType = currentType.BaseType; // Move to the base type
        }

        return properties;
    }

    private static PropertyTemplateModel? GetPropertyModel(INamedTypeSymbol classSymbol,
        IPropertySymbol property,
        List<IPropertySymbol> commandParameterProperties)
    {
        // The generated extension methods read and assign the property, so both accessors must be public
        var isAssignable = property is
        {
            GetMethod.DeclaredAccessibility: Accessibility.Public,
            SetMethod: {DeclaredAccessibility: Accessibility.Public, IsInitOnly: false},
        };

        // Name excludes the nullable annotation, which would otherwise be appended for e.g. ICommand?
        if (isAssignable && property.Type.Name.EndsWith(_commandSuffix))
        {
            var commandParameterProperty = commandParameterProperties.Find(p => p.Name.StartsWith(property.Name));
            commandParameterProperties.Remove(commandParameterProperty);
            if (commandParameterProperty?.SetMethod is {DeclaredAccessibility: Accessibility.Public, IsInitOnly: false})
            {
                // Property is ICommand that has a corresponding CommandParameter property
                return new CommandWithParameterTemplateModel(classSymbol, property, commandParameterProperty);
            }
        }

        if (isAssignable)
        {
            return property.Type.SpecialType == SpecialType.System_Boolean
                   || property.Type.ToDisplayString() is "bool?" or "System.Nullable<bool>"
                ? new BooleanPropertyTemplateModel(classSymbol, property)
                : new PropertyTemplateModel(classSymbol, property);
        }

        // Collections that can't be assigned get methods to add items instead
        if (property.GetMethod is {DeclaredAccessibility: Accessibility.Public}
            && IsObservableCollection(property, out ITypeSymbol? elementType))
        {
            return new ObservableCollectionTemplateModel(classSymbol, property, elementType);
        }

        return null;
    }

    private static bool IsObservableCollection(IPropertySymbol? propertySymbol, out ITypeSymbol? typeArgument)
    {
        var typeSymbol = propertySymbol?.Type as INamedTypeSymbol;
        if (typeSymbol?.Name == _observableCollectionTypeName
            && typeSymbol.ContainingNamespace.ToDisplayString() == _objectModelNamespaceName)
        {
            typeArgument = typeSymbol.TypeArguments.First();
            return true;
        }

        typeArgument = null;
        return false;
    }
}
