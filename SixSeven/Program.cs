namespace SixSeven;

class Program
{
    private static string[] sixSevenTop = 
    {
        " ░██████  ░█████████     ░██████  ░█████████     ░██████  ░█████████ ",
        "░██   ░██ ░██    ░██    ░██   ░██ ░██    ░██    ░██   ░██ ░██    ░██ ",
        "░██             ░██     ░██             ░██     ░██             ░██  ",
        "░███████       ░██      ░███████       ░██      ░███████       ░██   ",
        "░██   ░██     ░██       ░██   ░██     ░██       ░██   ░██     ░██    ",
        "░██   ░██     ░██       ░██   ░██     ░██       ░██   ░██     ░██    ",
        "░██████      ░██        ░██████      ░██        ░██████      ░██     "
    };

    private static ConsoleColor[] topColors =
    {
        ConsoleColor.Red,
        ConsoleColor.Yellow,
        ConsoleColor.Green,
        ConsoleColor.Blue,
        ConsoleColor.Magenta
    };

    private static int currentColor = 0;

    private static string[][] sixSevenGuy =
    {
        [
            "6(0 0) ",
            "\"\\ | \\7",
            "  / \\ \""
        ],
        [
            " (0 0)7",
            "6/ | /\"",
            "\" / \\  "
        ]
    };

    private static int sixSevenGuyFrame = 0;

    // 6(0 0)
    // "\ | \7
    //   / \ "

    private static void Main(string[] args)
    {
        Console.Clear();
        Console.Title = "67";

        while (true)
        {
            int colorAdder = 0;

            for (int i = 0; i < sixSevenTop.Length; i++)
            {
                if (currentColor + colorAdder >= topColors.Length)
                    colorAdder = currentColor * -1;

                Console.ForegroundColor = topColors[currentColor + colorAdder];
                Console.WriteLine(sixSevenTop[i]);

                colorAdder++;
            }

            Console.WriteLine();
            Console.ResetColor();

            for (int i = 0; i < sixSevenGuy[0].Length; i++)
            {
                for (int j = 0; j < 8; j++)
                    Console.Write(sixSevenGuy[sixSevenGuyFrame][i] + " ");
                
                Console.WriteLine();
            }

            Thread.Sleep(1000);

            currentColor++;
            if (currentColor >= topColors.Length)
                currentColor = 0;

            sixSevenGuyFrame++;
            if (sixSevenGuyFrame >= sixSevenGuy.Length)
                sixSevenGuyFrame = 0;

            Console.Clear();
        }
    }
}
