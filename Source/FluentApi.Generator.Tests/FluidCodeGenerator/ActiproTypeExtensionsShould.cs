using FluentAssertions;
using Xunit;

namespace Bars.Mvvm.FluentApi.Generator.Extensions.Tests;

public class ActiproTypeExtensionsShould
{
    [Theory]
    [InlineData("public string? Label { get; set; }")]
    [InlineData("public string Label { get; set; }")]
    public void Detect_Nullable_Annotations_When_Library_Is_Annotated(string property)
    {
        var classSymbol = SymbolFactory.CreateClassSymbol($"public class MyClass {{ {property} }}", "MyClass", nullableEnabled: true);

        classSymbol.HasNullableAnnotations().Should().BeTrue();
    }

    [Fact]
    public void Not_Detect_Nullable_Annotations_When_Library_Is_Oblivious()
    {
        var classSymbol = SymbolFactory.CreateClassSymbol("public class MyClass { public string Label { get; set; } }", "MyClass");

        classSymbol.HasNullableAnnotations().Should().BeFalse();
    }

    [Fact]
    public void Detect_Nullable_Annotations_On_Base_Type()
    {
        var sourceCode = """
            public class BaseClass { public string? Label { get; set; } }
            public class MyClass : BaseClass { public bool IsChecked { get; set; } }
            """;
        var classSymbol = SymbolFactory.CreateClassSymbol(sourceCode, "MyClass", nullableEnabled: true);

        classSymbol.HasNullableAnnotations().Should().BeTrue();
    }

    /// <summary>
    /// Value types carry no nullable reference annotation, so such a class gets a disabled context. This is harmless
    /// since there are no reference types in the generated code that need annotations.
    /// </summary>
    [Fact]
    public void Not_Detect_Nullable_Annotations_With_Value_Types_Only()
    {
        var classSymbol = SymbolFactory.CreateClassSymbol("public class MyClass { public bool IsChecked { get; set; } }", "MyClass", nullableEnabled: true);

        classSymbol.HasNullableAnnotations().Should().BeFalse();
    }

    [Theory]
    [InlineData("ActiproSoftware")]
    [InlineData("ActiproSoftware.Windows")]
    public void Detect_ObservableObjectBase_In_Supported_Namespaces(string baseNamespace)
    {
        var sourceCode = $$"""
            namespace {{baseNamespace}} { public abstract class ObservableObjectBase { } }
            namespace ActiproSoftware.Windows.Controls.Bars.Mvvm
            {
                public abstract class ViewModelBase : {{baseNamespace}}.ObservableObjectBase { }
                public class MyViewModel : ViewModelBase { }
            }
            """;
        var classSymbol = SymbolFactory.CreateClassSymbol(sourceCode, "ActiproSoftware.Windows.Controls.Bars.Mvvm.MyViewModel");

        classSymbol.DerivesFromObservableObjectBase().Should().BeTrue();
        classSymbol.IsMvvmNamespace().Should().BeTrue();
    }

    [Fact]
    public void Not_Detect_ObservableObjectBase_In_Other_Namespace()
    {
        var sourceCode = """
            namespace Other { public abstract class ObservableObjectBase { } }
            namespace ActiproSoftware.Windows.Controls.Bars.Mvvm
            {
                public class MyViewModel : Other.ObservableObjectBase { }
            }
            """;
        var classSymbol = SymbolFactory.CreateClassSymbol(sourceCode, "ActiproSoftware.Windows.Controls.Bars.Mvvm.MyViewModel");

        classSymbol.DerivesFromObservableObjectBase().Should().BeFalse();
    }
}
