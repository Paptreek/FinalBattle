using System.Transactions;

public class GameStatus
{
    public void PrintGameStatus(string battleName, HeroParty heroes, MonsterParty monsters, Game game)
    {
        Console.WriteLine($"============================= {battleName}, Round: {game.Round} =============================");

        foreach (Character member in heroes.PartyMembers)
        {
            if (member == game.CurrentCharacter)
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
            }

            Console.WriteLine();
            Console.WriteLine($"{member.Name}({member.Number}): {member.CurrentHP} / {member.MaxHP} [WEAPON: {member.EquippedWeapon.ToString().ToUpper()}]");
            
            if (member.StatusEffect == StatusEffect.Diseased)
            {
                ConsoleHelper.Write($" [DISEASED]", ConsoleColor.DarkYellow);
            }

            Console.ForegroundColor = ConsoleColor.Gray;
        }

        Console.WriteLine();
        Console.WriteLine($"===================================== VS =====================================");

        foreach (Character member in monsters.PartyMembers)
        {
            if (member == game.CurrentCharacter)
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
            }

            Console.WriteLine();
            Indent($"{member.Name}({member.Number}): {member.CurrentHP} / {member.MaxHP} [WEAPON: {member.EquippedWeapon.ToString().ToUpper()}]");
            Console.ForegroundColor = ConsoleColor.Gray;
        }

        Console.WriteLine();
        Console.WriteLine($"==============================================================================");
    }

    public void ClearConsoleBetweenRounds()
    {
        Console.Write($"Press any key to continue.");
        Console.ReadKey(true);
        Console.Clear();
    }

    public void PrintTurnInformation(string battleName, Game game)
    {
        PrintGameStatus(battleName, game.HeroParty, game.MonsterParty, game);
    }

    public void Indent(string message)
    {
        Console.WriteLine(message.PadLeft(78));
    }

    public static void PrintBattleVictoryMessage(string wave)
    {
        Console.WriteLine($"The heroes have defeated the {wave} wave of the Uncoded One's army!\n");
        Console.Write($"Press any key to continue to the next battle.");
        Console.ReadKey(true);
        Console.Clear();
    }

    public static void PrintGameLossMessage()
    {
        for (int i = 0; i < 100; i++)
        {
            ConsoleHelper.SetRandomConsoleColor();
            Console.WriteLine($"The Uncoded One reigns supreme.");
            Thread.Sleep(25);
        }

        Console.WriteLine($"\nPress any key to exit.");

        Console.ReadKey(true);
        Environment.Exit(0);
    }
}