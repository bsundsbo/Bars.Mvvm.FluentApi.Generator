using Bars.Mvvm.FluentApi.Generator.Extensions.Models;
using Bars.Mvvm.FluentApi.Generator.Extensions;
using FluentAssertions;
using Xunit;

namespace Bars.Mvvm.FluentApi.Generator.Extensions.Tests;

public class FluentExtensionPropertyParserShould
{
    [Fact]
    public void Return_Empty_When_No_Public_Properties()
    {
        var sourceCode = @"
            public class MyClass
            {
                private string TestProperty { get; set; }
                public static string OtherTestProperty { get; set; }
            }";

        // Arrange
        var classSymbol = SymbolFactory.CreateClassSymbol(sourceCode, "MyClass");
        var parser = new FluentExtensionPropertyParser();
        var result = parser.GetPropertyTemplateModels(classSymbol!);

        // Assert
        result.Should()
            .BeEmpty();
    }

    [Fact]
    public void Parse_ICommand_Without_CommandParameter()
    {
        var sourceCode = @"
        using System.Windows.Input;
        public class MyClass
        {
            public ICommand TestCommand { get; set; }
        }";

        // Arrange
        var classSymbol = SymbolFactory.CreateClassSymbol(sourceCode, "MyClass");
        var parser = new FluentExtensionPropertyParser();
        var result = parser.GetPropertyTemplateModels(classSymbol!);

        // Assert

        result.Should().HaveCount(1)
            .And.Subject.First().As<PropertyTemplateModel>().PropertyName.Should().Be("TestCommand");
    }

    [Fact]
    public void Parse_ICommand_With_CommandParameter()
    {
        var sourceCode = @"
        using System.Windows.Input;
        public class MyClass
        {
            public ICommand TestCommand { get; set; }
            public object TestCommandParameter { get; set; }
        }";

        // Arrange
        var classSymbol = SymbolFactory.CreateClassSymbol(sourceCode, "MyClass");
        var parser = new FluentExtensionPropertyParser();
        var result = parser.GetPropertyTemplateModels(classSymbol!);

        // Assert
        result.Should().HaveCount(2);
        var commandWithParameter = result.OfType<CommandWithParameterTemplateModel>()
            .Single();
        commandWithParameter.Should().NotBeNull();
        commandWithParameter.PropertyName.Should().Be("TestCommand");
        commandWithParameter.ParameterPropertyName.Should().Be("TestCommandParameter");
        var commandParameterProperty = result.Except([commandWithParameter])
            .Single();
        commandParameterProperty.Should().NotBeNull()
            .And.Subject.As<PropertyTemplateModel>().PropertyName.Should().Be("TestCommandParameter");
    }

    [Fact]
    public void Parse_Boolean_Properties()
    {
        var sourceCode = @"
        public class MyClass
        {
            public bool IsEnabled { get; set; }
        }";

        // Arrange
        var classSymbol = SymbolFactory.CreateClassSymbol(sourceCode, "MyClass");
        var parser = new FluentExtensionPropertyParser();
        var result = parser.GetPropertyTemplateModels(classSymbol!);

        // Assert
        result.Should().HaveCount(1);
        result[0].Should().BeOfType<BooleanPropertyTemplateModel>()
            .And.Subject.As<BooleanPropertyTemplateModel>().PropertyName.Should().Be("IsEnabled");
    }

    [Fact]
    public void Parse_NullableBoolean_Properties()
    {
        var sourceCode = @"
        public class MyClass
        {
            public bool? IsEnabled { get; set; }
        }";

        // Arrange
        var classSymbol = SymbolFactory.CreateClassSymbol(sourceCode, "MyClass");
        var parser = new FluentExtensionPropertyParser();
        var result = parser.GetPropertyTemplateModels(classSymbol!);

        // Assert
        result.Should().HaveCount(1);
        result[0].Should().BeOfType<BooleanPropertyTemplateModel>()
            .And.Subject.As<BooleanPropertyTemplateModel>().PropertyName.Should().Be("IsEnabled");
    }

