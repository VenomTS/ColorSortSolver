namespace ColorSortSolver;

public class Game : ICloneable
{
    private readonly List<Bottle> _bottles = [];

    public void AddBottle(Bottle bottle) => _bottles.Add(bottle);

    public List<Bottle> GetBottles()
    {
        List<Bottle> newBottles = [];
        newBottles.AddRange(_bottles.Select(bottle => (Bottle)bottle.Clone()));
        return newBottles;
    }

    public void PrintBottles()
    {
        foreach(var bottle in _bottles)
            bottle.PrintBottle();
        Console.WriteLine();
    }
    
    private int GetStateValue() => _bottles.Sum(bottle => bottle.GetStateValue());

    public bool IsGameFinished() => _bottles.All(bottle => bottle.IsBottleComplete());

    public void MakeMove()
    {
        if (_bottles.Count == 0)
        {
            Console.WriteLine("No bottles injected");
            return;
        }
        var (bestScore, bestFrom, bestTarget) = GetBestMove();
        
        Console.WriteLine($"Move: {_bottles.IndexOf(bestFrom) + 1} -> {_bottles.IndexOf(bestTarget) + 1} - Best Score: {bestScore}");
        
        bestFrom.Pour(bestTarget);
    }

    private (int score, Bottle fromBottle, Bottle targetBottle) GetBestMove()
    {
        Bottle bestFrom = _bottles[0], bestTarget = _bottles[0];
        var bestScore = int.MinValue;

        for (var i = 0; i < _bottles.Count; i++)
        {
            for (var j = 0; j < _bottles.Count; j++)
            {
                if (i == j)
                    continue;
                
                var fromBottle = _bottles[i];
                var targetBottle = _bottles[j];

                var (fromContent, targetContent) = fromBottle.Pour(targetBottle);
                if (fromContent == null || targetContent == null)
                {
                    if(fromContent != targetContent)
                        Console.WriteLine("FROM / TARGET IS NULL BUT NOT BOTH!!!!!!");

                    continue;
                }

                var newStateValue = GetStateValue();
                if (newStateValue >= bestScore)
                {
                    bestScore = newStateValue;
                    bestFrom = fromBottle;
                    bestTarget = targetBottle;
                }
                
                fromBottle.SetColors(fromContent);
                targetBottle.SetColors(targetContent);
            }
        }
        
        if(bestFrom == bestTarget && bestFrom == _bottles[0])
            Console.WriteLine("Pouring from 0 to 0????");

        return (bestScore, bestFrom, bestTarget);
    }

    public object Clone()
    {
        var newGame = new Game();
        
        foreach(var bottle in _bottles)
            newGame.AddBottle((Bottle) bottle.Clone());

        return newGame;
    }
}