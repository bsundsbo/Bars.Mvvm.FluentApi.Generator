using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Testing;

namespace Bars.Mvvm.FluentApi.Generator.Tests.SourceGenerator;

/// <summary>
/// Builds an in-memory assembly that the generator recognizes as the Actipro WPF Bars MVVM assembly.
/// This gives each test full control over the view models the generator sees, including whether the
/// library is compiled with nullable annotations, without depending on a specific Actipro version.
/// </summary>
public static class FakeActiproAssembly
{
    /// <summary>
    /// The module name the generator looks for, see MetadataReferenceExtensions.IsActiproAssembly.
    /// </summary>
    public const string AssemblyName = "ActiproSoftware.Bars.Mvvm.Wpf";

    /// <summary>
    /// The namespace the generator generates extensions for.
    /// </summary>
    public const string MvvmNamespace = "ActiproSoftware.Windows.Controls.Bars.Mvvm";

    /// <summary>
    /// Base classes as declared by Actipro: newer versions in ActiproSoftware, older versions in ActiproSoftware.Windows.
    /// </summary>
    private const string _baseClasses = """
        namespace ActiproSoftware
        {
            public abstract class ObservableObjectBase { }
        }

        namespace ActiproSoftware.Windows
        {
            public abstract class ObservableObjectBase { }
        }
        """;

    public static ReferenceAssemblies ReferenceAssemblies => ReferenceAssemblies.Net.Net90;

    /// <summary>
    /// Compile the base classes together with <paramref name="source"/> into a fake Actipro assembly.
    /// </summary>
    /// <param name="source">Source code declaring the view models, including namespaces.</param>
    /// <param name="nullableAnnotated">Whether the library is compiled with nullable annotations, as newer Actipro versions are.</param>
    /// <returns>A reference to the compiled assembly.</returns>
    public static async Task<MetadataReference> CreateAsync(string source, bool nullableAnnotated = true)
    {
        var references = await ReferenceAssemblies.ResolveAsync(LanguageNames.CSharp, CancellationToken.None);
        var compilation = CSharpCompilation.Create(
            AssemblyName,
            [CSharpSyntaxTree.ParseText(_baseClasses), CSharpSyntaxTree.ParseText(source)],
            references,
            new CSharpCompilationOptions(
                OutputKind.DynamicallyLinkedLibrary,
                nullableContextOptions: nullableAnnotated ? NullableContextOptions.Enable : NullableContextOptions.Disable));

        using var stream = new MemoryStream();
        var result = compilation.Emit(stream);
        if (!result.Success)
        {
            var errors = result.Diagnostics.Where(d => d.Severity == DiagnosticSeverity.Error);
            throw new InvalidOperationException("Fake Actipro assembly does not compile:" + Environment.NewLine + string.Join(Environment.NewLine, errors));
        }

        return MetadataReference.CreateFromImage(stream.ToArray());
    }
}
