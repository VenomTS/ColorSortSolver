namespace ColorSortSolver;

public class Bottle : ICloneable, IEquatable<Bottle>
{
    private readonly BottleStack _content = new ();

    public Bottle(List<Colors> colors)
    {
        if (colors.Count == 0)
            return;
        _content.SetColors(colors);
    }
    
    private Colors GetTopColor() => _content.GetTopColor();
    private int GetTopColorCount() => _content.GetTopColorCount();
    private int GetFreeSpace() => _content.GetFreeSpace();
    private List<Colors> GetColors() => _content.GetColors();
    public void SetColors(List<Colors> colors) => _content.SetColors(colors);
    public void ClearColors() => _content.ClearColors();
    private void PourOut(int count) => _content.PourOut(count);
    private void PourIn(Colors color, int count) => _content.PourIn(color, count);
    public (Colors, Colors, Colors, Colors) GetState() => _content.GetState();
    public int GetStateValue() => _content.GetStateValue();

    public bool IsBottleComplete()
    {
        return GetFreeSpace() == BottleStack.MaxSize || (GetTopColorCount() == BottleStack.MaxSize && GetTopColor() != Colors.None);
    }

    public bool CanPour(Bottle targetBottle)
    {
        var color = GetTopColor();
        var count = GetTopColorCount();

        if (color == Colors.None)
            return false;
        
        var targetColor = targetBottle.GetTopColor();
        var targetFreeSpace = targetBottle.GetFreeSpace();

        return targetFreeSpace >= count && (targetColor == color || targetColor == Colors.None);
    }

    public (List<Colors>? fromBefore, List<Colors>? targetBefore) Pour(Bottle targetBottle)
    {
        if (!CanPour(targetBottle))
            return (null, null);
        
        var color = GetTopColor();
        var count = GetTopColorCount();

        var fromBefore = GetColors();
        var targetBefore = targetBottle.GetColors();

        PourOut(count);
        targetBottle.PourIn(color, count);
        return (fromBefore, targetBefore);
    }

    public void PrintBottle()
    {
        if(GetFreeSpace() == BottleStack.MaxSize)
            Console.Write("Empty Bottle");
        foreach (var color in GetColors())
        {
            Console.Write($"{color} ");
        }
        Console.WriteLine();
    }

    public object Clone()
    {
        return new Bottle(GetColors());
    }

    public bool Equals(Bottle? other)
    {
        if (other is null) return false;
        if(ReferenceEquals(this, other)) return true;
        
        var thisColors = GetState();
        var otherColors = other.GetState();
        
        return thisColors.Item1 == otherColors.Item1 &&
               thisColors.Item2 == otherColors.Item2 &&
               thisColors.Item3 == otherColors.Item3 &&
               thisColors.Item4 == otherColors.Item4;
    }

    public override bool Equals(object? obj) => Equals(obj as Bottle);

    public override int GetHashCode()
    {
        var colors = GetState();
        return HashCode.Combine(colors.Item1, colors.Item2, colors.Item3, colors.Item4);
    }
}