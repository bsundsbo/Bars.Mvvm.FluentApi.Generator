using Bars.Mvvm.FluentApi.Generator.Extensions;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace Bars.Mvvm.FluentApi.Generator;

/// <summary>
/// Code generator for generating Fluent API extensions for Actipro WPF Bars MVVM classes. These extensions provide easy chaining to set properties,
/// but will be extended to support more complex scenarios for convenience methods and reduce other boilerplate code in MVVM applications.
/// </summary>
[Generator(LanguageNames.CSharp)]
public class FluentExtensionSourceGenerator : IIncrementalGenerator
{
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var references = context.GetMetadataReferencesProvider();

        // Each reference is filtered on its own, so the filters only run for references that changed
        var actiproReferences = references
            .Where(static reference => reference.IsActiproAssembly())
            .Collect()
            .WithTrackingName("ActiproReferences");

        // The Actipro assembly depends on other assemblies, so the types it uses (System.Nullable<T>, WPF types,
        // base classes, etc.) can only be resolved together with them. Only assembly files are kept, as project
        // references can't be dependencies of the Actipro assembly, and change whenever a referenced project is edited.
        var assemblyReferences = references
            .Where(static reference => reference is PortableExecutableReference)
            .Collect()
            .WithTrackingName("AssemblyReferences");

        var externalTypeProvider = actiproReferences
            .Combine(assemblyReferences)
            .WithTrackingName("ExternalTypeProvider");
        context.RegisterSourceOutput(externalTypeProvider, static (ctx, input) => GenerateFromReferences(ctx, input.Left, input.Right));
    }

    private static void GenerateFromReferences(SourceProductionContext ctx,
        ImmutableArray<MetadataReference> actiproReferences,
        ImmutableArray<MetadataReference> assemblyReferences)
    {
        if (actiproReferences.IsEmpty)
        {
            return;
        }

        var compilation = CSharpCompilation.Create(
            assemblyName: "TempAssembly",
            syntaxTrees: [],
            references: assemblyReferences);

        foreach (var reference in actiproReferences)
        {
            if (ctx.CancellationToken.IsCancellationRequested)
            {
                return;
            }

            try
            {

                var types = reference.GetAllTypesFromReference(compilation)
                    .OfType<INamedTypeSymbol>()
                    .Where(cls => cls != null
                                  && cls.ContainingType is null
                                  && cls.IsPublicNonAbstractNonGeneric()
                                  && cls.IsMvvmNamespace()
                                  && cls.DerivesFromObservableObjectBase())
                    .ToList();
                GenerateForClasses(ctx, types);
            }
            catch (Exception e)
            {
                ctx.ReportDiagnostic(Diagnostic.Create(
                    new DiagnosticDescriptor(
                        "FLUID001",
                        "Error generating code",
                        "An error occurred while generating code for {0}: {1}",
                        "Code Generation",
                        DiagnosticSeverity.Error,
                        true),
                    Location.None,
                    reference.Display,
                    e.Message));
            }
        }
    }

    private static void GenerateForClasses(SourceProductionContext context, IList<INamedTypeSymbol> classes)
    {
        if(classes.Count == 0)
        {
            return;
        }

        var parser = new FluentExtensionPropertyParser();
        var generator = new FluentExtensionCodeGenerator(parser);
        foreach (var classSymbol in classes)
        {
            try
            {
                if (context.CancellationToken.IsCancellationRequested)
                {
                    return;
                }

                var code = generator.Generate(classSymbol);
                if (!string.IsNullOrWhiteSpace(code))
                {
                    context.AddSource($"{classSymbol.Name}.FluentExtensions.g.cs", code);
                }
            }
            catch (Exception e)
            {
                context.ReportDiagnostic(Diagnostic.Create(
                    new DiagnosticDescriptor(
                        "FLUID001",
                        "Error generating code",
                        "An error occurred while generating code for {0}: {1}",
                        "Code Generation",
                        DiagnosticSeverity.Error,
                        true),
                    Location.None,
                    classSymbol.ToDisplayString(),
                    e.Message));
            }
        }
    }
}
