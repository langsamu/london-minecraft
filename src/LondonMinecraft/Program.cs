if (LondonOptions.Parse(args) is not { } options)
{
    Console.Error.WriteLine($"Usage: dotnet run --project src/LondonMinecraft -- [--horizontal-scale {LondonOptions.MinimumHorizontalScale}..{LondonOptions.MaximumHorizontalScale}] [--vertical-scale {LondonOptions.MinimumVerticalScale}..{LondonOptions.MaximumVerticalScale}] [--clock {LondonOptions.MinimumClock}..{LondonOptions.MaximumClock}]");

    return 1;
}

Console.WriteLine($"Horizontal scale: {options.HorizontalScale} m per block");
Console.WriteLine($"Vertical scale: {options.VerticalScale} m per block");
Console.WriteLine($"Clock: {options.Clock} times real time");

return 0;
