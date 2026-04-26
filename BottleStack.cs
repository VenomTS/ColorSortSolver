namespace ColorSortSolver;

public class BottleStack
{
    public const int MaxSize = 4;
    private const int FreeSlotValue = -5;
    private const int CompleteStackValue = 100;
    private const int ConsequentColorValue = 2;

    private List<Colors> _colors = [];

    public void ClearColors() => _colors.Clear();
    public void SetColors(List<Colors> colors) => _colors = [..colors];
    public List<Colors> GetColors() => [.._colors];

    public int GetFreeSpace()
    {
        return MaxSize - _colors.Count;
    }

    public Colors GetTopColor()
    {
        return _colors.Count == 0 ? Colors.None : _colors[^1];
    }

    public int GetTopColorCount()
    {
        if (_colors.Count == 0)
            return 0;
        
        var topColor = GetTopColor();
        var count = 1;
        for (var i = _colors.Count - 2; i >= 0; i--)
        {
            if (topColor != _colors[i])
                return count;
            count += 1;
        }
        return count;
    }

    public void PourOut(int count)
    {
        _colors.RemoveRange(_colors.Count - count, count);
    }

    public void PourIn(Colors color, int count)
    {
        for(var i = 0; i < count; i++)
            _colors.Add(color);
    }

    public (Colors, Colors, Colors, Colors) GetState()
    {
        var emptySlots = GetFreeSpace();
        const Colors noColor = Colors.None;
        return emptySlots switch
        {
            4 => (noColor, noColor, noColor, noColor),
            3 => (_colors[0], noColor, noColor, noColor),
            2 => (_colors[0], _colors[1], noColor, noColor),
            1 => (_colors[0], _colors[1], _colors[2], noColor),
            _ => (_colors[0], _colors[1], _colors[2], _colors[3])
        };
    }

    public int GetStateValue()
    {
        var topColor = GetTopColorCount();
        if (topColor == MaxSize)
            return CompleteStackValue;
        
        var value = 0;
        var emptySlots = GetFreeSpace();
        value -= (emptySlots * FreeSlotValue);

        if (emptySlots == MaxSize)
            return value;

        var lastColor = _colors[0];
        var lastColorCount = 1;
        for (var i = 1; i < _colors.Count; i++)
        {
            if (_colors[i] == lastColor)
                lastColorCount += 1;
            else
            {
                value += (lastColorCount * ConsequentColorValue);
                lastColor = _colors[i];
                lastColorCount = 1;
            }
        }

        value += (lastColorCount * ConsequentColorValue);
        return value;
    }
}