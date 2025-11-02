namespace лаба17жк
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Battle with Monster";

            Player player = new Player("Андреев", 100, 10, 20, 25, 2.0);
            Monster monster = new Monster("Еремеев", 80, 5, 15);

            Game game = new Game(player, monster);
            game.Start();

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}