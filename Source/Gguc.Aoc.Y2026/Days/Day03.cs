#define LOG

namespace Gguc.Aoc.Y2026.Days;

public class Day03 : Day
{
    private const int YEAR = 2026;
    private const int DAY = 3;

    private List<string> _raw;
    private Map<bool> _data;

    public Day03(ILog log, IParser parser) : base(log, parser, YEAR, DAY)
    {
        EnableDebug();

        TestExample = false;
        ExecuteTest = true;
        ExecuteProd = true;

        ExpectedTest1 = "30";
        ExpectedTest2 = "196";

        ExpectedProd1 = "312";
        ExpectedProd2 = "1417";
    }

    protected override void InitParser()
    {
        _raw = Parser.Parse();
    }

    protected override void ComputePart1()
    {
        Result = CountAll(CountSquares);
    }

    protected override void ComputePart2()
    {
        Result = CountAll(CountRotatedSquares);
    }

    private long CountAll(Func<int, int, int, long> action)
    {
        var result = 0L;

        var limit = _data.Width - 1;
        _data.ForEach((x, y, v) =>
        {
            if(!v || x == limit || y == limit) return;

            result += action(x, y, limit);
        });
        
        return result;
    }

    private long CountSquares(int x, int y, int limit)
    {
        var result = 0L;

        for (var i = 1; i <= limit - x; i++)
        {
            result += IsSquare(x, y, i).ToInt();
        }

        return result;
    }

    private long CountRotatedSquares(int x, int y, int limit)
    {
        var result = 0L;

        var limit2 = _data.Height - 1;

        for (var i = 1; i <= limit - x; i++)
        {
            for (var j = 0; j <= limit2 - y; j++)
            {
                // if(IsSquare(x, y, i)) new { x, y, i }.DumpJson();
                result += IsSquare(x, y, i, j).ToInt();
            }
        }

        return result;
    }

    private bool IsSquare(int x, int y, int i)
    {
        return _data.GetValue(x, y + i) && _data.GetValue(x + i, y) && _data.GetValue(x + i, y + i);
    }

    private bool IsSquare(int x, int y, int i, int j)
    {
        return _data.GetValue(x - j, y + i) && _data.GetValue(x + i, y + j) && _data.GetValue(x + i - j, y + i + j);
    }

    private long Count_Part02()
    {
        var result = 0L;

        return result;
    }

    protected override void ProcessData()
    {
        _data = Parser.ParseMapBool();

        foreach (var line in _raw)
        {
        }
    }

    public override void DumpInput()
    {
        DumpData();
    }

    [Conditional("LOG")]
    private void DumpData()
    {
        if (Parser.Type == ParserFileType.Real) Log.EnableDebug = false;

        if (!Log.EnableDebug) return;

        Debug();

        _raw.DumpCollection();
        // _data.MapBoolToString().Dump("map");
    }
}

#if DUMP
#endif