#define LOG

namespace Gguc.Aoc.Y2026.Days;

using System;

public class Day02 : Day
{
    private const int YEAR = 2026;
    private const int DAY = 2;

    private List<string> _raw;
    private List<int> _data;
    private Dictionary<char, int> _pattern;
    private int _patternSize;

    public Day02(ILog log, IParser parser) : base(log, parser, YEAR, DAY)
    {
        EnableDebug();

        TestExample = false;
        ExecuteTest = true;
        ExecuteProd = true;

        ExpectedTest1 = "16";
        ExpectedTest2 = "32";

        ExpectedProd1 = "3397";
        ExpectedProd2 = "5515";
    }

    protected override void InitParser()
    {
        _raw = Parser.Parse();
    }

    protected override void ComputePart1()
    {
        Result = CountDistance(_data);
    }

    protected override void ComputePart2()
    {
        var instructions = SortInstruction(_data);
        Result = CountDistance(instructions);
    }

    private long CountDistance(IEnumerable<int> instructions)
    {
        var result = 0L;

        var index = 0;
        foreach (var newIndex in instructions)
        {
            var distance = CountDistance(index, newIndex);
            index = newIndex;
            result += distance;
        }

        return result;
    }

    private int CountDistance(int index, int newIndex)
    {
        var distance = newIndex - index;
        if (distance < 1) distance += _patternSize;
        return distance;
    }

    private List<int> SortInstruction(IEnumerable<int> data)
    {
        var mix = data.Select(x => (x == 0) ? 6 : x).ToList();
        var sorted = mix.OrderByDescending(x => x).ToList();
        return sorted.Select(x => (x == 6) ? 0 : x).ToList();
    }

    protected override void ProcessData()
    {
        _data = new();
        _pattern = new();

        var patternData = "roygbv";
        var i = 0;

        foreach (var ch in patternData)
        {
            _pattern[ch] = i++;
        }

        _patternSize = patternData.Length;

        foreach (var ch in _raw[0])
        {
            _data.Add(_pattern[ch]);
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
        _data.DumpCollection();
        _pattern.DumpJson();
    }
}

#if DUMP
#endif