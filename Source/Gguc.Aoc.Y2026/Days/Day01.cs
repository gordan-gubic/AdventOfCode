#define LOG

namespace Gguc.Aoc.Y2026.Days;

public class Day01 : Day
{
    private const int YEAR = 2026;
    private const int DAY = 1;

    private List<string> _raw;
    private List<long> _data;
    private Dictionary<long, int> _map;

    public Day01(ILog log, IParser parser) : base(log, parser, YEAR, DAY)
    {
        EnableDebug();

        TestExample = false;
        ExecuteTest = true;
        ExecuteProd = true;

        ExpectedTest1 = "186276";
        ExpectedTest2 = "193050";

        ExpectedProd1 = "66505852";
        ExpectedProd2 = "66505852";
    }

    public override void DumpInput()
    {
        DumpData();
    }

    protected override void ComputePart1()
    {
        Result = ComputeThreeMost();
    }

    protected override void ComputePart2()
    {
        Result = ComputeThreeLeast();
    }

    private long ComputeThreeMost()
    {
        var result = 1L;

        var three = _map.OrderByDescending(m => m.Value).Take(3).Select(m => m.Key);
        foreach (var t in three)
        {
            result *= t;
        }

        return result;
    }

    private long ComputeThreeLeast()
    {
        var result = 1L;

        var three = _map.OrderBy(m => m.Value).Take(3).Select(m => m.Key);
        foreach (var t in three)
        {
            result *= t;
        }

        return result;
    }

    protected override void ProcessData()
    {
        _data = [];
        _map = new();

        foreach (var line in _raw)
        {
            var number = line.ToLong();
            _data.Add(number);

            if (!_map.ContainsKey(number)) _map[number] = 0;
            _map[number]++;
        }
    }

    protected override void InitParser()
    {
        _raw = Parser.Parse();
    }

    [Conditional("LOG")]
    private void DumpData()
    {
        if (Parser.Type == ParserFileType.Real) Log.EnableDebug = false;

        if (!Log.EnableDebug) return;

        Debug("DumpData...");

        _raw.DumpCollection();
        _data.DumpCollection();
    }
}

#if DUMP
#endif