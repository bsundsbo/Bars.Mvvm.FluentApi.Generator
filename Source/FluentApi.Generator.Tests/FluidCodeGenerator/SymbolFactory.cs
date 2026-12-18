using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace Bars.Mvvm.FluentApi.Generator.Extensions.Tests;

public static class SymbolFactory
{
    // All runtime assemblies, so framework types like ICommand and ObservableCollection<T> resolve to real symbols
    private static readonly MetadataReference[] _references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
        .Split(Path.PathSeparator)
        .Select(path => (MetadataReference)MetadataReference.CreateFromFile(path))
        .ToArray();

    /// <summary>
    /// Compile <paramref name="sourceCode"/> and get the symbol for <paramref name="className"/>.
    /// </summary>
    /// <param name="sourceCode">The source code to compile.</param>
    /// <param name="className">Metadata name of the class, including namespace.</param>
    /// <param name="nullableEnabled">Whether to compile with nullable annotations enabled.</param>
    /// <returns>The class symbol, or <c>null</c> if not found.</returns>
    public static INamedTypeSymbol? CreateClassSymbol(string sourceCode, string className, bool nullableEnabled = false)
    {
        // Parse the source code into a syntax tree
        var syntaxTree = CSharpSyntaxTree.ParseText(sourceCode);

        // Create a compilation
        var compilation = CSharpCompilation.Create(
            "TestAssembly",
            [syntaxTree],
            _references,
            new CSharpCompilationOptions(
                OutputKind.DynamicallyLinkedLibrary,
                nullableContextOptions: nullableEnabled ? NullableContextOptions.Enable : NullableContextOptions.Disable)
        );

        // Get the class symbol
        var classSymbol = compilation.GetTypeByMetadataName(className);
        return classSymbol;
    }
}
