namespace LondonMinecraft;

internal sealed record LondonOptions
{
    internal const int MinimumHorizontalScale = 1;
    internal const int MaximumHorizontalScale = 100;
    internal const int DefaultHorizontalScale = 10;
    internal const int MinimumVerticalScale = 1;
    internal const int MaximumVerticalScale = 10;
    internal const int DefaultVerticalScale = 1;
    internal const int MinimumClock = 1;
    internal const int MaximumClock = 60;
    internal const int DefaultClock = 4;

    internal int HorizontalScale
    {
        get;
        init
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(value, MinimumHorizontalScale);
            ArgumentOutOfRangeException.ThrowIfGreaterThan(value, MaximumHorizontalScale);
            field = value;
        }
    } = DefaultHorizontalScale;

    internal int VerticalScale
    {
        get;
        init
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(value, MinimumVerticalScale);
            ArgumentOutOfRangeException.ThrowIfGreaterThan(value, MaximumVerticalScale);
            field = value;
        }
    } = DefaultVerticalScale;

    internal int Clock
    {
        get;
        init
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(value, MinimumClock);
            ArgumentOutOfRangeException.ThrowIfGreaterThan(value, MaximumClock);
            field = value;
        }
    } = DefaultClock;

    internal static LondonOptions? Parse(string[] args)
    {
        var options = new LondonOptions();
        var seen = new HashSet<string>();

        for (var index = 0; index < args.Length; index += 2)
        {
            if (index + 1 >= args.Length || !seen.Add(args[index]) || !int.TryParse(args[index + 1], NumberStyles.None, CultureInfo.InvariantCulture, out var value))
            {
                return null;
            }

            switch (args[index])
            {
                case "--horizontal-scale" when value is >= MinimumHorizontalScale and <= MaximumHorizontalScale:
                    options = options with { HorizontalScale = value };
                    break;
                case "--vertical-scale" when value is >= MinimumVerticalScale and <= MaximumVerticalScale:
                    options = options with { VerticalScale = value };
                    break;
                case "--clock" when value is >= MinimumClock and <= MaximumClock:
                    options = options with { Clock = value };
                    break;
                default:
                    return null;
            }
        }

        return options;
    }
}