    [Fact]
    public void Parse_ReadOnly_ObservableCollection()
    {
        var sourceCode = @"
        using System.Collections.ObjectModel;
        namespace MyNamespace;

        public class MyClass
        {
            public System.Collections.ObjectModel.ObservableCollection<string> Items { get; } = new();
        }";

        // Arrange
        var classSymbol = SymbolFactory.CreateClassSymbol(sourceCode, "MyNamespace.MyClass");
        var parser = new FluentExtensionPropertyParser();
        var result = parser.GetPropertyTemplateModels(classSymbol!);

        // Assert
        result.Should().HaveCount(1);
        result[0].Should().BeOfType<ObservableCollectionTemplateModel>()
            .And.Subject.As<ObservableCollectionTemplateModel>().PropertyName.Should().Be("Items");
    }

    [Fact]
    public void Parse_Mixed_Properties()
    {
        var sourceCode = @"
        using System.Collections.ObjectModel;
        using System.Windows.Input;
        public class MyClass
        {
            public bool IsEnabled { get; set; }
            public ICommand TestCommand { get; set; }
            public ObservableCollection<string> Items { get; }
        }";

        // Arrange
        var classSymbol = SymbolFactory.CreateClassSymbol(sourceCode, "MyClass");
        var parser = new FluentExtensionPropertyParser();
        var result = parser.GetPropertyTemplateModels(classSymbol!);

        // Assert
        result.Should().HaveCount(3);
        result.OfType<BooleanPropertyTemplateModel>().Should().ContainSingle(p => p.PropertyName == "IsEnabled");
        result.OfType<PropertyTemplateModel>().Should().ContainSingle(p => p.PropertyName == "TestCommand");
        result.OfType<ObservableCollectionTemplateModel>().Should().ContainSingle(p => p.PropertyName == "Items");
    }

    /// <summary>
    /// The generated extension method assigns the property, which only compiles with a public, non-init setter.
    /// </summary>
    [Theory]
    [InlineData("public string Label { get; protected set; }")]
    [InlineData("public string Label { get; private set; }")]
    [InlineData("public string Label { get; internal set; }")]
    [InlineData("public string Label { get; init; }")]
    [InlineData("public string Label { private get; set; }")]
    [InlineData("public string Label { set { } }")]
    [InlineData("public string Label { get; }")]
    [InlineData("public System.Windows.Input.ICommand Command { get; protected set; } public object CommandParameter { get; protected set; }")]
    public void Skip_Properties_That_Cannot_Be_Assigned(string property)
    {
        var classSymbol = SymbolFactory.CreateClassSymbol($"public class MyClass {{ {property} }}", "MyClass");
        var parser = new FluentExtensionPropertyParser();

        var result = parser.GetPropertyTemplateModels(classSymbol);

        result.Should().BeEmpty();
    }

    [Fact]
    public void Skip_Indexers()
    {
        var sourceCode = """
            public class MyClass
            {
                public string this[int index] { get => string.Empty; set { } }
            }
            """;
        var classSymbol = SymbolFactory.CreateClassSymbol(sourceCode, "MyClass");
        var parser = new FluentExtensionPropertyParser();

        var result = parser.GetPropertyTemplateModels(classSymbol);

        result.Should().BeEmpty();
    }

    [Fact]
    public void Parse_Properties_From_Base_Class()
    {
        var sourceCode = """
            public class BaseClass { public string Label { get; set; } }
            public class MyClass : BaseClass { public bool IsChecked { get; set; } }
            """;
        var classSymbol = SymbolFactory.CreateClassSymbol(sourceCode, "MyClass");
        var parser = new FluentExtensionPropertyParser();

        var result = parser.GetPropertyTemplateModels(classSymbol);

        result.OfType<PropertyTemplateModel>().Select(p => p.PropertyName)
            .Should().BeEquivalentTo("IsChecked", "Label");
        result.OfType<PropertyTemplateModel>().Should().OnlyContain(p => p.ClassName == "MyClass");
    }

