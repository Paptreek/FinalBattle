public static class ConsoleHelper
{
    public static void WriteLine(string text, ConsoleColor color)
    {
        Console.ForegroundColor = color;
        Console.WriteLine(text);
        Console.ForegroundColor = ConsoleColor.Gray;
    }

    public static void Write(string text, ConsoleColor color)
    {
        Console.ForegroundColor = color;
        Console.Write(text);
        Console.ForegroundColor = ConsoleColor.Gray;
    }

    public static void SetRandomConsoleColor()
    {
        int random = Random.Shared.Next(1, 17);

        ConsoleColor consoleColor = random switch
        {
            1  => ConsoleColor.Black,
            2  => ConsoleColor.Blue,
            3  => ConsoleColor.Cyan,
            4  => ConsoleColor.DarkBlue,
            5  => ConsoleColor.DarkCyan,
            6  => ConsoleColor.DarkGray,
            7  => ConsoleColor.DarkGreen,
            8  => ConsoleColor.DarkMagenta,
            9  => ConsoleColor.DarkRed,
            10 => ConsoleColor.DarkYellow,
            11 => ConsoleColor.Gray,
            12 => ConsoleColor.Green,
            13 => ConsoleColor.Magenta,
            14 => ConsoleColor.Red,
            15 => ConsoleColor.White,
            16 => ConsoleColor.Yellow,
        };

        Console.ForegroundColor = consoleColor;
    }

    public static int GetValidNumberChoice(int max)
    {
        int choice = -1;

        while (choice < 1 || choice > max)
        {
            try
            {
                choice = Convert.ToInt32(Console.ReadLine());
            }
            catch (FormatException)
            {

            }

            if (choice < 1 || choice > max)
            {
                Console.WriteLine();
                Console.WriteLine($"Invalid input, please try again.");
                Console.WriteLine();
                Console.Write($"Enter your choice: ");
            }
        }

        return choice;
    }
}