namespace ColorSortSolver;

class Program
{
    static void Main(string[] args)
    {
        List<Bottle> bottles =
        [
            new Bottle([Colors.DarkBlue, Colors.Pink, Colors.DarkGreen, Colors.Brown]),
            new Bottle([Colors.SkyBlue, Colors.Green, Colors.Yellow, Colors.SkyBlue]),
            new Bottle([Colors.Purple, Colors.Lime, Colors.Red, Colors.DarkGreen]),
            new Bottle([Colors.Gray, Colors.Red, Colors.Red, Colors.Cyan]),
            new Bottle([Colors.Lime, Colors.Orange, Colors.Orange, Colors.Cyan]),
            new Bottle([Colors.Brown, Colors.SkyBlue, Colors.Brown, Colors.Gray]),
            new Bottle([Colors.Brown, Colors.Cyan, Colors.Pink, Colors.DarkBlue]),
            new Bottle([Colors.Pink, Colors.Pink, Colors.Lime, Colors.DarkBlue]),
            new Bottle([Colors.Orange, Colors.DarkBlue, Colors.Purple, Colors.Yellow]),
            new Bottle([Colors.Green, Colors.Cyan, Colors.DarkGreen, Colors.Lime]),
            new Bottle([Colors.Blue, Colors.Purple, Colors.Orange, Colors.Gray]),
            new Bottle([Colors.Blue, Colors.Green, Colors.Yellow, Colors.DarkGreen]),
            new Bottle([Colors.Red, Colors.SkyBlue, Colors.Gray, Colors.Purple]),
            new Bottle([Colors.Yellow, Colors.Blue, Colors.Green, Colors.Blue]),
            
            new Bottle([]),
            new Bottle([]),
        ];
        // var bottle1 = new Bottle([Colors.Blue, Colors.Green, Colors.Green, Colors.Yellow]);
        // var bottle2 = new Bottle([Colors.Blue, Colors.Green, Colors.Blue, Colors.Orange]);
        // var bottle3 = new Bottle([Colors.Red, Colors.Orange, Colors.Green, Colors.Red]);
        // var bottle4 = new Bottle([Colors.Yellow, Colors.Orange, Colors.Blue, Colors.Red]);
        // var bottle5 = new Bottle([Colors.Yellow, Colors.Orange, Colors.Yellow, Colors.Red]);
        // var bottle6 = new Bottle([]);
        // var bottle7 = new Bottle([]);
        
        var game = new Game();

        foreach (var bottle in bottles)
            game.AddBottle(bottle);

        var status = Solver.Solve(game.GetBottles(), [], []);

        if (!status)
        {
            Console.WriteLine("Could not solve it");
            return;
        }

        Solver.moveOrder.Reverse();
        foreach (var move in Solver.moveOrder)
        {
            Console.WriteLine($"Pour: {move.Item1} -> {move.Item2}");
        }
    }
}