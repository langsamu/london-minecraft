namespace LondonMinecraft.Tests;

[TestClass]
public sealed class LondonOptionsTests
{
    [TestMethod]
    public void Defaults_apply_without_arguments() =>
        LondonOptions.Parse([]).Should().Be(new LondonOptions { HorizontalScale = 10, VerticalScale = 1, Clock = 4 });

    [TestMethod]
    public void Horizontal_scale_comes_from_the_command_line() =>
        LondonOptions.Parse(["--horizontal-scale", "20"]).Should().Be(new LondonOptions { HorizontalScale = 20 });

    [TestMethod]
    public void Vertical_scale_comes_from_the_command_line() =>
        LondonOptions.Parse(["--vertical-scale", "2"]).Should().Be(new LondonOptions { VerticalScale = 2 });

    [TestMethod]
    public void Clock_comes_from_the_command_line() =>
        LondonOptions.Parse(["--clock", "8"]).Should().Be(new LondonOptions { Clock = 8 });

    [TestMethod]
    [DataRow("--horizontal-scale", "20", "--vertical-scale", "2", "--clock", "8")]
    [DataRow("--clock", "8", "--vertical-scale", "2", "--horizontal-scale", "20")]
    public void Options_come_in_any_order(params string[] args) =>
        LondonOptions.Parse(args).Should().Be(new LondonOptions { HorizontalScale = 20, VerticalScale = 2, Clock = 8 });

    [TestMethod]
    [DataRow(1, 1, 1)]
    [DataRow(100, 10, 60)]
    public void Limits_are_accepted(int horizontalScale, int verticalScale, int clock) =>
        LondonOptions.Parse(["--horizontal-scale", $"{horizontalScale}", "--vertical-scale", $"{verticalScale}", "--clock", $"{clock}"])
            .Should().Be(new LondonOptions { HorizontalScale = horizontalScale, VerticalScale = verticalScale, Clock = clock });

    [TestMethod]
    [DataRow("--horizontal-scale", "20", "--horizontal-scale", "20")]
    [DataRow("--vertical-scale", "2", "--vertical-scale", "3")]
    [DataRow("--clock", "8", "--clock", "8")]
    [DataRow("--horizontal-scale")]
    [DataRow("--vertical-scale")]
    [DataRow("--clock")]
    [DataRow("--clock", "8", "--vertical-scale")]
    [DataRow("--size", "64")]
    [DataRow("8")]
    [DataRow("--horizontal-scale", "wide")]
    [DataRow("--vertical-scale", "1.5")]
    [DataRow("--clock", "")]
    [DataRow("--clock", "+8")]
    [DataRow("--clock", "-8")]
    [DataRow("--clock", " 8")]
    [DataRow("--clock", "8 ")]
    [DataRow("--horizontal-scale", "0")]
    [DataRow("--horizontal-scale", "101")]
    [DataRow("--vertical-scale", "0")]
    [DataRow("--vertical-scale", "11")]
    [DataRow("--clock", "0")]
    [DataRow("--clock", "61")]
    public void Unusable_arguments_are_rejected(params string[] args) =>
        LondonOptions.Parse(args).Should().BeNull();

    [TestMethod]
    [DataRow(0)]
    [DataRow(101)]
    public void Horizontal_scale_outside_the_range_is_rejected(int horizontalScale)
    {
        var create = () => new LondonOptions { HorizontalScale = horizontalScale };

        create.Should().Throw<ArgumentOutOfRangeException>();
    }

    [TestMethod]
    [DataRow(0)]
    [DataRow(11)]
    public void Vertical_scale_outside_the_range_is_rejected(int verticalScale)
    {
        var create = () => new LondonOptions { VerticalScale = verticalScale };

        create.Should().Throw<ArgumentOutOfRangeException>();
    }

    [TestMethod]
    [DataRow(0)]
    [DataRow(61)]
    public void Clock_outside_the_range_is_rejected(int clock)
    {
        var create = () => new LondonOptions { Clock = clock };

        create.Should().Throw<ArgumentOutOfRangeException>();
    }
}
