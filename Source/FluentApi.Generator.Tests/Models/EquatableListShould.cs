using Bars.Mvvm.FluentApi.Generator.Models;
using FluentAssertions;
using Xunit;

namespace Bars.Mvvm.FluentApi.Generator.Tests.Models;

public class EquatableListShould
{
    [Fact]
    public void Get_HashCode_For_Empty_List()
    {
        var list = new EquatableList<string>();

        var act = () => list.GetHashCode();

        act.Should().NotThrow();
    }

    [Fact]
    public void Be_Equal_When_Items_Are_Equal()
    {
        var first = new EquatableList<string> { "a", "b" };
        var second = new EquatableList<string> { "a", "b" };

        (first == second).Should().BeTrue();
        first.GetHashCode().Should().Be(second.GetHashCode());
    }

    [Fact]
    public void Not_Be_Equal_When_Order_Differs()
    {
        var first = new EquatableList<string> { "a", "b" };
        var second = new EquatableList<string> { "b", "a" };

        (first != second).Should().BeTrue();
    }

    [Fact]
    public void Not_Be_Equal_To_Null()
    {
        var list = new EquatableList<string>();

        list.Equals(null).Should().BeFalse();
        (list == null).Should().BeFalse();
    }
}
