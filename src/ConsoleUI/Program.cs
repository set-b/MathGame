
namespace ConsoleUI;

class Program
{
    static void Main(string[] args)
    {
        //-------------------------------------------------
        // TODO
        // DRY: rewrite methods for less redundancy
        // Come up with a better algorithm for generating division problems
        // Add a way to sort high scores
        // Git init this project
        // Add a quit option to the menu
        // Perhaps add a how to play option to the menu

        string[] menuOptions =
            [
            "Addition Game<",
            "Subtraction Game",
            "Division Game",
            "Multiplication Game",
            "View High Scores",
            "Quit"
            ];

        List<string> highScores = [];

        int menuCounter = 0;
        bool selected = false;

        InitializeGame(menuCounter, menuOptions, highScores, selected);
    }

    private static void InitializeGame(int menuCounter, string[] menuOptions, List<string> highScores, bool selected)
    {
        string operation = string.Empty;
        while (selected == false)
        {
            Console.Clear();
            GreetUser();
            Console.WriteLine();
            var (menuOption, gameStart) = MenuHandler(menuOptions, menuCounter, selected);
            menuCounter = menuOption;
            selected = gameStart;
        }

        GameModeHandler(menuCounter, menuOptions, highScores, selected);
    }

    private static void GameModeHandler(int menuCounter, string[] menuOptions, List<string> highScores, bool selected)
    {
        string operation = string.Empty;
        switch (menuCounter)
        {
            case 0:
                operation = "+";
                break;
            case 1:
                operation = "-";
                break;
            case 2:
                operation = "/";
                break;
            case 3:
                operation = "*";
                break;
            case 4:
                ViewHighScores(menuCounter, menuOptions, highScores, selected);
                return;
            case 5:
                Quit();
                return;
            default:
                break;
        }
        ActualGameLogic(menuCounter, menuOptions, highScores, selected, operation);
    }

    private static void Quit()
    {
        Environment.Exit(0);
    }

    private static void ViewHighScores(int menuCounter, string[] menuOptions, List<string> highScores, bool selected)
    {
        foreach (string record in highScores)
        {
            Console.WriteLine(record);
        }
        Console.WriteLine("Press any key to continue");
        Console.ReadLine();
        selected = false;
        InitializeGame(menuCounter, menuOptions, highScores, selected);
    }

    private static void ActualGameLogic(int menuCounter, string[] menuOptions, List<string> highScores, bool selected, string operation)
    {
        bool winning = true;
        int score = 0;
        Console.WriteLine("Game start!");
        while (winning)
        {
            int answer = GenerateProblem(operation);
            string? userInput = Console.ReadLine();
            int.TryParse(userInput, out int number);
            if (number == answer)
            {
                score++;
                Console.WriteLine($"Correct! You score is {score}");
                Console.WriteLine("Press any key for the next problem");
            }
            else
            {
                winning = false;
                Console.WriteLine("You lose!");
                Console.WriteLine("Press any key to continue");
            }
            Console.ReadLine();
            Console.Clear();
        }
        Console.Clear();
        RecordScore(highScores, score);
        selected = false;
        InitializeGame(menuCounter, menuOptions, highScores, selected);
    }

    private static int GenerateProblem(string operation)
    {
        int numberOne = Random.Shared.Next(0, 100);
        int numberTwo = Random.Shared.Next(0, 100);

        if (operation != "/")
        {
            Console.WriteLine($"{numberOne} {operation} {numberTwo}");
        }

        switch (operation)
        {
            case "+":
                return numberOne + numberTwo;
            case "-":
                return numberOne - numberTwo;
            case "*":
                return numberOne * numberTwo;
            case "/":
                numberTwo = Random.Shared.Next(1, numberOne);
                while (numberOne % numberTwo != 0)
                {
                    numberTwo = Random.Shared.Next(1, numberOne + 1);
                }
                Console.WriteLine($"{numberOne} {operation} {numberTwo}");
                return numberOne / numberTwo;
            default:
                break;
        }
        return -1;
    }
    private static void RecordScore(List<string> highScores, int score)
    {
        highScores.Add($"{DateTime.Now} Scored " + score.ToString() + " points");
    }
    private static (int, bool) MenuHandler(string[] menuText, int menuCounter, bool selected)
    {
        DisplayMenu(menuText);

        ConsoleKeyInfo userInput = Console.ReadKey();

        if (userInput.Key == ConsoleKey.UpArrow)
        {
            if (menuCounter > 0)
            {
                menuCounter--;
                menuText[menuCounter] += "<";
                menuText[menuCounter + 1] = menuText[menuCounter + 1].Replace("<", "");
            }

        }
        else if (userInput.Key == ConsoleKey.DownArrow)
        {
            if (menuCounter < menuText.Length - 1)
            {
                menuCounter++;
                menuText[menuCounter] += "<";
                menuText[menuCounter - 1] = menuText[menuCounter - 1].Replace("<", "");
            }
        }
        else if (userInput.Key == ConsoleKey.Enter)
        {
            var (gameStart, selectedOption) = SelectGameMode(menuText, menuCounter, selected);
            selected = gameStart;
        }
        return (menuCounter, selected);
    }

    private static (bool, int) SelectGameMode(string[] menuText, int selectedOption, bool selected)
    {
        Console.Clear();
        Console.WriteLine($"{menuText[selectedOption].Replace("<", "")} selected!");
        selected = true;
        return (selected, selectedOption);
    }

    private static void DisplayMenu(string[] menuText)
    {

        foreach (string option in menuText)
        {
            Console.WriteLine(option);
        }
    }

    private static void GreetUser()
    {
        Console.WriteLine("Welcome to the MATH MARATHON game");
        Console.WriteLine("Select an option using the up and down arrow keys. Then press ENTER");
    }
}
