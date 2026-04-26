namespace ColorSortSolver;

public class Solver
{
    public static List<(int, int)> moveOrder = [];
    
    private static string CreateStateKey(List<Bottle> bottles)
    {
        return string.Join("|",
            bottles
                .Select(b =>
                {
                    var s = b.GetState();
                    return $"{s.Item1},{s.Item2},{s.Item3},{s.Item4}";
                })
                .OrderBy(x => x));
    }
    
    private static bool IsDeadState(List<Bottle> bottles)
    {
        for (var i = 0; i < bottles.Count; i++)
        {
            for (var j = 0; j < bottles.Count; j++)
            {
                if (i == j)
                    continue;
                
                var fromBottle = bottles[i];
                var targetBottle = bottles[j];

                if (fromBottle.CanPour(targetBottle))
                    return false;
            }
        }

        return true;
    }

    private static bool IsGameFinished(List<Bottle> bottles)
    {
        return bottles.All(bottle => bottle.IsBottleComplete());
    }
    
    public static bool Solve(List<Bottle> bottles, HashSet<string> visitedStates, HashSet<string> deadStates)
    {
        var state = CreateStateKey(bottles);

        if (IsGameFinished(bottles))
            return true;
        
        if (visitedStates.Contains(state) || deadStates.Contains(state))
            return false;

        if (IsDeadState(bottles))
        {
            deadStates.Add(state);
            return false;
        }
        
        visitedStates.Add(state);

        for (var i = 0; i < bottles.Count; i++)
        {
            for (var j = 0; j < bottles.Count; j++)
            {
                if (i == j)
                    continue;
                
                var fromBottle = bottles[i];
                var targetBottle = bottles[j];
                
                var (fromContent, targetContent) = fromBottle.Pour(targetBottle);
                if (fromContent == null || targetContent == null)
                    continue;

                var isSolved = Solve(bottles, visitedStates, deadStates);
                if (isSolved)
                {
                    moveOrder.Add((i + 1, j + 1));
                    return true;
                }
                
                fromBottle.SetColors(fromContent);
                targetBottle.SetColors(targetContent);
            }
        }
        return false;
    }
}