    /// <summary>
    /// Both a hidden and an overridden property must only generate one extension method, for the most derived property.
    /// </summary>
    [Fact]
    public void Use_Most_Derived_Property_When_Base_Property_Is_Hidden_Or_Overridden()
    {
        var sourceCode = """
            public class BaseClass
            {
                public object Value { get; set; }
                public virtual string Label { get; set; }
            }

            public class MyClass : BaseClass
            {
                public new string Value { get; set; }
                public override string Label { get; set; }
            }
            """;
        var classSymbol = SymbolFactory.CreateClassSymbol(sourceCode, "MyClass");
        var parser = new FluentExtensionPropertyParser();

        var result = parser.GetPropertyTemplateModels(classSymbol);

        result.OfType<PropertyTemplateModel>().Should().HaveCount(2);
        result.OfType<PropertyTemplateModel>().Should().ContainSingle(p => p.PropertyName == "Value")
            .Which.PropertyType.Should().Be("string");
    }

    [Fact]
    public void Parse_ObservableCollection_With_NonPublic_Setter()
    {
        var sourceCode = """
            using System.Collections.ObjectModel;
            public class MyClass
            {
                public ObservableCollection<string> Items { get; private set; } = new();
            }
            """;
        var classSymbol = SymbolFactory.CreateClassSymbol(sourceCode, "MyClass");
        var parser = new FluentExtensionPropertyParser();

        var result = parser.GetPropertyTemplateModels(classSymbol);

        result.Should().ContainSingle().Which.Should().BeOfType<ObservableCollectionTemplateModel>();
    }

    [Fact]
    public void Skip_ReadOnly_Collection_That_Is_Not_ObservableCollection()
    {
        var sourceCode = """
            using System.Collections.Generic;
            public class MyClass
            {
                public List<string> Items { get; } = new();
            }
            """;
        var classSymbol = SymbolFactory.CreateClassSymbol(sourceCode, "MyClass");
        var parser = new FluentExtensionPropertyParser();

        var result = parser.GetPropertyTemplateModels(classSymbol);

        result.Should().BeEmpty();
    }

    /// <summary>
    /// The singular method name is derived from the plural property name. Names without a known plural
    /// suffix keep the property name, giving an overload of the plural method.
    /// </summary>
    [Theory]
    [InlineData("Items", "Item", "item")]
    [InlineData("Tabs", "Tab", "tab")]
    [InlineData("Categories", "Category", "category")]
    [InlineData("Boxes", "Box", "box")]
    [InlineData("Classes", "Class", "@class")]
    [InlineData("Matches", "Match", "match")]
    [InlineData("Images", "Image", "image")]
    [InlineData("Children", "Children", "item")]
    [InlineData("Targets", "Target", "targetValue")]
    public void Create_Singular_Name_For_ObservableCollection(string propertyName, string expectedSingular, string expectedParameter)
    {
        var sourceCode = $$"""
            using System.Collections.ObjectModel;
            public class MyClass
            {
                public ObservableCollection<string> {{propertyName}} { get; } = new();
            }
            """;
        var classSymbol = SymbolFactory.CreateClassSymbol(sourceCode, "MyClass");
        var parser = new FluentExtensionPropertyParser();

        var result = parser.GetPropertyTemplateModels(classSymbol);

        var model = result.Should().ContainSingle().Which.Should().BeOfType<ObservableCollectionTemplateModel>().Subject;
        model.PropertyNameSingular.Should().Be(expectedSingular);
        model.ParameterNameSingular.Should().Be(expectedParameter);
    }

    [Fact]
    public void Leave_Out_Singular_Collection_Method_When_Property_Has_Singular_Name()
    {
        var sourceCode = """
            using System.Collections.ObjectModel;
            public class MyClass
            {
                public string Tab { get; set; }
                public ObservableCollection<string> Tabs { get; } = new();
                public ObservableCollection<string> Items { get; } = new();
            }
            """;
        var classSymbol = SymbolFactory.CreateClassSymbol(sourceCode, "MyClass");
        var parser = new FluentExtensionPropertyParser();

        var result = parser.GetPropertyTemplateModels(classSymbol);

        var collections = result.OfType<ObservableCollectionTemplateModel>().ToList();
        collections.Should().ContainSingle(m => m.PropertyName == "Tabs").Which.IncludeSingular.Should().BeFalse();
        collections.Should().ContainSingle(m => m.PropertyName == "Items").Which.IncludeSingular.Should().BeTrue();
    }
}
